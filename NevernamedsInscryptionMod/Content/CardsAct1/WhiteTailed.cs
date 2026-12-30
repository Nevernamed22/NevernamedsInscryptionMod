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
    static class WhiteTailed
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed WhiteTailed",
                "White-Tailed",
                1,
                3,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "The white-tailed spider. Its bite corrodes its victim's flesh.",
                bloodCost: 0,
                bonesCost: 5,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("whitetailed")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("whitetailed", true)),
                abilities: new List<Ability>() { Ability.WhackAMole, Caustic.ability },
                tribes: new List<Tribe>() { NevernamedsTribes.Arachnid },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { }
                );
        }
    }
}
