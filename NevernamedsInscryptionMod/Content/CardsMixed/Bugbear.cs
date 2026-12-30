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
    static class Bugbear
    {
        public static void Init()
        {
            // metaCategories determine the card pools
            List<CardMetaCategory> metaCategories = new List<CardMetaCategory>
            {
                CardMetaCategory.Rare, CardMetaCategory.GBCPack, CardMetaCategory.GBCPlayable
            };
            List<CardAppearanceBehaviour.Appearance> appearanceBehaviour = new List<CardAppearanceBehaviour.Appearance>
            {
                CardAppearanceBehaviour.Appearance.RareCardBackground,
            };


            // Add the card
            CardSetupUtility.NewCard("Nevernamed Bugbear",
                "Bugbear",
                5,
                4,
                metaCategories,
                CardTemple.Nature,
                description: "The horrifying Bugbear. No creatures wish to remain in its presence.",
                bloodCost: 3,
                bonesCost: 0,
                appearanceBehaviour: appearanceBehaviour,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("bugbear")),
                abilities: new List<Ability>() { Fearsome.ability },
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("bugbear", true)),
                pixelTex: Tools.LoadTex(Plugin.ArachnophobiaPixelPortrait("bugbear")),
                decals: new List<Texture>() { Plugin.raresignaturetex },
                tribes : new List<Tribe>() { Tribe.Insect },
                defaultEvolutionName: "Bigbugbear"
                );
        }
    }
}