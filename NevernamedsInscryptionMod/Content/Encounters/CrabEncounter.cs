using DiskCardGame;
using InscryptionAPI.Encounters;
using NevernamedsSigils;
using System;
using System.Collections.Generic;
using System.Text;

namespace NevernamedsInscryptionMod
{
    public static class CrabEncounter
    {
        public static void Init()
        {
            EncounterHelper.Create("CrabEncounter", NevernamedsTribes.Crustacean, EncounterHelper.EasyRegion.Wetland,
                new List<string>() { "BeastNevernamed FrogCrab", "BeastNevernamed MoleCrab" },
                new List<List<EncounterBlueprintData.CardBlueprint>>()
                {
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 1
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed PeaCrab", 0, 20, 0, "BeastNevernamed Crab", 8),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed PeaCrab", 2, 20, 0, "BeastNevernamed Crab", 10),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 2
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Crab", 0, 20, 50)
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 3
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed PeaCrab", 2, 20, 10),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Crab", 8, 20, 50)
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 4
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed SeaSpider", 2, 20, 0)
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 5
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed KingCrab", 8, 20, 0, "BeastNevernamed Karkinos", 14)
                 },
                });
        }
    }
}