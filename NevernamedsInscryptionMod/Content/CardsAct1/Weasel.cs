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
    static class Weasel
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Weasel",
                "Weasel",
                1,
                1,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "The furtive weasel, always the first to slyly slip from a predator's teeth.",
                bloodCost: 0,
                bonesCost: 4,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/weasel.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/weasel_emission.png"),
                abilities: new List<Ability>() { Sneaky.ability },
                tribes: new List<Tribe>() {  }
                );
        }
    }
}