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
    static class Liana
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed Liana",
                  "Liana",
                  0,
                  4,
                  new List<CardMetaCategory> { },
                  CardTemple.Nature,
                  description: "",
                  bloodCost: 0,
                  bonesCost: 0,
                  abilities: new List<Ability>() { Ability.Reach, Entangle.ability },
                  defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/Terrain/liana.png"),
                  appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { CardAppearanceBehaviour.Appearance.TerrainBackground, CardAppearanceBehaviour.Appearance.TerrainLayout },
                  tribes: new List<Tribe>() { },
                  traits: new List<Trait>() { Trait.Terrain }
                  ).RegisterTerrain(EncounterHelper.EasyRegion.Woodland);
        }
    }
}