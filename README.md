# WhoIsTalking — MonkeOS Custom Page Template

A working Gorilla Tag **WhoIsTalking** mod and **MonkeOS custom page template** showing how third-party mods can register their own interactive screen inside [MonkeOS](https://github.com/brady55435/MonkeOS).

## How to Make a MonkeOS Custom Page

1. **Mark your assembly as scannable** in `Plugin.cs`:
   ```csharp
   using GorillaComputer.Models;

   [assembly: ComputerScannable]
   ```

2. **Create a class inheriting `ComputerScreen`** with `[ComputerCustomScreen]`:
   ```csharp
   using GorillaComputer.Behaviours;
   using GorillaComputer.Models;

   [ComputerCustomScreen]
   public class MyScreen : ComputerScreen
   {
       public override string Title => "My Mod";
       public override string Summary => "[1] Toggle Something";

       public override string GetContent()
       {
           return "Hello from my custom MonkeOS page!";
       }

       public override void ProcessScreen(KeyBinding key)
       {
           if (key == KeyBinding.one)
           {
               // Handle key press, then refresh the screen:
               UpdateScreen();
           }
       }
   }
   ```

3. **Reference `MonkeOS.dll`** in your `.csproj` and drop your compiled `.dll` into `BepInEx\plugins\`. MonkeOS will automatically discover your `[ComputerCustomScreen]` and add it to the menu (and to the Computer Interface `Mods` / sidebar!).

## Building

1. Open `WhoIsTalking.csproj` and set `<GamePath>` to your Gorilla Tag installation folder.
2. Make sure `MonkeOS.dll` is installed in `BepInEx\plugins\MonkeOS\MonkeOS.dll`.
3. Build with:
   ```powershell
   dotnet build -c Release
   ```

## Credits

- Original **WhoIsTalking** concept by **The-Graze**
- MonkeOS custom page integration by **brady55435**
