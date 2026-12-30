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
    static class KurinyiBog
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed KurinyiBog",
                "Kurinyi Bog",
                0,
                3,
                new List<CardMetaCategory> { CardMetaCategory.Rare },
                CardTemple.Nature,
                description: "Altar to an unseen god. It offers its boons to your most timid beasts.",
                bloodCost: 0,
                bonesCost: 2,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/kurinyibog.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/kurinyibog_emission.png"),
                abilities: new List<Ability>() { Totemic.ability },
                tribes: new List<Tribe>() { Tribe.Bird },
                traits: new List<Trait>() { Trait.Terrain },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance>() { CustomAppearances.RareTerrainBackground },
                defaultEvolutionName: "The Chicken God"
                );
        }
    }
}