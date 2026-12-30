# WhoIsTalking + GorillaOptimizer

A combined Gorilla Tag **WhoIsTalking + GorillaOptimizer** mod in one DLL (`WhoIsTalking.dll`) with built-in [MonkeOS](https://github.com/brady55435/MonkeOS) screens.

## Features

- **WhoIsTalking (`WhoIsTalking` screen):**
  - Floating nametags above players
  - Animated voice speaker icon when talking
  - `(steam)` badge & live player Hz/FPS display
  - Adjustable tag size (`Small`, `Normal`, `Large`)
- **GorillaOptimizer (`Optimizer` screen + `F6` overlay):**
  - `ULTRA`, `BALANCED`, and `DEFAULT` FPS presets
  - Toggle shadows, MSAA anti-aliasing, reflections/soft particles, 2-bone skinning, particle caps, and VSync
  - Adjustable XR render scale, LOD bias, and texture quality
  - Live FPS / frame-time counter & `F1` WalkSim toggle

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
- **GorillaOptimizer** & MonkeOS integration by **brady55435**
