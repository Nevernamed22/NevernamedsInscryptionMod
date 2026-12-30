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
    static class StumpDen
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed StumpDen",
                "Stump Den",
                0,
                5,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "All manner of creatures find their home within...",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/stumpden.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/stumpden_emission.png"),
                abilities: new List<Ability>() { Foxhole.ability, GiftBearerCustom.ability },
                tribes: new List<Tribe>() { Tribe.Canine }
                );
        }
    }
}