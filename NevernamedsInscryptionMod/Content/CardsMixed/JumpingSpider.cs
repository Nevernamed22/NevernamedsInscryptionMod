using APIPlugin;
using DiskCardGame;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using NevernamedsSigils;
using InscryptionAPI.Guid;

namespace NevernamedsInscryptionMod
{
    static class JumpingSpider
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed JumpingSpider",
                "Jumping Spider",
                1,
                1,
                new List<CardMetaCategory>() { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer },
                CardTemple.Nature,
                description: "The nimble jumping spider, smallest of its clan. Its profound leap can snatch prey from the air.",
                bloodCost: 0,
                bonesCost: 3,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("jumpingspider")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("jumpingspider", true)),
                pixelTex: null,
                abilities: new List<Ability>() { Ability.Reach, },
                tribes: new List<Tribe>() { NevernamedsTribes.Arachnid },
                defaultEvolutionName: "High-jumping Spider"
                );
        }
    }
}

