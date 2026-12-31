using Modding;
using System.Security.Cryptography;

namespace LoadNormalizer
{
    public class LoadNormalizer : Mod, IGlobalSettings<GlobalSettings>, ITogglableMod, IMenuMod
    {
        public static GlobalSettings GS = GlobalSettings.Default;

        public static LoadNormalizer instance;

        public LoadNormalizer() : base("LoadNormalizer")
        {
        }

        public override void Initialize()
        {
            instance = this;
            LoadHook.Hook();
        }

        public void Unload()
        {
            LoadHook.Unhook();
        }

        public override string GetVersion()
        {
            string code;
            if (GS.SpeedupOnlyMode)
            {
                code = "SPEEDUP";
            }
            else
            {
                SHA1 sha1 = SHA1.Create();
                byte[] settings = GS.GetHashableData();
                byte[] hash = sha1.ComputeHash(settings);
                code = BitConverter.ToString(hash).Substring(0, 5).Replace("-", "");
            }
            return $"2.1.5+{code}";
        }

        void IGlobalSettings<GlobalSettings>.OnLoadGlobal(GlobalSettings s)
        {
            if (s is null || s.AutoUpdate is null || s.AutoUpdate.UpdateSettingsOnNewVersion && s.AutoUpdate.Version != AutoUpdate.CurrentVersion)
            {
                LogWarn("Auto-updating settings to new defaults.");
                GS = GlobalSettings.Default;
            }
            else
            {
                GS = s;
            }
        }

        GlobalSettings IGlobalSettings<GlobalSettings>.OnSaveGlobal()
        {
            return GS;
        }

        public bool ToggleButtonInsideMenu => true;

        public List<IMenuMod.MenuEntry> GetMenuData(IMenuMod.MenuEntry? toggleButtonEntry)
        {
            string[] bools = [Language.Language.Get("MOH_ON", "MainMenu"), Language.Language.Get("MOH_OFF", "MainMenu")];
            IMenuMod.MenuEntry speedupMode = new("Speedup-only mode", bools, "Disable load-normalization, but continue starting loads before fadeout.", ToggleSpeedupMode, () => GS.SpeedupOnlyMode && GS.AllowFetchBeforeCameraFade ? 0 : 1);
            return [toggleButtonEntry!.Value, speedupMode];
            static void ToggleSpeedupMode(int value)
            {
                bool orig = GS.SpeedupOnlyMode && GS.AllowFetchBeforeCameraFade;
                bool newValue = value == 0;
                if (orig == newValue) return;
                else if (newValue)
                {
                    GS = GS with { SpeedupOnlyMode = true, AllowFetchBeforeCameraFade = true };
                }
                else
                {
                    GS = GS with { SpeedupOnlyMode = false };
                }
                Type.GetType("Modding.ModLoader, Assembly-CSharp", true).GetMethod("UpdateModText", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).Invoke(null, null);
            }
        }
    }
}
