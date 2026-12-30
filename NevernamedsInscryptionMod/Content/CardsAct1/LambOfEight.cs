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
    static class LambOfEight
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed LambOfEight",
                "Lamb of Eight",
                1,
                1,
                new List<CardMetaCategory> { CardMetaCategory.Rare },
                CardTemple.Nature,
                description: "The Agnus Octipes. The old philosophers had no answers for its monstrous form.",
                bloodCost: 1,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/lambofeight.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/lambofeight_emission.png"),
                abilities: new List<Ability>() { MasterOfBone.ability },
                tribes: new List<Tribe>() { Tribe.Hooved },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.RareCardBackground },
                traits: new List<Trait>() { Trait.Goat },
                defaultEvolutionName: "Lamb of Nine"
                );
        }
    }
}