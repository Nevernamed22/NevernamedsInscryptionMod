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
    static class OrbWeaver
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed OrbWeaver",
                "Orb Weaver",
                1,
                2,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "The dedicated Orb Weaver. It spins defensive webs as it moves across the board.",
                bloodCost: 0,
                bonesCost: 4,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("orbweaver")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("orbweaver", true)),
                abilities: new List<Ability>() { Weaver.ability },
                tribes: new List<Tribe>() { NevernamedsTribes.Arachnid },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { },
                defaultEvolutionName: "Great Weaver"
                );
        }
    }
}
