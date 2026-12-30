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
    static class Huntsman
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed Huntsman",
                "Huntsman",
                2,
                3,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, CardMetaCategory.GBCPack, CardMetaCategory.GBCPlayable },
                CardTemple.Nature,
                description: "The territorial huntsman. Adept at both avoiding danger and defending its home.",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("huntsman")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("huntsman", true)),
                pixelTex : Tools.LoadTex(Plugin.ArachnophobiaPixelPortrait("huntsman")),
                abilities: new List<Ability>() { TuckAndRoll.ability, HomeRun.ability },
                tribes: new List<Tribe>() { NevernamedsTribes.Arachnid },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { },
                defaultEvolutionName: "Huntsmaniac"
                );
        }
    }
}
