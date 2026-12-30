using DiskCardGame;
using HarmonyLib;
using NevernamedsSigils;
using System;
using System.Collections.Generic;
using System.Text;

namespace NevernamedsInscryptionMod
{
    [HarmonyPatch(typeof(DefaultDeathCards), nameof(DefaultDeathCards.CreateAscensionCardMods))]
    public class DefaultDeathcardsPatch
    {
        [HarmonyPostfix]
        public static void DefaultDeathcards(ref List<CardModificationInfo> __result)
        {
            __result.Add(new CardModificationInfo(1, 3)
            {
                nameReplacement = "Travis",
                abilities =
                {
                    Infuriating.ability
                },
                bloodCostAdjustment = 2,
                deathCardInfo = new DeathCardInfo(CompositeFigurine.FigurineType.SettlerWoman, 5, 3)
            });
        }
    }
}
