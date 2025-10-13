using HarmonyLib;
using System.Reflection;
using Verse;

namespace SSBBP
{
	[StaticConstructorOnStartup]
	internal static class First
	{
		static First()
		{
			var har = new Harmony("SSBBP.SexSkillBoostsBreakingProgress");
			har.PatchAll(Assembly.GetExecutingAssembly());
		}
	}
}
