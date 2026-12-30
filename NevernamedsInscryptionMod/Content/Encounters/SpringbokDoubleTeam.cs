using DiskCardGame;
using InscryptionAPI.Encounters;
using NevernamedsSigils;
using System;
using System.Collections.Generic;
using System.Text;

namespace NevernamedsInscryptionMod
{
    public static class SpringbokDoubleTeam
    {
        public static void Init()
        {
            EncounterHelper.Create("SpringbokDoubleTeam", Tribe.Hooved, EncounterHelper.EasyRegion.Woodland,
                new List<string>() { "Elk", "BeastNevernamed WastingDeer" },
                new List<List<EncounterBlueprintData.CardBlueprint>>()
                {
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 1
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Springbok", 0, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Springbok", 4, 20),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 2
                 {
                     EncounterHelper.BuildCardBlueprint("ElkCub", 0, 20, 50)
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 3
                 {
                     EncounterHelper.BuildCardBlueprint("ElkCub", 5, 20, 10),
                     EncounterHelper.BuildCardBlueprint("ElkCub", 10, 20, 50)
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 4
                 {
                     EncounterHelper.BuildCardBlueprint("Moose", 3, 8, 0)
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 5
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Silkworm", 2, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Silkworm", 6, 20)
                 },
                });
        }
    }
}