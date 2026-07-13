using MelonLoader;
using BoneLib;

[assembly: MelonInfo(typeof(InstaTest.Core), "InstaTest", "1.0.0", "HL2H0")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace InstaTest
{
    public class Core : MelonMod
    {
        private string _levelBarcode;
        private string _previousLevelBarcode;
        
        private bool _usingInstaTest = false;   

        public override void OnInitializeMelon()
        {
            _levelBarcode = GetLevelBarcode();
            if (_levelBarcode != null && _usingInstaTest)
            {
                SetLevelBarcode(_levelBarcode);
                LoggerInstance.Msg($"Launching BONELAB With Barcode : {_levelBarcode}");
                Hooking.OnLevelLoaded += OnLevelLoaded;
            }
            else LoggerInstance.Msg("No level barcode specified, running game normally");
        }

        private void OnLevelLoaded(LevelInfo obj)
        {
            LoggerInstance.Msg("Level loaded. Resetting level barcode");
            MelonPreferences.SetEntryValue("BootstrapOverride", "LevelBarcode",  _previousLevelBarcode);
            MelonPreferences.GetCategory("BootstrapOverride").SaveToFile();
        }

        private string GetLevelBarcode()
        {
            var args = Environment.GetCommandLineArgs();
            
            if (args.Contains("--insta-test"))
            {
                var barcode = args[args.IndexOf("--insta-test") + 1];
                _usingInstaTest = true;
                return barcode;
            }
            
            return null;
        }

        private void SetLevelBarcode(string barcode)
        {
            var bootstrapBarcode = MelonPreferences.GetEntry<string>("BootstrapOverride", "LevelBarcode");
            if (bootstrapBarcode == null)
            {
                LoggerInstance.Error("Couldn't find BootstrapOverride preferences");
                return;
            }
            
            _previousLevelBarcode = bootstrapBarcode.Value;
            
            MelonPreferences.SetEntryValue("BootstrapOverride", "LevelBarcode", barcode);
        }
    }
}