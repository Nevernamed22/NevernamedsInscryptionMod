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
    static class PlagueRat
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("PlagueRat",
                "Plague Rat",
                2,
                3,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "The festering Plague Rat is ridden with fleas...",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/plaguerat.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/plaguerat_emission.png"),
                abilities: new List<Ability>() { FleaRidden.ability },
                tribes: new List<Tribe>() { NevernamedsTribes.Rodent }
                );
        }
    }
}