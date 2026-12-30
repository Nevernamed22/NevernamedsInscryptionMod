using APIPlugin;
using DiskCardGame;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using NevernamedsSigils;

namespace NevernamedsInscryptionMod
{
    static class CrabSpider
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed CrabSpider",
                "Crab Spider",
                1,
                3,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, CardMetaCategory.GBCPack, CardMetaCategory.GBCPlayable },
                CardTemple.Nature,
                description: "The hardy crab spider, it clings relentlessly to any source of food or warmth.",
                bloodCost: 1,
                bonesCost: 0,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("crabspider")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("crabspider", true)),
                pixelTex: Tools.LoadTex(Plugin.ArachnophobiaPixelPortrait("crabspider")),
                abilities: new List<Ability>() { Ability.MoveBeside },
                tribes: new List<Tribe>() { NevernamedsTribes.Arachnid },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { },
                defaultEvolutionName: "Srab Crider"
                );
        }
    }
}
