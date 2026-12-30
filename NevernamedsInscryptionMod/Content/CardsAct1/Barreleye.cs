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
    static class Barreleye
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Barreleye",
                "Barreleye",
                2,
                1,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "A curious specimen, eyes fully enclosed within its glassy head. Grotesque.",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/barreleye.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/barreleye_emission.png"),
                abilities: new List<Ability>() { SniperLatch.ability },
                tribes: new List<Tribe>() {  }
                );
        }
    }
}