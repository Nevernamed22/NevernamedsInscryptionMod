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
    static class Luison
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed Luison",
                "Luison",
                1,
                4,
                new List<CardMetaCategory> { CardMetaCategory.Rare },
                CardTemple.Nature,
                description: "The deformed thirteenth son. Death has no hold on him, as he will always be born again...",
                bloodCost: 0,
                bonesCost: 4,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/luison.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/luison_emission.png"),
                abilities: new List<Ability>() { Afterlife.ability },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CardAppearanceBehaviour.Appearance.RareCardBackground },
                tribes: new List<Tribe>() { Tribe.Canine },
                defaultEvolutionName: "Thirteenth Son"
                );
        }
    }
}