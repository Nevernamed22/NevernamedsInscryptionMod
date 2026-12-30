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
    static class Speck
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed Speck",
                "Speck",
                1,
                1,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "What on earth is this?",
                bloodCost: 0,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/speck.png"),
                abilities: new List<Ability>() { Ability.DrawCopyOnDeath },
                tribes: new List<Tribe>() { Tribe.Reptile },
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/speck_emission.png"),
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.RareCardBackground }
                ).SetExtendedProperty("ExcludeFromFairHand", "true").SetExtendedProperty("MycologistMergedName", "Super Speck");
        }
    }
}
