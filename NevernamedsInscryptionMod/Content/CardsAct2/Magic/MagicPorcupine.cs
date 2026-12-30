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
    static class MagicPorcupine
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed MagicPorcupine",
                "Magic Hedgehog",
               0,
               2,
                new List<CardMetaCategory> { CardMetaCategory.GBCPack, CardMetaCategory.GBCPlayable },
                CardTemple.Wizard,
                description: "",
                gemsCost: new List<GemType>() { GemType.Green },
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { Ability.Evolve },
                pixelTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/PixelCards/magichedgehog_pixel.png"),
                defaultEvolutionCard: "WizardNevernamed MagicPorcupine2"
                );

            CardSetupUtility.NewCard("Nevernamed MagicPorcupine2",
                "Magic Hedgehog",
               0,
               2,
                new List<CardMetaCategory> {  },
                CardTemple.Wizard,
                description: "",
                gemsCost: new List<GemType>() { GemType.Green },
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { Ability.Evolve, Ability.Sharp },
                pixelTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/PixelCards/magichedgehog_pixel.png"),
                defaultEvolutionCard: "WizardNevernamed MagicPorcupine3"
                );

            CardSetupUtility.NewCard("Nevernamed MagicPorcupine3",
                "Magic Hedgehog",
               0,
               3,
                new List<CardMetaCategory> { },
                CardTemple.Wizard,
                description: "",
                gemsCost: new List<GemType>() { GemType.Green },
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { Ability.Evolve, SharperQuills.ability },
                pixelTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/PixelCards/magichedgehog_pixel.png"),
                defaultEvolutionCard: "WizardNevernamed MagicPorcupine4"
                );

            CardSetupUtility.NewCard("Nevernamed MagicPorcupine4",
                "Magic Hedgehog",
               0,
               4,
                new List<CardMetaCategory> { },
                CardTemple.Wizard,
                description: "",
                gemsCost: new List<GemType>() { GemType.Green },
                tribes: new List<Tribe>() { },
                abilities: new List<Ability>() { SharpestQuills.ability },
                pixelTex: Tools.LoadTex("NevernamedsInscryptionMod/Resources/PixelCards/magichedgehog_pixel.png")
                );
        }
    }
}