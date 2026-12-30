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
    static class Crayfish
    {
        public static void Init()
        {
            CardSetupUtility.NewCard("Nevernamed CrayfishBi",
                "Crayfish",
                1,
                3,
                new List<CardMetaCategory> { CardMetaCategory.ChoiceNode, CardMetaCategory.TraderOffer, CardMetaCategory.GBCPack, CardMetaCategory.GBCPlayable },
                CardTemple.Nature,
                description: "The unrelenting crayfish. It changes the orientation of it's claws each turn.",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("crayfish")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("crayfish", true)),
                pixelTex: Tools.LoadTex(Plugin.ArachnophobiaPixelPortrait("crayfish")),
                abilities: new List<Ability>() { TransformerCustom.ability, Ability.SplitStrike },
                tribes: new List<Tribe>() { NevernamedsTribes.Crustacean },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { },
                transformerForm: "BeastNevernamed CrayfishDuo"
                );

            CardSetupUtility.NewCard("Nevernamed CrayfishDuo",
                "Crayfish",
                1,
                3,
                new List<CardMetaCategory> { },
                CardTemple.Nature,
                description: "",
                bloodCost: 2,
                bonesCost: 0,
                defaultTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("crayfish")),
                emissionTex: Tools.LoadTex(Plugin.ArachnophobiaPortrait("crayfish", true)),
                pixelTex: Tools.LoadTex(Plugin.ArachnophobiaPixelPortrait("crayfish")),
                abilities: new List<Ability>() { TransformerCustom.ability, Ability.DoubleStrike },
                tribes: new List<Tribe>() { NevernamedsTribes.Crustacean },
                appearanceBehaviour: new List<CardAppearanceBehaviour.Appearance> { },
                transformerForm: "BeastNevernamed CrayfishBi"
                );
        }
    }
}
