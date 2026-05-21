using Verse;

namespace SSBBP
{
    public class SSBBPSettings : ModSettings
    {
        public static float SexSkillDivider = 200f;
        public static bool SSBBP_Toggle = false;
        public static bool SSBBP_IgnoreMasochist = true;
        public static bool SSBBP_Log = false;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref SSBBP_Toggle, "SSBBPSettings_EnableToggle", false);
            Scribe_Values.Look(ref SSBBP_IgnoreMasochist, "SSBBPSettings_IgnoreMasochistToggle", true);
            Scribe_Values.Look(ref SexSkillDivider, "SSBBPSettingsCost", 200f);
            Scribe_Values.Look(ref SSBBP_Log, "SSBBPSettings_EnableLog", false);
        }
    }
}
