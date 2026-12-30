using GorillaComputer.Behaviours;
using GorillaComputer.Models;
using System.Text;

namespace WhoIsTalkingTemplate
{
    /// <summary>
    /// Example MonkeOS custom screen.
    /// Any MonoBehaviour inheriting ComputerScreen with [ComputerCustomScreen]
    /// (in an assembly marked [assembly: ComputerScannable]) is automatically
    /// discovered and added to the MonkeOS / CI menu.
    /// </summary>
    [ComputerCustomScreen]
    public class WhoIsTalkingScreen : ComputerScreen
    {
        // Shown in the MonkeOS / CI sidebar and header.
        public override string Title => "WhoIsTalking";

        // Shown in the footer / summary area when this screen is open.
        public override string Summary => "[1] Tags | [2] Voice | [3] Platform\n[4] Size | [5] Hz";

        // Return the rich-text content rendered on the monitor.
        public override string GetContent()
        {
            StringBuilder sb = new();

            string ToggleStr(bool on) => on ? "<color=#9be68a>[ON]</color>" : "<color=#FF4444>[OFF]</color>";

            sb.AppendLine("<color=#ed6540>WhoIsTalking Settings</color>").AppendLine();
            sb.AppendLine($"  [1] Floating Nametags:  {ToggleStr(WhoIsTalkingManager.TagsEnabled)}");
            sb.AppendLine($"  [2] Voice Speaker Icon: {ToggleStr(WhoIsTalkingManager.VoiceIconEnabled)}");
            sb.AppendLine($"  [3] Platform Badge:     {ToggleStr(WhoIsTalkingManager.ShowPlatformBadge)}");
            sb.AppendLine($"  [4] Tag Size:           <color=#66CCFF>{WhoIsTalkingManager.CurrentScaleName}</color>");
            sb.AppendLine($"  [5] Player Hz/FPS:      {ToggleStr(WhoIsTalkingManager.ShowHz)}");
            sb.AppendLine();
            sb.AppendLine("Settings are saved automatically.");

            return sb.ToString();
        }

        // Called whenever the user navigates onto this page.
        public override void OnScreenShow()
        {
            UpdateScreen();
        }

        // Called whenever the user presses a key while this page is active.
        public override void ProcessScreen(KeyBinding key)
        {
            switch (key)
            {
                case KeyBinding.one:
                    WhoIsTalkingManager.SetTagsEnabled(!WhoIsTalkingManager.TagsEnabled);
                    UpdateScreen();
                    break;

                case KeyBinding.two:
                    WhoIsTalkingManager.SetVoiceIconEnabled(!WhoIsTalkingManager.VoiceIconEnabled);
                    UpdateScreen();
                    break;

                case KeyBinding.three:
                    WhoIsTalkingManager.SetShowPlatformBadge(!WhoIsTalkingManager.ShowPlatformBadge);
                    UpdateScreen();
                    break;

                case KeyBinding.four:
                    WhoIsTalkingManager.CycleTagScale();
                    UpdateScreen();
                    break;

                case KeyBinding.five:
                    WhoIsTalkingManager.SetShowHz(!WhoIsTalkingManager.ShowHz);
                    UpdateScreen();
                    break;
            }
        }
    }
}
