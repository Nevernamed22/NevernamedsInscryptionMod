using APIPlugin;
using DiskCardGame;
using NevernamedsSigils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace NevernamedsInscryptionMod
{
    static class Isopod
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed Isopod",
                "Isopod",
                1,
                1,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "A weak, yet armored isopod from deep beneath the waves...",
                bloodCost: 0,
                bonesCost: 3,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("isopod")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("isopod", true)),
                abilities: new List<Ability>() { Ability.DeathShield },
                tribes: new List<Tribe>() { NevernamedsTribes.Crustacean },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { },
                defaultEvolutionCard: "BeastNevernamed TitanicIsopod"
                );
        }
    }
}