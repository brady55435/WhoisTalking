using GorillaComputer.Behaviours;
using GorillaComputer.Models;
using System.Text;

namespace WhoIsTalkingTemplate
{
    /// <summary>
    /// Second custom MonkeOS screen in the same DLL, demonstrating how one plugin
    /// can register multiple [ComputerCustomScreen] pages.
    /// </summary>
    [ComputerCustomScreen]
    public class GorillaOptimizerScreen : ComputerScreen
    {
        public override string Title => "Optimizer";
        public override string Summary => "[1-3] Presets | [4] Shadows | [5] AA\n[6] XR Scale | [7] LOD | [8] Tex | [9] GC";

        public override string GetContent()
        {
            var opt = GorillaOptimizerManager.Instance;
            if (opt == null)
            {
                return "<color=#FF4444>GorillaOptimizer is not initialized.</color>";
            }

            StringBuilder sb = new();
            string ToggleStr(bool on) => on ? "<color=#9be68a>[ON]</color>" : "<color=#FF4444>[OFF]</color>";

            sb.AppendLine("<color=#ed6540>GorillaOptimizer Settings</color>").AppendLine();
            sb.AppendLine("  Presets: [1] ULTRA  [2] BALANCED  [3] DEFAULT");
            sb.AppendLine($"  [4] Disable Shadows:   {ToggleStr(opt.DisableShadows)}");
            sb.AppendLine($"  [5] Disable AA:        {ToggleStr(opt.DisableAntiAliasing)}");
            sb.AppendLine($"  [6] XR Render Scale:   <color=#66CCFF>{opt.XrRenderScale:0.00}x</color>");
            sb.AppendLine($"  [7] LOD Bias:          <color=#66CCFF>{opt.LodBias:0.00}</color>");
            sb.AppendLine($"  [8] Texture Quality:   <color=#66CCFF>{opt.TextureQualityLabel}</color>");
            sb.AppendLine("  [9] Clean Unused Memory Now");
            sb.AppendLine().AppendLine("Press F6 on desktop for the full overlay.");

            return sb.ToString();
        }

        public override void OnScreenShow()
        {
            UpdateScreen();
        }

        public override void ProcessScreen(KeyBinding key)
        {
            var opt = GorillaOptimizerManager.Instance;
            if (opt == null) return;

            switch (key)
            {
                case KeyBinding.one:
                    opt.ApplyPreset("ULTRA");
                    UpdateScreen();
                    break;
                case KeyBinding.two:
                    opt.ApplyPreset("BALANCED");
                    UpdateScreen();
                    break;
                case KeyBinding.three:
                    opt.ApplyPreset("DEFAULT");
                    UpdateScreen();
                    break;
                case KeyBinding.four:
                    opt.ToggleShadows();
                    UpdateScreen();
                    break;
                case KeyBinding.five:
                    opt.ToggleAntiAliasing();
                    UpdateScreen();
                    break;
                case KeyBinding.six:
                    opt.CycleXrScale();
                    UpdateScreen();
                    break;
                case KeyBinding.seven:
                    opt.CycleLodBias();
                    UpdateScreen();
                    break;
                case KeyBinding.eight:
                    opt.CycleTextureQuality();
                    UpdateScreen();
                    break;
                case KeyBinding.nine:
                    opt.CleanMemoryNow();
                    UpdateScreen();
                    break;
            }
        }
    }
}
