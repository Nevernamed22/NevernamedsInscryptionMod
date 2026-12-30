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
    static class Gostak
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Gostak",
                "Gostak",
                2,
                1,
                new List<CardMetaCategory> { CardMetaCategory.Rare },
                CardTemple.Nature,
                description: "Colourless green beast, enigmatic distimmer of doshes, none shall know the true form... of the Gostak.",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/gostak.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/gostak_emission.png"),
                abilities: new List<Ability>() { Unspeakable.ability },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.RareCardBackground },
                tribes: new List<Tribe>() {  }
                );
        }
    }
}