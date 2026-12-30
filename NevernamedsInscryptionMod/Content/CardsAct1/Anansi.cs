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
    static class Anansi
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed Anansi",
                "Anansi",
                1,
                5,
                new List<CardMetaCategory> { CardMetaCategory.Rare },
                CardTemple.Nature,
                description: "Anansi, the many legged trickster. He attacks multiple times per turn, in flagrant disregard for the rules.",
                bloodCost: 2,
                bonesCost: 0,
                abilities: new List<Ability>() { },
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("anansi")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("anansi", true)),
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { CardAppearanceBehaviour.Appearance.RareCardBackground, },
                tribes: new List<Tribe>() { NevernamedsTribes.Arachnid },
                allStrikesDoubled: true,
                defaultEvolutionName: "Trickster God"
                ) ;
        }
    }
}