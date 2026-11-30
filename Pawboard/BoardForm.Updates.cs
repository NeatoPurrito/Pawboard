using System.ComponentModel;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using Vortice.Direct2D1;

namespace Pawboard;

// The Online version only: this file is compiled in with -p:Online=true (see Pawboard.csproj),
// and the Offline and Pure versions don't contain it at all.
//
// At startup (and when its switch is turned on) it asks GitHub which Pawboard release is the
// newest. The request carries nothing about you or your board. If a newer one is out, the menu
// says so and a dot shows on ☰; clicking opens the releases page in your browser. It never
// downloads or runs anything itself, and it only ever opens that one fixed address.
public sealed partial class BoardForm
{
    const string LatestReleaseApi = "https://api.github.com/repos/NeatoPurrito/Pawboard/releases/latest";
    const string ReleasesPage = "https://github.com/NeatoPurrito/Pawboard/releases/latest";

    enum UpdateStatus { Checking, UpToDate, Available, Failed }
    UpdateStatus updateStatus = UpdateStatus.Checking;
    Version? newerRelease;          // set once a newer release has been found
    bool checkingForUpdate;

    partial void StartUpdateCheck()
    {
        if (checkUpdates) _ = CheckForUpdateAsync();
    }

    async Task CheckForUpdateAsync()
    {
        if (checkingForUpdate) return;
        checkingForUpdate = true;
        updateStatus = UpdateStatus.Checking;
        if (!IsDisposed) Invalidate();
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("Pawboard");   // GitHub asks every caller for one
            http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            using var response = await http.GetAsync(LatestReleaseApi, HttpCompletionOption.ResponseHeadersRead);
            if (!response.IsSuccessStatusCode)
            {
                Log.Write($"update check: GitHub answered {(int)response.StatusCode}");
                updateStatus = UpdateStatus.Failed;
                return;
            }

            // The answer is a short description of the release; never read more than a megabyte.
            await using var body = await response.Content.ReadAsStreamAsync();
            using var buffer = new MemoryStream();
            var chunk = new byte[16 * 1024];
            int read;
            while ((read = await body.ReadAsync(chunk)) > 0)
            {
                if (buffer.Length + read > 1024 * 1024) throw new InvalidDataException("answer too long");
                buffer.Write(chunk, 0, read);
            }
            using var answer = JsonDocument.Parse(buffer.ToArray());

            // Only the version number is used, and only if it really is one (like v0.3.2).
            var tag = answer.RootElement.TryGetProperty("tag_name", out var t) && t.ValueKind == JsonValueKind.String ? t.GetString() : null;
            if (ParseVersion(tag) is not { } latest) throw new InvalidDataException("no version number");
            if (latest > CurrentVersion)
            {
                newerRelease = latest;
                updateStatus = UpdateStatus.Available;
                Log.Write($"update check: {latest} is available");
            }
            else
            {
                updateStatus = UpdateStatus.UpToDate;
                Log.Write("update check: up to date");
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidDataException or IOException)
        {
            // Offline, GitHub down, an odd answer: the menu just says it couldn't check.
            updateStatus = UpdateStatus.Failed;
            Log.Write($"update check failed: {ex.GetType().Name}");
        }
        finally
        {
            checkingForUpdate = false;
            if (!IsDisposed) Invalidate();
        }
    }

    static Version CurrentVersion => ParseVersion(Application.ProductVersion.Split('+')[0]) ?? new Version(0, 0, 0);

    // "v0.3.2" or "0.3.2" → 0.3.2; anything else → null.
    static Version? ParseVersion(string? text)
    {
        if (text == null || text.Length > 32) return null;
        text = text.TrimStart('v', 'V');
        return text.Split('.').Length == 3 && text.All(c => char.IsAsciiDigit(c) || c == '.') && Version.TryParse(text, out var v) ? v : null;
    }

    partial void CountUpdateRows(ref int rows) => rows += checkUpdates ? 2 : 1;

    // The switch, and while it's on, how the check went.
    partial void DrawUpdateRows(ID2D1RenderTarget r, float x, ref float cy, float row)
    {
        SwitchRow(r, x, ref cy, row, "\uE895", "Check for updates", checkUpdates, ToggleUpdateCheck);
        if (!checkUpdates) return;
        var status = WithAlpha(Colors.Icon, Colors.Icon.A * 0.6f);
        switch (updateStatus)
        {
            case UpdateStatus.Checking:
                MenuRow(r, x, ref cy, row, "\uE895", "Checking for updates\u2026", null, status);
                break;
            case UpdateStatus.UpToDate:
                MenuRow(r, x, ref cy, row, "\uE73E", "Up to date", null, status);
                break;
            case UpdateStatus.Available:
                MenuRow(r, x, ref cy, row, "\uE896", $"Update available: {newerRelease}", () => FromMenu(OpenReleasesPage), Colors.Accent);
                break;
            case UpdateStatus.Failed:
                // Click to try again.
                MenuRow(r, x, ref cy, row, "\uE7BA", "Couldn't check, retry", () => { _ = CheckForUpdateAsync(); }, status);
                break;
        }
    }

    // A dot on the ☰ button when a newer release is out, so you notice without opening the menu.
    partial void DrawUpdateDot(ID2D1RenderTarget r, RectangleF menuIcon)
    {
        if (!checkUpdates || updateStatus != UpdateStatus.Available) return;
        var at = new System.Numerics.Vector2(menuIcon.Right - 5, menuIcon.Top + 5);
        brush!.Color = Colors.Panel;
        r.FillEllipse(new Ellipse(at, 5, 5), brush);
        brush.Color = Colors.Accent;
        r.FillEllipse(new Ellipse(at, 3.5f, 3.5f), brush);
    }

    void ToggleUpdateCheck()
    {
        checkUpdates = !checkUpdates;
        SaveSettings();
        if (checkUpdates) _ = CheckForUpdateAsync();
        Invalidate();
    }

    void OpenReleasesPage()
    {
        try
        {
            Process.Start(new ProcessStartInfo(ReleasesPage) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
        {
            ShowNotice("Couldn't open the browser. The new version is on GitHub: NeatoPurrito/Pawboard", seconds: 10);
        }
    }
}
