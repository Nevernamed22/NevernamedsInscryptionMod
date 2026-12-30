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
    static class BrownRecluse
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed BrownRecluse",
                "Brown Recluse",
                2,
                2,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "The unassuming Brown Recluse. It attacks when threatened.",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("brownrecluse")),
                abilities: new List<Ability>() { ReturnStrike.ability },
                tribes: new List<Tribe>() { NevernamedsTribes.Arachnid },

                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("brownrecluse", true)),
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { },
                defaultEvolutionName: "Rancorous Recluse"
                );
        }
    }
}
