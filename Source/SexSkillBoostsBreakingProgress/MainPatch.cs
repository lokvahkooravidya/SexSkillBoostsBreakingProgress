using HarmonyLib;
using RimWorld;
using rjw;
using RJWSexperience;
using System.Collections.Generic;
using Verse;

namespace SSBBP
{
    public class SSBBP_InitiatorSexStat
    {
        public static float IniSexStat = 0f;
    }
    

    [HarmonyPatch(typeof(SexUtility), nameof(SexUtility.Aftersex))]
    public static class SSBBP_SexUtility_Aftersex_GetInitiatorSexStat
	{
        public static bool Prefix(SexProps props)
        {            
            if (!props.hasPartner() || !props.isRape || !xxx.is_human(props.partner))
                return true;



            SSBBP_InitiatorSexStat.IniSexStat = props.pawn.GetSexStat();
            //Log.Message(props.pawn + " IniSexStat: " + SSBBP_InitiatorSexStat.IniSexStat);
            return true;
        }
    }

    [HarmonyPatch(typeof(AfterSexUtility), nameof(AfterSexUtility.processBrokenPawn))]
	public static class SSBBP_AfterSexUtility_processBrokenPawn_AddInitiatorSexSkilltoEquation
	{
		public static void Postfix(Pawn pawn, List<Trait> addedTraits)
		{
            if (xxx.is_human(pawn) && !pawn.Dead && pawn.records != null)
			{
				if (xxx.has_traits(pawn))
				{
					if (xxx.is_slime(pawn))
						return;

                    if (AfterSexUtility.BodyIsBroken(pawn))
                    {
                        if (SSBBPSettings.SSBBP_Toggle == true)
                        {
                            if (SSBBPSettings.SexSkillDivider == 0f) SSBBPSettings.SexSkillDivider = 1f;

                            if (SSBBPSettings.SSBBP_Log == true)
                            {
                                Log.Message("Initiator sex stat = " + SSBBP_InitiatorSexStat.IniSexStat);
                                Log.Message(xxx.get_pawnname(pawn) + " feelingBroken severity BEFORE Sex Skill: " + pawn.health.hediffSet.GetFirstHediffOfDef(xxx.feelingBroken).Severity);
                            }                            
                                                        
                            //pawn.health.hediffSet.GetFirstHediffOfDef(xxx.feelingBroken).Severity += (SSBBP_InitiatorSexStat.IniSexStat - 0.4f) / 200f;
                            pawn.health.hediffSet.GetFirstHediffOfDef(xxx.feelingBroken).Severity += (SSBBP_InitiatorSexStat.IniSexStat - 0.4f) / SSBBPSettings.SexSkillDivider;

                            if (SSBBPSettings.SSBBP_Log == true) 
                                Log.Message(xxx.get_pawnname(pawn) + " feelingBroken severity AFTER Sex Skill: " + pawn.health.hediffSet.GetFirstHediffOfDef(xxx.feelingBroken).Severity);
                        }
                        else if(SSBBPSettings.SSBBP_Log == true) 
                            Log.Message("SSBBP is disabled."); 
                    }
                }
			}
		}
	}
}
