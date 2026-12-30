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
    static class MossMan
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("MossMan",
                "Moss Man",
                3,
                1,
                new List<CardMetaCategory> { CardMetaCategory.Rare },
                CardTemple.Nature,
                description: "Where does the foliage end and the flesh begin? ...surely it must end?",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/mossman.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/mossman_emission.png"),
                abilities: new List<Ability>() { Verdant.ability },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.RareCardBackground },
                tribes: new List<Tribe>() { },
                defaultEvolutionName: "Judith"
                );
        }
    }
}