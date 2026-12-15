using System.Collections.Generic;

namespace SizeMatters
{
    public class VirtualTonnage
    {
        public float LightTurret = 40f;
        public float MediumTurret = 60f;
        public float HeavyTurret = 80f;
        public float DefaultTurret = 100f;

        public float Building = 60f;
    }

    public class ModConfig
    {
        public float TonnageDivisor = 5.0f;
        public int ModifierCap = 5;

        public float TonnageCapMin = 20f;
        public float TonnageCapMax = 150f;
        
        public VirtualTonnage VirtualTonnage = new();
		public Dictionary<string, float> UnitTonnageRatio = [];

		public Dictionary<string, float> StatisticsToAddPerTon = [];
        public string IgnoreSizeModifierTag = "IgnoreSizeMatters";

        public void LogConfig()
        {
            Mod.Log.Info?.Log("=== MOD CONFIG BEGIN ===");
            Mod.Log.Info?.Log($"");
            Mod.Log.Info?.Log($"  TonnageDivisor: {this.TonnageDivisor}  TonnageCap - Min: {this.TonnageCapMin}  Max: {this.TonnageCapMax}  ModifierCap: {this.ModifierCap} IgnoreTag: {this.IgnoreSizeModifierTag}");
            Mod.Log.Info?.Log($"  UnitTonnageRatio:");
            foreach (string stat in this.UnitTonnageRatio.Keys)
            {
                Mod.Log.Info?.Log($"    {stat}: {this.UnitTonnageRatio[stat]}");
            }
            Mod.Log.Info?.Log($"  Virtual Tonnage - Turrets => light: {this.VirtualTonnage.LightTurret}  medium: {this.VirtualTonnage.MediumTurret}  heavy: {this.VirtualTonnage.HeavyTurret}");
            Mod.Log.Info?.Log($"  Virtual Tonnage - Building: {this.VirtualTonnage.Building}");
            Mod.Log.Info?.Log($"  StatisticsToAddPerTon:");
            foreach (string stat in this.StatisticsToAddPerTon.Keys)
            {
                Mod.Log.Info?.Log($"    {stat}: {this.StatisticsToAddPerTon[stat]}");
            }

            Mod.Log.Info?.Log("=== MOD CONFIG END ===");
        }

        public void Init()
        {

        }
    }
}

