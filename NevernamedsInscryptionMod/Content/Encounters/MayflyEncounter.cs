using DiskCardGame;
using InscryptionAPI.Encounters;
using System;
using System.Collections.Generic;
using System.Text;

namespace NevernamedsInscryptionMod
{
    public static class MayflyEncounter
    {
        public static void Init()
        {
           EncounterHelper.Create("MayflySwarm", Tribe.Insect, EncounterHelper.EasyRegion.Wetland,
               new List<string>() { "Bee", "BeastNevernamed KillerBee" },
               new List<List<EncounterBlueprintData.CardBlueprint>>()
               {
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 1
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 0, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 6, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 10, 20, 0, "BeastNevernamed MayflySwarm", 14),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 10, 20, 0, "BeastNevernamed MayflySwarm", 11),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 2
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 0, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 2, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 10, 20),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 3
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 0, 20, 25),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 2, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 6, 20, 50),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 10, 20),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 4
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 0, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 0, 20, 25),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 2, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 10, 20, 100),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 5
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 0, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 2, 20, 50),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 6, 20, 100),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 0, 20, 0, "BeastNevernamed MayflySwarm", 7),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 6
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 2, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 3, 20, 65),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 0, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mayfly", 0, 20, 0, "BeastNevernamed MayflySwarm", 7),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 7
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed MayflySwarm", 10, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed MayflySwarm", 10, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed MayflySwarm", 14, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed MayflySwarm", 14, 20),
                 }

               });
        }
    }
}
