using HarmonyLib;
using RimWorld;
using Verse;
using System.Linq;

namespace ESCP_RaceTools
{

    [HarmonyPatch(typeof(IdeoFoundation), nameof(IdeoFoundation.GetRandomIconDef))]
    public static class IdeoFoundation_GetRandomIconDef_Patch
    {
        public static void Postfix(Ideo ideo, ref IdeoIconDef __result)
        {
            if (DefDatabase<IdeoIconDef>.AllDefs.Where(x => x.memes != null && x.defName.StartsWith("ESCP_") && x.CanBeChosenForIdeo(ideo)).TryRandomElement(out IdeoIconDef icon))
            {
                __result = icon;
            }
        }
    }
}
