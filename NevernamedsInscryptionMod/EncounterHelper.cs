using DiskCardGame;
using InscryptionAPI.Encounters;
using System;
using System.Collections.Generic;
using System.Text;
using InscryptionAPI.Regions;

namespace NevernamedsInscryptionMod
{
    public static class EncounterHelper
    {
        public static EncounterBlueprintData Create(string name, Tribe dominantTribe, EasyRegion region, List<string> randomReplacementCards, List<List<EncounterBlueprintData.CardBlueprint>> turns)
        {
            EncounterBlueprintData data = EncounterManager.New($"Nevernamed_{name}");
            data.SetDifficulty(1, 15);
            data.AddDominantTribes(dominantTribe);
            data.AddRandomReplacementCards(randomReplacementCards.ToArray());
            data.AddTurnMods(new[] { new EncounterBlueprintData.TurnModBlueprint() { turn = 1, applyAtDifficulty = 1, } });

            foreach (List<EncounterBlueprintData.CardBlueprint> turn in turns)
            {
                data.AddTurn(turn.ToArray());
            }

            EncounterManager.Add(data);
            if (region != EasyRegion.None && Plugin.encountersEnabled.Value == true)
            {
                string enc = "";
                switch (region)
                {
                    case EasyRegion.Woodland: enc = "Forest"; break;
                    case EasyRegion.Wetland: enc = "Wetlands"; break;
                    case EasyRegion.Alpine: enc = "Alpine"; break;
                }
                GetRegionData(enc).AddEncounters(new EncounterBlueprintData[] { data });
            }

            return data;
        }
        public static CardInfo  RegisterTerrain(this CardInfo info, EasyRegion region)
        {
            if (region != EasyRegion.None && Plugin.terrainsEnabled.Value == true)
            {
                string enc = "";
                switch (region)
                {
                    case EasyRegion.Woodland: enc = "Forest"; break;
                    case EasyRegion.Wetland: enc = "Wetlands"; break;
                    case EasyRegion.Alpine: enc = "Alpine"; break;
                }
                GetRegionData(enc).AddTerrainCards(new string[] { info.name });
            }
            return info;
        }
        public static RegionData GetRegionData(string RegionName)
        {
            RegionData result = RegionManager.BaseGameRegions[0];
            for (int i = 0; i < RegionManager.BaseGameRegions.Count; i++)
            {
                if (RegionManager.BaseGameRegions[i].name == RegionName)
                {
                    result = RegionManager.BaseGameRegions[i];
                }
            }
            return result;
        }
        public static EncounterBlueprintData.CardBlueprint BuildCardBlueprint(string name, int minDif, int maxDif, int randomReplacementChance = 0, string difficultyReplacement = "Grizzly", int difficultyReplacementLevel = -1)
        {
            return new EncounterBlueprintData.CardBlueprint()
            {
                card = CardLoader.GetCardByName(name),
                minDifficulty = minDif,
                maxDifficulty = maxDif,
                randomReplaceChance = randomReplacementChance,
                difficultyReplace = difficultyReplacementLevel != -1,
                difficultyReq = difficultyReplacementLevel,
                replacement = difficultyReplacementLevel != -1 ? CardLoader.GetCardByName(difficultyReplacement) : null
            };
        }

        public enum EasyRegion
        {
            None,
            Woodland,
            Wetland,
            Alpine
        }
    }
}
