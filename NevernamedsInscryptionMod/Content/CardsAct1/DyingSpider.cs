using APIPlugin;
using DiskCardGame;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using NevernamedsSigils;
using InscryptionAPI.Card;

namespace NevernamedsInscryptionMod
{
    static class DyingSpider
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed DyingSpider",
                "Dying Spider",
                0,
                2,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "A poor arachnid, caught in the throws of death. I will allow you to play it for free.",
                bloodCost: 0,
                bonesCost: 0,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("dyingspider")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("dyingspider", true)),
                pixelTex: Tools.LoadTex(Plugin.ArachnophobiaPixelPortrait("dyingspider")),
                abilities: new List<Ability>() { Doomed.ability },
                tribes: new List<Tribe>() { NevernamedsTribes.Arachnid },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { }
                ).SetExtendedProperty("ExcludeFromFairHand", "True");
        }
    }
}
