using DiskCardGame;
using InscryptionAPI.Encounters;
using System;
using System.Collections.Generic;
using System.Text;

using NevernamedsSigils;

namespace NevernamedsInscryptionMod
{
    public static class MacracanthaEncounter
    {
        public static void Init()
        {
            EncounterHelper.Create("MacracanthaEncounter", NevernamedsTribes.Arachnid, EncounterHelper.EasyRegion.Woodland,
                new List<string>() { "BeastNevernamed JumpingSpider" },
                new List<List<EncounterBlueprintData.CardBlueprint>>()
                {
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 1
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Macracantha", 0, 20, 0, "BeastNevernamed MacracanthaBi", 9),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed Macracantha", 5, 20, 0, "BeastNevernamed MacracanthaBi", 10),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 2
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed JumpingSpider", 0, 20),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 3
                 {
                      EncounterHelper.BuildCardBlueprint("BeastNevernamed JumpingSpider", 0, 20, 0, "BeastNevernamed CrabSpider", 8),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed JumpingSpider", 5, 20, 0, "BeastNevernamed CrabSpider", 12),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 4
                 {

                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 5
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed MacracanthaBi", 7, 20, 0, "BeastNevernamed MacracanthaTri", 10),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed MacracanthaBi", 9, 20, 0, "BeastNevernamed MacracanthaTri", 12),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 6
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed JumpingSpider", 5, 20),

                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 7
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed WanderingSpider", 8, 20),
                 },
                 new List<EncounterBlueprintData.CardBlueprint>() //Turn 8
                 {
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed WanderingSpider", 6, 20),
                     EncounterHelper.BuildCardBlueprint("BeastNevernamed WanderingSpider", 11, 20),
                 },
                });
        }
    }
}