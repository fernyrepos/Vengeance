using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace Vengeance
{
    public static class State
    {
        public static List<Pawn> vengeancePawns = new List<Pawn>();
        public static List<Lord> activeVengeanceLords = new List<Lord>();
        public static HashSet<Lord> triggeredLords = new HashSet<Lord>();
        public static ConditionalWeakTable<IncidentParms, Pawn> activeRaidParms = new ConditionalWeakTable<IncidentParms, Pawn>();
        public static bool generatingRaid;
        public const float ReturnRageSeverity = 0.1f;
        public const float FleeRageSeverity = 0.5f;

        private static readonly ConditionalWeakTable<Pawn, VengeancePawnData> pawnData = new ConditionalWeakTable<Pawn, VengeancePawnData>();

        public static VengeancePawnData GetVengeanceData(this Pawn pawn)
        {
            return pawnData.GetValue(pawn, p => new VengeancePawnData());
        }

        public static void ExposeData()
        {
            Scribe_Collections.Look(ref vengeancePawns, "vengeancePawns", LookMode.Reference);
            vengeancePawns ??= new List<Pawn>();
            vengeancePawns.RemoveAll(p => p.DestroyedOrNull());

            Scribe_Collections.Look(ref activeVengeanceLords, "activeVengeanceLords", LookMode.Reference);
            activeVengeanceLords ??= new List<Lord>();
            activeVengeanceLords.RemoveAll(l => l == null);

            Scribe_Collections.Look(ref triggeredLords, "triggeredLords", LookMode.Reference);
            triggeredLords ??= new HashSet<Lord>();
            triggeredLords.RemoveWhere(l => l == null);
        }

        public static void Clear()
        {
            vengeancePawns = new List<Pawn>();
            activeVengeanceLords = new List<Lord>();
            triggeredLords = new HashSet<Lord>();
            activeRaidParms = new ConditionalWeakTable<IncidentParms, Pawn>();
            generatingRaid = false;
        }

        public static Pawn GetVengeancePawn(this Faction faction)
        {
            if (faction == null) return null;
            vengeancePawns.RemoveAll(p => p.Dead || p.Destroyed || p.IsPrisoner);
            var candidates = vengeancePawns.Where(p => p.Faction == faction && Find.WorldPawns.Contains(p)).ToList();
            return candidates.Any() ? candidates.RandomElement() : null;
        }

        public static void RemoveVengeancePawn(Pawn p)
        {
            vengeancePawns.Remove(p);
        }

        public static void SetVengefulRage(Pawn pawn, float severity)
        {
            var hediff = pawn.health.hediffSet.GetFirstHediffOfDef(DefsOf.Vengeance_VengefulRage);
            if (hediff == null)
            {
                pawn.health.AddHediff(DefsOf.Vengeance_VengefulRage);
                hediff = pawn.health.hediffSet.GetFirstHediffOfDef(DefsOf.Vengeance_VengefulRage);
            }
            hediff.Severity = severity;
        }

        public static void TriggerVengeance(Lord lord)
        {
            if (triggeredLords.Contains(lord))
            {
                return;
            }
            triggeredLords.Add(lord);
            var validPawns = lord.ownedPawns.Where(p => !p.Downed && p.Spawned && p.RaceProps.Humanlike).ToList();
            if (!validPawns.Any())
            {
                return;
            }
            var vengeancePawn = validPawns.Find(p => p.GetVengeanceData().vengeanceCount > 0);
            if (vengeancePawn == null)
            {
                vengeancePawn = validPawns.RandomElement();
            }
            var data = vengeancePawn.GetVengeanceData();
            data.vengeanceCount++;
            if (data.vengeanceCount > 10)
            {
                data.vengeanceCount = 10;
            }
            data.isFleeingVengeance = true;
            if (!vengeancePawns.Contains(vengeancePawn))
            {
                vengeancePawns.Add(vengeancePawn);
            }
            while (vengeancePawns.Count > VengeanceMod.settings.maxVengeancePawns)
            {
                var toRemove = vengeancePawns.First(p => p != vengeancePawn);
                toRemove.GetVengeanceData().vengeanceCount = 0;
                toRemove.GetVengeanceData().isFleeingVengeance = false;
                var hediff = toRemove.health.hediffSet.GetFirstHediffOfDef(DefsOf.Vengeance_VengefulRage);
                if (hediff != null)
                {
                    toRemove.health.RemoveHediff(hediff);
                }
                vengeancePawns.Remove(toRemove);
            }
            var index = data.vengeanceCount;
            Find.LetterStack.ReceiveLetter(
                $"Vengeance_Sworn{index}".Translate(vengeancePawn.LabelShort),
                $"Vengeance_SwornDesc{index}".Translate(vengeancePawn.Named("PAWN")),
                LetterDefOf.ThreatSmall,
                vengeancePawn
            );
            SetVengefulRage(vengeancePawn, FleeRageSeverity);
            lord.RemovePawn(vengeancePawn);
            LordMaker.MakeNewLord(vengeancePawn.Faction, new LordJob_FleeVengeance(), vengeancePawn.Map, new List<Pawn> { vengeancePawn });
        }
    }
}
