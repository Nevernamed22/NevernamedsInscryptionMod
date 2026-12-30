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
    static class MoreFish
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed MoreFish",
                "More Fish",
               0,
               1,
                new List<CardMetaCategory> { CardMetaCategory.Rare },
                CardTemple.Nature,
                description: "The bloated, everpregnant guppy... it always contains more fish...",
                bonesCost: 3,
                tribes: new List<Tribe>() { },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.RareCardBackground },
                abilities: new List<Ability>() { GiftBearerCustom.ability },
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/morefish.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/morefish_emission.png"),
                defaultEvolutionName: "Even More Fish"
                ).SetExtendedProperty("GiftBearerCustomPoolIdentifier", "FishbotFishPool").SetExtendedProperty("FishbotFishPool", "true");

            CardSetupUtility.NewCard("Nevernamed BadFish",
                "Bad Fish",
               0,
               1,
                new List<CardMetaCategory> {  },
                CardTemple.Nature,
                description: "",
                bonesCost: 3,
                tribes: new List<Tribe>() { },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.RareCardBackground },
                abilities: new List<Ability>() { Ability.BuffEnemy, Ability.Brittle },
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/badfish.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/badfish_emission.png"),
                defaultEvolutionName: "Less Bad Fish"
                ).SetExtendedProperty("FishbotFishPool", "true");

            CardSetupUtility.NewCard("Nevernamed GoodFish",
                "Good Fish",
               2,
               2,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "",
                bonesCost: 6,
                tribes: new List<Tribe>() { },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.RareCardBackground },
                abilities: new List<Ability>() { Ability.Reach, Ability.Sentry, Ability.Sharp, Ability.Sniper },
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/goodfish.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/goodfish_emission.png"),
                defaultEvolutionName: "Better Fish"
                ).SetExtendedProperty("FishbotFishPool", "true");
        }
    }
}