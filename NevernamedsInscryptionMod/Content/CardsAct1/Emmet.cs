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
    static class Emmet
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed Emmet",
                "Emmet",
                0,
                2,
                new List<CardMetaCategory>() { CardMetaCategory.Rare, CardMetaCategory.GBCPlayable, CardMetaCategory.GBCPack },
                CardTemple.Nature,
                description: "The Emmet, emissary of antkind.",
                bloodCost: 2,
                bonesCost: 0,
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.RareCardBackground },
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("emmet")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("emmet", true)),
                pixelTex: Tools.LoadTex(Plugin.ArachnophobiaPixelPortrait("emmet")),
                abilities: new List<Ability>() { },
                tribes: new List<Tribe>() {Tribe.Insect },
                variableStat: AntPlusTwo.specialStatIcon,
                specialAbilities: new List<SpecialTriggeredAbility>() { AntPlusTwo.ability },
                traits: new List<Trait>() { Trait.Ant },
                defaultEvolutionName: "Royal Emmet"
                );
        }
    }
}