using BepInEx;
using GorillaComputer.Models;

// Required so MonkeOS scans this assembly for [ComputerCustomScreen] pages.
[assembly: ComputerScannable]

namespace WhoIsTalkingTemplate
{
    [BepInPlugin("com.brady.whoistalking", "WhoIsTalking", "1.0.0")]
    [BepInDependency("com.brady.monkeos", BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            // Starts the WhoIsTalking indicator manager on the BepInEx plugin GameObject.
            gameObject.AddComponent<WhoIsTalkingManager>();
        }
    }
}
