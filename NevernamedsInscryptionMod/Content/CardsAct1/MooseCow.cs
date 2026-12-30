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
    static class MooseCow
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("MooseCow",
                "Moose Cow",
                3,
                5,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, },
                CardTemple.Nature,
                description: "Few could claim a mother as strong as the maternal Moose Cow.",
                bloodCost: 3,
                bonesCost: 0,
                defaultTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/moosecow.png"),
                emissionTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/Cards/moosecow_emission.png"),
                abilities: new List<Ability>() { KinBearer.ability, Ability.StrafePush },
                tribes: new List<Tribe>() { Tribe.Hooved }
                );
        }
    }
}