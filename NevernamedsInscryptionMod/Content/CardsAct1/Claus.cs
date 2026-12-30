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
    static class Claus
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Claus",
                "Claus",
                4,
                4,
                new List<CardMetaCategory> { CardMetaCategory.Rare },
                CardTemple.Nature,
                description: "...Jolly, jolly, jolly is the Claus All-mighty. His toys shall fill the entire earth...",
                bloodCost: 3,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/finalclaus.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/finalclaus_emission.png"),
                abilities: new List<Ability>() { Generosity.ability },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.RareCardBackground },
                tribes: new List<Tribe>() { },
                defaultEvolutionName: "Final Claus"
                );
        }
    }
}