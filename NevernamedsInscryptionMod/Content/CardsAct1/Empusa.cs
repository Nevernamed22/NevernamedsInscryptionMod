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
    static class Empusa
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Empusa",
                "Empusa",
                1,
                3,
                new List<CardMetaCategory> { CardMetaCategory.Rare },
                CardTemple.Nature,
                description: "Do not give me that look. I can assure you, there is more to this card than meets the eye.",
                bloodCost: 2,
                bonesCost: 0,
                abilities: new List<Ability>() { Cute.ability, Allure.ability },
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/empusa.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/empusa_emission.png"),
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { CardAppearanceBehaviour.Appearance.RareCardBackground, },
                tribes: new List<Tribe>() { },
                specialAbilities: new List<SpecialTriggeredAbility>() { OpposedShifter.ability }
                ).SetExtendedProperty("OpposedShifterTransformation", "BeastNevernamed EmpusaShifted");

            CardSetupUtility.NewCard("EmpusaShifted",
                "Empusa",
                3,
                3,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "Do not give me that look. I can assure you, there is more to this card than meets the eye.",
                bloodCost: 2,
                bonesCost: 0,
                abilities: new List<Ability>() { Ability.Deathtouch, Vampiric.ability },
                defaultTex: Tools.LoadTex(Plugin.arachnophobiaMode.Value ? "NevernamedsInscryptionMod/Resources/ArachnophobiaMode/empusaphobia.png" : "NevernamedsInscryptionMod/Resources/Cards/empusa_beast.png"),
                emissionTex: Tools.LoadTex(Plugin.arachnophobiaMode.Value ? "NevernamedsInscryptionMod/Resources/ArachnophobiaMode/empusaphobia_emission.png" : "NevernamedsInscryptionMod/Resources/Cards/empusa_beast_emission.png"),
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { CardAppearanceBehaviour.Appearance.RareCardBackground, },
                tribes: new List<Tribe>() { },
                specialAbilities: new List<SpecialTriggeredAbility>() { UnopposedShifter.ability }
                ).SetExtendedProperty("UnopposedShifterTransformation", "BeastNevernamed Empusa");
        }
    }
}