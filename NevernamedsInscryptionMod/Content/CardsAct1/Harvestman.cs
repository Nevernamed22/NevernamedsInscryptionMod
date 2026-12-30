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
    static class Harvestman
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed Harvestman",
                "Harvestman",
                1,
                1,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "The miniature harvestman arachnid. Its legs are not so long from up here...",
                bloodCost: 0,
                bonesCost: 4,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("harvestman")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("harvestman", true)),
                abilities: new List<Ability>() { FringeStrike.ability },
                tribes: new List<Tribe>() { NevernamedsTribes.Arachnid },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { },
                defaultEvolutionName: "Twisted Harvester"
                );
        }
    }
}
