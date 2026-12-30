using DiskCardGame;
using InscryptionAPI.Encounters;
using NevernamedsSigils;
using System;
using System.Collections.Generic;
using System.Text;

namespace NevernamedsInscryptionMod
{
    public static class HouseOfMouseEncounter
    {
        public static void Init()
        {
            EncounterHelper.Create("HouseOfMouseEncounter", NevernamedsTribes.Rodent, EncounterHelper.EasyRegion.Woodland,
                new List<string>() { "BeastNevernamed Dormouse", "BeastNevernamed MethuselahMouse", "BeastNevernamed CrookedMouse" },
                new List<List<EncounterBlueprintData.CardBlueprint>>()
                {
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 1
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Dormouse", 0, 20, 0, "BeastNevernamed MethuselahMouse", 5),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed MethuselahMouse", 2, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed MethuselahMouse", 7, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed MethuselahMouse", 10, 20),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 2
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Dormouse", 0, 20)
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 3
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed MethuselahMouse", 4, 100),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed CrookedMouse", 5, 20, 100),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Dormouse", 9, 20, 100)
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 4
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed BlindMouse", 5, 20, 0)
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 5
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed BlindMouse", 10, 20, 0, "BeastNevernamed RatQueen", 12)
                 },
                });
        }
    }
}