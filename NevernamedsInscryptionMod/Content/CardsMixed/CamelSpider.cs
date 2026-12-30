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
    static class CamelSpider
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed CamelSpider",
                "Camel Spider",
                2,
                1,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "The Camel Spider... an unpleasant arachnid to even gaze upon.",
                bloodCost: 0,
                bonesCost: 5,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("camelspider")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("camelspider", true)),
                abilities: new List<Ability>() { Fearsome.ability },
                tribes: new List<Tribe>() { NevernamedsTribes.Arachnid },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { }
                );
        }
    }
}
