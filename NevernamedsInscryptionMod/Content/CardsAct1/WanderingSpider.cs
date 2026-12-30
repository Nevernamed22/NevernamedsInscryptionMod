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
    static class WanderingSpider
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed WanderingSpider",
                "Wandering Spider",
                2,
                2,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer },
                CardTemple.Nature,
                description: "A consummate professional in the acquisition of prey.",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("wanderingspider")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("wanderingspider", true)),
                abilities: new List<Ability>() { Summoner.ability },
                tribes: new List<Tribe>() { NevernamedsTribes.Arachnid }
                );
        }
    }
}
