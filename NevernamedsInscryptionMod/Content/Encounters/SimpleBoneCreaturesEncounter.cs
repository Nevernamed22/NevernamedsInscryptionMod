using DiskCardGame;
using InscryptionAPI.Encounters;
using System;
using System.Collections.Generic;
using System.Text;

namespace NevernamedsInscryptionMod
{
    public static class SimpleBoneCreaturesEncounter
    {
        public static void Init()
        {
            EncounterHelper.Create("SimpleBoneCreaturesEncounter", Tribe.Canine, EncounterHelper.EasyRegion.Woodland,
                new List<string>() { "Opossum", "Coyote", "BeastNevernamed Fennec" },
                new List<List<EncounterBlueprintData.CardBlueprint>>()
                {
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 1
                 {
                     EncounterHelper.BuildCardBlueprint("Opossum", 0, 20),
                     EncounterHelper.BuildCardBlueprint("Opossum", 2, 20, 50),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 2
                 {
                     EncounterHelper.BuildCardBlueprint("Opossum", 0, 20, 50),
                     EncounterHelper.BuildCardBlueprint("Opossum", 3, 20, 50),
                     EncounterHelper.BuildCardBlueprint("Opossum", 5, 20, 50),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 3
                 {
                     EncounterHelper.BuildCardBlueprint("Coyote", 0, 20),
                     EncounterHelper.BuildCardBlueprint("Coyote", 9, 20),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 4
                 {

                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 5
                 {
                     EncounterHelper.BuildCardBlueprint("Coyote", 2, 20),
                     EncounterHelper.BuildCardBlueprint("Rattler", 8, 20),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 6
                 {
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 7
                 {
                     EncounterHelper.BuildCardBlueprint("Rattler", 0, 20),
                     EncounterHelper.BuildCardBlueprint("Rattler", 10, 20),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 8
                 {
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 9
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed StuntedGrizzly", 8, 20),
                 },
                });
        }
    }
}