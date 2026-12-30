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
    static class Menhir
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed Menhir",
                  "Menhir",
                  0,
                  4,
                  new List<CardMetaCategory> { },
                  CardTemple.Nature,
                  description: "",
                  bloodCost: 0,
                  bonesCost: 0,
                  abilities: new List<Ability>() { Ability.MadeOfStone, Ability.BuffNeighbours},
                  defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/Terrain/menhir.png"),
                  emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/Terrain/menhir_emission.png"),
                  appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { CardAppearanceBehaviour.Appearance.TerrainBackground, CardAppearanceBehaviour.Appearance.TerrainLayout,  CardAppearanceBehaviour.Appearance.DefaultEmission },
                  tribes: new List<Tribe>() { },
                  traits: new List<Trait>() { Trait.Terrain }
                  )
                .RegisterTerrain(EncounterHelper.EasyRegion.Woodland)
                .RegisterTerrain(EncounterHelper.EasyRegion.Alpine)
                ;
        }
    }
}