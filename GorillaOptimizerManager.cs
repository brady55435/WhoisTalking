using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

namespace WhoIsTalkingTemplate
{
    public class GorillaOptimizerManager : MonoBehaviour
    {
        public static GorillaOptimizerManager Instance { get; private set; }

        private static readonly float[] XrScalePresets = [1.0f, 0.85f, 0.70f, 0.55f];
        private static readonly float[] LodBiasPresets = [1.0f, 0.75f, 0.50f, 0.25f];
        private static readonly string[] TextureQualityLabels = ["Full", "Half", "Quarter"];

        private ConfigEntry<bool> _disableShadows;
        private ConfigEntry<bool> _disableAntiAliasing;
        private ConfigEntry<bool> _disableReflectionsAndSoftParticles;
        private ConfigEntry<bool> _lowSkinWeights;
        private ConfigEntry<bool> _limitParticles;
        private ConfigEntry<bool> _disableVSync;
        private ConfigEntry<bool> _showFpsCounter;
        private ConfigEntry<float> _xrRenderScale;
        private ConfigEntry<float> _lodBias;
        private ConfigEntry<int> _textureMipLimit;

        private bool _menuOpen;
        private float _smoothedFps;
        private float _smoothedMs;
        private float _nextParticleScan;

        public bool DisableShadows => _disableShadows?.Value ?? false;
        public bool DisableAntiAliasing => _disableAntiAliasing?.Value ?? false;
        public bool ShowFpsCounter => _showFpsCounter?.Value ?? false;
        public float XrRenderScale => _xrRenderScale?.Value ?? 1.0f;
        public float LodBias => _lodBias?.Value ?? 0.75f;
        public string TextureQualityLabel => TextureQualityLabels[Mathf.Clamp(_textureMipLimit?.Value ?? 0, 0, TextureQualityLabels.Length - 1)];

        public void Initialize(ConfigFile config, ManualLogSource logger)
        {
            Instance = this;

            _disableShadows = config.Bind("Graphics", "DisableShadows", true, "Disable real-time shadows for higher FPS");
            _disableAntiAliasing = config.Bind("Graphics", "DisableAntiAliasing", true, "Disable MSAA anti-aliasing and anisotropic filtering");
            _disableReflectionsAndSoftParticles = config.Bind("Graphics", "DisableReflectionsAndSoftParticles", true, "Disable soft particles and realtime reflection probes");
            _lowSkinWeights = config.Bind("Graphics", "TwoBoneSkinWeights", true, "Use 2-bone skin weights for faster rig animation");
            _limitParticles = config.Bind("Graphics", "LimitParticles", true, "Cap max particles on ParticleSystems in crowded lobbies");
            _disableVSync = config.Bind("Graphics", "DisableVSync", true, "Disable VSync on desktop/mirror window");
            _xrRenderScale = config.Bind("Graphics", "XrRenderScale", 1.0f, "XR eye texture render scale (1.0, 0.85, 0.70, 0.55)");
            _lodBias = config.Bind("Graphics", "LodBias", 0.75f, "LOD bias (1.0 = default, lower = higher FPS)");
            _textureMipLimit = config.Bind("Graphics", "TextureMipLimit", 0, "Texture mipmap limit (0 = Full, 1 = Half, 2 = Quarter)");
            _showFpsCounter = config.Bind("UI", "ShowFpsCounter", true, "Show live FPS and frame time counter in top-right");

            ApplyOptimizations();
            logger?.LogInfo("GorillaOptimizer module loaded! Press F6 to toggle settings menu.");
        }

        public void ToggleShadows()
        {
            _disableShadows.Value = !_disableShadows.Value;
            ApplyOptimizations();
        }

        public void ToggleAntiAliasing()
        {
            _disableAntiAliasing.Value = !_disableAntiAliasing.Value;
            ApplyOptimizations();
        }

        public void ToggleFpsCounter()
        {
            _showFpsCounter.Value = !_showFpsCounter.Value;
        }

        public void CycleXrScale()
        {
            _xrRenderScale.Value = CyclePreset(_xrRenderScale.Value, XrScalePresets);
            ApplyOptimizations();
        }

        public void CycleLodBias()
        {
            _lodBias.Value = CyclePreset(_lodBias.Value, LodBiasPresets);
            ApplyOptimizations();
        }

        public void CycleTextureQuality()
        {
            _textureMipLimit.Value = (_textureMipLimit.Value + 1) % TextureQualityLabels.Length;
            ApplyOptimizations();
        }

        public void CleanMemoryNow()
        {
            Resources.UnloadUnusedAssets();
            GC.Collect();
        }

        public void ApplyOptimizations()
        {
            QualitySettings.shadows = _disableShadows.Value ? ShadowQuality.Disable : ShadowQuality.All;
            QualitySettings.shadowDistance = _disableShadows.Value ? 0f : 40f;
            QualitySettings.pixelLightCount = _disableShadows.Value ? 1 : 4;

            QualitySettings.antiAliasing = _disableAntiAliasing.Value ? 0 : 2;
            QualitySettings.anisotropicFiltering = _disableAntiAliasing.Value ? AnisotropicFiltering.Disable : AnisotropicFiltering.Enable;

            QualitySettings.softParticles = !_disableReflectionsAndSoftParticles.Value;
            QualitySettings.realtimeReflectionProbes = !_disableReflectionsAndSoftParticles.Value;

            QualitySettings.skinWeights = _lowSkinWeights.Value ? SkinWeights.TwoBones : SkinWeights.FourBones;
            QualitySettings.lodBias = Mathf.Clamp(_lodBias.Value, 0.25f, 2.0f);
            QualitySettings.globalTextureMipmapLimit = Mathf.Clamp(_textureMipLimit.Value, 0, 2);

            if (_disableVSync.Value)
                QualitySettings.vSyncCount = 0;

            try
            {
                if (XRSettings.enabled)
                    XRSettings.eyeTextureResolutionScale = Mathf.Clamp(_xrRenderScale.Value, 0.5f, 1.5f);
            }
            catch { }

            if (_limitParticles.Value)
                CapActiveParticles();
        }

        public void ApplyPreset(string presetName)
        {
            switch (presetName)
            {
                case "ULTRA":
                    _disableShadows.Value = true;
                    _disableAntiAliasing.Value = true;
                    _disableReflectionsAndSoftParticles.Value = true;
                    _lowSkinWeights.Value = true;
                    _xrRenderScale.Value = 0.70f;
                    _lodBias.Value = 0.50f;
                    _textureMipLimit.Value = 1;
                    _limitParticles.Value = true;
                    _disableVSync.Value = true;
                    break;

                case "BALANCED":
                    _disableShadows.Value = true;
                    _disableAntiAliasing.Value = true;
                    _disableReflectionsAndSoftParticles.Value = true;
                    _lowSkinWeights.Value = true;
                    _xrRenderScale.Value = 0.85f;
                    _lodBias.Value = 0.75f;
                    _textureMipLimit.Value = 0;
                    _limitParticles.Value = true;
                    _disableVSync.Value = true;
                    break;

                case "DEFAULT":
                    _disableShadows.Value = false;
                    _disableAntiAliasing.Value = false;
                    _disableReflectionsAndSoftParticles.Value = false;
                    _lowSkinWeights.Value = false;
                    _xrRenderScale.Value = 1.0f;
                    _lodBias.Value = 1.0f;
                    _textureMipLimit.Value = 0;
                    _limitParticles.Value = false;
                    _disableVSync.Value = false;
                    break;
            }

            ApplyOptimizations();
        }

        private void CapActiveParticles()
        {
            foreach (var ps in FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
            {
                if (ps == null) continue;
                var main = ps.main;
                if (main.maxParticles > 20)
                    main.maxParticles = 20;
            }
        }

        private static float CyclePreset(float current, float[] presets)
        {
            for (int i = 0; i < presets.Length; i++)
            {
                if (Mathf.Abs(current - presets[i]) < 0.03f)
                    return presets[(i + 1) % presets.Length];
            }
            return presets[0];
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (dt > 0f)
            {
                float currentFps = 1f / dt;
                float currentMs = dt * 1000f;
                _smoothedFps = _smoothedFps == 0f ? currentFps : Mathf.Lerp(_smoothedFps, currentFps, 0.1f);
                _smoothedMs = _smoothedMs == 0f ? currentMs : Mathf.Lerp(_smoothedMs, currentMs, 0.1f);
            }

            if (Keyboard.current != null && Keyboard.current.f6Key.wasPressedThisFrame)
                _menuOpen = !_menuOpen;

            if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
            {
                var walkSim = FindWalkSimPlugin();
                if (walkSim != null) ToggleWalkSim(walkSim);
            }

            if (_limitParticles.Value && Time.realtimeSinceStartup > _nextParticleScan)
            {
                _nextParticleScan = Time.realtimeSinceStartup + 10f;
                CapActiveParticles();
            }
        }

        private void OnGUI()
        {
            if (_showFpsCounter == null) return;

            if (_showFpsCounter.Value)
            {
                string fpsText = $"FPS: {Mathf.RoundToInt(_smoothedFps)} ({_smoothedMs:0.0}ms) [F6]";
                GUI.Box(new Rect(Screen.width - 210, 10, 200, 26), fpsText);
            }

            if (!_menuOpen) return;

            const float width = 290f;
            float left = Screen.width - width - 10f;
            GUI.Box(new Rect(left, 42f, width, 431f), "GorillaOptimizer v2.0 (F6)");

            float y = 68f;
            float btnW = (width - 28f) / 3f;
            if (GUI.Button(new Rect(left + 10f, y, btnW, 24f), "ULTRA FPS")) ApplyPreset("ULTRA");
            if (GUI.Button(new Rect(left + 14f + btnW, y, btnW, 24f), "BALANCED")) ApplyPreset("BALANCED");
            if (GUI.Button(new Rect(left + 18f + btnW * 2f, y, btnW, 24f), "DEFAULT")) ApplyPreset("DEFAULT");
            y += 30f;

            void ToggleBtn(string label, ConfigEntry<bool> entry)
            {
                if (GUI.Button(new Rect(left + 10f, y, width - 20f, 24f), $"{label}: {(entry.Value ? "ON" : "OFF")}"))
                {
                    entry.Value = !entry.Value;
                    ApplyOptimizations();
                }
                y += 27f;
            }

            if (GUI.Button(new Rect(left + 10f, y, width - 20f, 24f), $"XR Render Scale: {_xrRenderScale.Value:0.00}x"))
            {
                CycleXrScale();
            }
            y += 27f;

            if (GUI.Button(new Rect(left + 10f, y, width - 20f, 24f), $"LOD Bias: {_lodBias.Value:0.00}"))
            {
                CycleLodBias();
            }
            y += 27f;

            if (GUI.Button(new Rect(left + 10f, y, width - 20f, 24f), $"Texture Quality: {TextureQualityLabel}"))
            {
                CycleTextureQuality();
            }
            y += 27f;

            ToggleBtn("Disable Shadows", _disableShadows);
            ToggleBtn("Disable Anti-Aliasing", _disableAntiAliasing);
            ToggleBtn("Disable Reflections & SoftFx", _disableReflectionsAndSoftParticles);
            ToggleBtn("2-Bone Rig Skinning", _lowSkinWeights);
            ToggleBtn("Cap Crowd Particles", _limitParticles);
            ToggleBtn("Disable VSync", _disableVSync);
            ToggleBtn("Show FPS Counter", _showFpsCounter);

            var walkSim = FindWalkSimPlugin();
            string walkSimLabel = walkSim != null ? $"WalkSim [F1]: {(walkSim.enabled ? "ON" : "OFF")}" : "WalkSim [F1]: Not Found";
            if (GUI.Button(new Rect(left + 10f, y, width - 20f, 24f), walkSimLabel) && walkSim != null)
                ToggleWalkSim(walkSim);
            y += 27f;

            if (GUI.Button(new Rect(left + 10f, y + 2f, width - 20f, 26f), "Clean Unused Memory Now"))
            {
                CleanMemoryNow();
            }
        }

        private static BaseUnityPlugin FindWalkSimPlugin()
        {
            foreach (var info in Chainloader.PluginInfos.Values)
            {
                if (info?.Instance == null || info.Metadata == null) continue;
                string guid = info.Metadata.GUID ?? "";
                string name = info.Metadata.Name ?? "";
                if (guid.IndexOf("walksim", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    name.IndexOf("walksim", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return info.Instance;
                }
            }
            return null;
        }

        private static void ToggleWalkSim(BaseUnityPlugin walkSim)
        {
            bool nextState = !walkSim.enabled;
            walkSim.enabled = nextState;

            foreach (var mb in walkSim.GetComponents<MonoBehaviour>())
            {
                if (mb != null) mb.enabled = nextState;
            }

            foreach (var mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (mb == null) continue;
                string ns = mb.GetType().Namespace ?? "";
                if (ns.StartsWith("WalkSimulator", StringComparison.OrdinalIgnoreCase))
                {
                    mb.enabled = nextState;
                    if (!nextState)
                    {
                        foreach (var canvas in mb.GetComponentsInChildren<Canvas>(true))
                            canvas.enabled = false;
                    }
                }
            }

            if (!nextState)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
}
