using DiskCardGame;
using InscryptionAPI.Encounters;
using System;
using System.Collections.Generic;
using System.Text;

namespace NevernamedsInscryptionMod
{
    public static class ThickLizardEncounter
    {
        public static void Init()
        {
            EncounterHelper.Create("ThickLizardEncounter", Tribe.Reptile, EncounterHelper.EasyRegion.Wetland,
                new List<string>() { "Skink", "Bullfrog", "BeastNevernamed PoppingToad" },
                new List<List<EncounterBlueprintData.CardBlueprint>>()
                {
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 1
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed ThickLizard", 0, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed ThickLizard", 0, 20, 100),
                     EncounterHelper.BuildCardBlueprint("Skink", 8, 20),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 2
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed ThickLizard", 7, 11, 100),
                     EncounterHelper.BuildCardBlueprint("Skink", 12, 20, 0, "BeastNevernamed ThickLizard", 13),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 3
                 {
                     EncounterHelper.BuildCardBlueprint("Skink", 0, 20),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 4
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed FireflySquid", 0, 20),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 5
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Mugwump", 9, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed ThickLizard", 0, 20, 0,"BeastNevernamed ThornyDevil", 8),              
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 6
                 {
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 7
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Vodyanoy", 13, 20),
                 },
                });
        }
    }
}