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
    static class Trunko
    {
        public static void Init()
        {
            CardInfo card = CardSetupUtility.NewCard("Nevernamed Trunko",
                     "Trunko",
                     0,
                     2,
                     new List<CardMetaCategory> { CardMetaCategory.Rare },
                     CardTemple.Nature,
                     description: "A rancid globster. Always seems to wash ashore at the start of battle...",
                     bloodCost: 0,
                     bonesCost: 10,
                     abilities: new List<Ability>() { Quickdraw.ability },
                     defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/trunko.png"),
                     emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/trunko_emission.png"),
                     appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { CustomAppearances.RareTerrainBackground },
                     tribes: new List<Tribe>() {  },
                     traits: new List<Trait>() { Trait.Terrain },
                     preventSigilVictim: true,
                     defaultEvolutionName: "Rampaging Trunko"
                     ).SetExtendedProperty("AlwaysValidForCampfire", "true");
        }
    }
}