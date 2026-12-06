using HarmonyLib;
using UnityEngine;
using Verse;

namespace Vengeance
{
    public class VengeanceMod : Mod
    {
        public static VengeanceSettings settings;

        public VengeanceMod(ModContentPack pack) : base(pack)
        {
            settings = GetSettings<VengeanceSettings>();
            new Harmony("VengeanceMod").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            settings.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory()
        {
            return Content.Name;
        }
    }
}
