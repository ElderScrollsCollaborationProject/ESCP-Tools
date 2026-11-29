using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ESCP.Factions
{
    [HarmonyPatch(typeof(PawnGenerator), nameof(PawnGenerator.GeneratePawn), new[] { typeof(PawnGenerationRequest) })]
    public static class PawnGenerator_GuildMemberIdeo_Patch
    {
        static readonly AccessTools.FieldRef<Pawn_IdeoTracker, Ideo> ideoRef =
            AccessTools.FieldRefAccess<Pawn_IdeoTracker, Ideo>("ideo");

        static readonly List<Ideo> homeIdeos = new List<Ideo>();
        static readonly List<Ideo> raceIdeos = new List<Ideo>();

        public static void Postfix(Pawn __result, PawnGenerationRequest request)
        {
            Faction guild = __result?.Faction;
            if (guild == null || !guild.def.hidden || !guild.def.defName.StartsWith("ESCP_") || request.FixedIdeo != null || __result.ideo?.Ideo == null)
                return;

            XenotypeDef xenotype = __result.genes?.Xenotype;
            homeIdeos.Clear();
            raceIdeos.Clear();
            foreach (Faction f in Find.FactionManager.AllFactionsListForReading)
            {
                Ideo ideo = f.ideos?.PrimaryIdeo;
                XenotypeSet set = f.def.xenotypeSet;
                if (ideo == null || set == null || f.def.hidden || f.IsPlayer || f.defeated || !f.def.defName.StartsWith("ESCP_"))
                    continue;
                for (int i = 0; i < set.Count; i++)
                {
                    if (set[i].chance < 0.5f)
                        continue;
                    raceIdeos.Add(ideo);
                    if (set[i].xenotype == xenotype)
                        homeIdeos.Add(ideo);
                    break;
                }
            }

            if (homeIdeos.TryRandomElement(out Ideo home) || raceIdeos.TryRandomElement(out home))
            {
                ideoRef(__result.ideo) = null;
                __result.ideo.SetIdeo(home);
            }
        }
    }
}
