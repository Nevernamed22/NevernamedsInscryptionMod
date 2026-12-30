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
    static class Paua
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed Paua",
                "Paua",
                1,
                4,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "A sturdy specimen. Its shell is as strong as it is iridescent.",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/paua.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/paua_emission.png"),
                abilities: new List<Ability>() { Bastion.ability },
                tribes: new List<Tribe>() { }
                );
        }
    }
}