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
    static class Chol
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Chol",
                "Chol",
                2,
                2,
                new List<CardMetaCategory> { CardMetaCategory.Rare },
                CardTemple.Nature,
                description: "The biblical phoenix of sand. Death and life shall be as numerous as grains in the desert...",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/chol.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/chol_emission.png"),
                abilities: new List<Ability>() { Ability.DoubleDeath },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.RareCardBackground },
                tribes: new List<Tribe>() { Tribe.Bird }
                );
        }
    }
}