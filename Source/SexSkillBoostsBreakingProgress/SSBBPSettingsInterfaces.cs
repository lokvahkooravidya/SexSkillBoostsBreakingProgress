using UnityEngine;

using RimWorld;
using Verse;

namespace SSBBP
{
    public class SSBBPSettingsInterfaces : Mod
    {
        public static SSBBPSettings settings;
        public SSBBPSettingsInterfaces(ModContentPack content) : base(content)
        {
            settings = GetSettings<SSBBPSettings>();
        }

        public override string SettingsCategory() => "SSBBPSettings".Translate();

        public override void DoSettingsWindowContents(Rect inRect)
        {
            checked
            {
                Listing_Standard listing_Standard = new Listing_Standard();
                listing_Standard.Begin(inRect);

                listing_Standard.CheckboxLabeled("SSBBPSettings_EnableToggle".Translate(), ref SSBBPSettings.SSBBP_Toggle, "SSBBPSettings_EnableToggleTooltip".Translate());
                listing_Standard.Gap(12f);

                float divider = listing_Standard.SliderLabeled("SSBBPSettingsCost".Translate(SSBBPSettings.SexSkillDivider.ToString("0.##")), SSBBPSettings.SexSkillDivider, 1, 300, 0.6f, "SSBBPSettingsCostTooltip".Translate());
                SSBBPSettings.SexSkillDivider = GenMath.RoundTo(divider, 50f);
                listing_Standard.Gap(12f);

                listing_Standard.CheckboxLabeled("SSBBPSettings_IgnoreMasochistToggle".Translate(), ref SSBBPSettings.SSBBP_IgnoreMasochist, "SSBBPSettings_IgnoreMasochistToggleTooltip".Translate());
                listing_Standard.Gap(12f);

                listing_Standard.CheckboxLabeled("SSBBPSettings_EnableLog".Translate(), ref SSBBPSettings.SSBBP_Log);

                listing_Standard.End();
                //settings.Write();
            }
        }
        public override void WriteSettings()
        {
            base.WriteSettings();
        }
    }
}