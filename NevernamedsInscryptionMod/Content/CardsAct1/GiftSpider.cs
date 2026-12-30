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
    static class GiftSpider
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed GiftSpider",
                "Gift Spider",
                1,
                2,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "A humble spider. It comes bearing a gift.",
                bloodCost: 0,
                bonesCost: 4,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("giftspider")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("giftspider", true)),
                abilities: new List<Ability>() { GiftBearerCustom.ability },
                tribes: new List<Tribe>() { NevernamedsTribes.Arachnid },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { }
                );
        }
    }
}
