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
    static class SkunkApe
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed SkunkApe",
                "Skunk Ape",
                3,
                3,
                new List<CardMetaCategory> { CardMetaCategory.Rare },
                CardTemple.Nature,
                description: "A disgusting hominid. He is smelled long before he is seen.",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/skunkape.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/skunkape_emission.png"),
                abilities: new List<Ability>() { VeryStinky.ability },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.RareCardBackground },
                tribes: new List<Tribe>() {  }
                );
        }
    }
}