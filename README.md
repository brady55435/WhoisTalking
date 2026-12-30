# WhoIsTalking

Floating nametags, voice speaker icons, platform badges (`(steam)`, `(quest)`, `(quest link)`), and live Hz/FPS display for Gorilla Tag — with a built-in [MonkeOS](https://github.com/brady55435/MonkeOS) settings screen.

## Features

- **Floating Nametags** above players (auto-positioned above hats)
- **Voice Speaker Icon** that animates when a player is talking
- **Platform Badges** (`(steam)`, `(quest)`, `(quest link)`, etc.)
- **Live Hz / FPS** readout above each player
- **Tag Size Presets** (`Small`, `Normal`, `Large`)
- **MonkeOS Integration** (`WhoIsTalking` screen in both MonkeOS and CI themes)

## Building

1. Open `WhoIsTalking.csproj` and set `<GamePath>` to your Gorilla Tag installation folder.
2. Make sure `MonkeOS.dll` is installed in `BepInEx\plugins\MonkeOS\MonkeOS.dll`.
3. Build with:
   ```powershell
   dotnet build -c Release
   ```

## MonkeOS Page Template

Looking for the clean standalone MonkeOS custom page template? Check out [MonkeOS-template-](https://github.com/brady55435/MonkeOS-template-).

## Credits

- Original **WhoIsTalking** concept by **The-Graze**
- Unity 6 port, platform badges & MonkeOS integration by **brady55435**
