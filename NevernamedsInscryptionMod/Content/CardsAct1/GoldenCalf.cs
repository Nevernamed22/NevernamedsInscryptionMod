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
    static class GoldenCalf
    {
        public static void Init()
        {
            CardInfo card = CardSetupUtility.NewCard("Nevernamed GoldenCalf",
                     "Golden Calf",
                     1,
                     1,
                     new List<CardMetaCategory> { CardMetaCategory.Rare },
                     CardTemple.Nature,
                     description: "It seems to exist to be destroyed...",
                     bloodCost: 1,
                     bonesCost: 0,
                     abilities: new List<Ability>() { Valuable.ability },
                     defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/goldencalf.png"),
                     emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/goldencalf_emission.png"),
                     appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { CardAppearanceBehaviour.Appearance.RareCardBackground, CardAppearanceBehaviour.Appearance.GoldEmission },
                     tribes: new List<Tribe>() { Tribe.Hooved },
                     traits: new List<Trait>() { Trait.Goat },
                     defaultEvolutionCard: "BeastNevernamed GoldenBull",
                     transformerForm: "BeastNevernamed GoldenBull",
                     twisterForm: "BeastNevernamed GoldenBull",
                     venatorForm: "BeastNevernamed GoldenBull"
                     );
            card.SetExtendedProperty("CustomValuablePayoutAmount", "5");
            card.SetExtendedProperty("ReflexiveTransformation", "BeastNevernamed GoldenBull");
            card.SetExtendedProperty("StartledTransformation", "BeastNevernamed GoldenBull");

            CardInfo bull = CardSetupUtility.NewCard("Nevernamed GoldenBull",
                    "Golden Bull",
                    3,
                    7,
                    new List<CardMetaCategory> {  },
                    CardTemple.Nature,
                    description: "",
                    bloodCost: 3,
                    bonesCost: 0,
                    abilities: new List<Ability>() { Valuable.ability, GoldDigger.ability },
                    defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/goldenbull.png"),
                    emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/goldenbull_emission.png"),
                    appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { CardAppearanceBehaviour.Appearance.RareCardBackground, CardAppearanceBehaviour.Appearance.GoldEmission },
                    tribes: new List<Tribe>() { Tribe.Hooved },
                    traits: new List<Trait>() { Trait.Goat }
                    );
            card.SetExtendedProperty("CustomValuablePayoutAmount", "5");
        }
    }
}