<p align="center"><img src="docs/icon.png" width="128" alt="Pawboard icon"></p>

# Pawboard 🐾

A whiteboard on your Windows desktop. It sits behind your icons as your wallpaper, so you can
scribble notes, lists and doodles right where you'll see them.

![Pawboard on a desktop: handwritten notes, a to-do list and doodles behind the desktop icons](docs/demo.gif)

Made with Claude (Opus 5.5). I came up with the idea and tested it, Claude wrote the code.

## Download

Grab one from [Releases](https://github.com/NeatoPurrito/Pawboard/releases) and run it. Windows 10
or 11, 64-bit.

Which one?

- **Offline** (`…-offline.exe`): fully offline, .NET included. Just run it.
- **Online** (`…-online.exe`): the same, plus an update check at startup. When a new version is
  out, the ☰ menu tells you; clicking opens the download page. It never downloads anything by
  itself, and the check can be switched off in the menu.
- **Pure** (`…-pure.exe`): fully offline, without the .NET package. Needs the
  [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0). Smallest download.

It isn't code-signed, so Windows will warn you: click **More info → Run anyway**.

To quit, right-click the paw in the tray → **Exit Pawboard**.

## How it works

Pick a tool from the toolbar at the bottom: pen, highlighter, eraser, text, lasso, or the arrow to
use your desktop normally. Right-click a tool (or click it again) for its colours and sizes. Scroll
to zoom in, middle-drag to move around, right-drag to erase. The ⌄ button shrinks the toolbar down
to just the arrow and the pen. The ☰ menu has save/open, save as picture, dark mode, backgrounds
(including your own wallpaper), Lock zoom and Start with Windows.

Touchscreens and pens work like a mouse: tap a tool, then draw. That's new and not fully tested
yet, and there's no pen pressure or two-finger zoom.

It saves by itself and uses no CPU when you're not drawing.

## Controls

| | |
|---|---|
| Right-click a tool, or click it again | Its colours and sizes |
| Scroll wheel | Zoom in / out |
| Middle-drag | Move around (when zoomed in) |
| Right-drag | Erase. With Smart erasing on (☰), the pen erases only pen ink and the highlighter only highlights |
| ↶ ↷ on the toolbar | Undo / redo |
| Lasso: draw a loop | Pick up ink and text, then drag to move, drag a corner to resize, click a colour to recolour, or the bin to delete |

In a text box:

| | |
|---|---|
| Enter | New line |
| Esc | Done |
| Ctrl+A / C / X / V | Select all / copy / cut / paste |
| Ctrl+Z / Ctrl+Y | Undo / redo typing |
| Arrows, Home, End | Move the cursor (Ctrl: by word, or to the very start / end) |
| Shift + any of those, or drag | Select |
| Double-click | Select a word |
| Drag the dots above the box | Move it |

## Privacy

The Offline and Pure versions never go online; they don't even contain network code. The Online
version only asks GitHub which release is the newest (at startup, while its switch is on), and
sends nothing about you or your board. To catch clicks on the desktop it watches the mouse, and it only reads
the keyboard while you're typing in one of its text boxes. Nothing you draw or type is logged. Your board is saved in
`%LOCALAPPDATA%\Pawboard`. With Show my wallpaper on, it reads which picture Windows uses as your
wallpaper, to draw it under the board.

## Build it yourself

Needs the [.NET 10 SDK](https://dotnet.microsoft.com/download):

```
git clone https://github.com/NeatoPurrito/Pawboard.git
cd Pawboard/Pawboard
dotnet build -c Release
```

That's the Offline version. Add `-p:Online=true` for the one with the update check.

## License

[MIT](LICENSE). Uses [perfect-freehand](https://github.com/steveruizok/perfect-freehand) and
[Vortice](https://github.com/amerkoleci/Vortice.Windows), see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
