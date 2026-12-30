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
    static class GoldenRodent
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("GoldenRodent",
                "Golden Rodent",
                1,
                4,
                new List<CardMetaCategory> { CardMetaCategory.Rare },
                CardTemple.Nature,
                description: "A quixotic glistering mouse. Its beady eyes witness every permutation of your deck...",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/goldenrodent.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/goldenrodent_emission.png"),
                abilities: new List<Ability>() { AllSeeing.ability },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.RareCardBackground, CardAppearanceBehaviour.Appearance.GoldEmission },
                tribes: new List<Tribe>() { NevernamedsTribes.Rodent },
                preventSigilVictim: true
                );
        }
    }
}