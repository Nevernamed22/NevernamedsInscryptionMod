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
    static class DeadHart
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed DeadHart",
                "Dead Hart",
                0,
                4,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/deadhart.png"),
                abilities: new List<Ability>() { Ability.Strafe },
                tribes: new List<Tribe>() { Tribe.Hooved },
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/deadhart_emission.png"),
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() {  },
                specialAbilities: new List<SpecialTriggeredAbility>() { BoundlessSlaughter.ability },
                variableStat: BoundlessSlaughter.specialStatIcon
                );
        }
    }
}
