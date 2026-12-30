using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using Il2CppRewired.Glyphs;
using Il2CppSystem.Collections.Generic;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using UnityEngine;
using WingidonExpansionPack;
using static MelonLoader.MelonLaunchOptions;
using static WingidonExpansionPack.w_Mezepheles;

namespace WingidonExpansionPack
{
    // Token: 0x02000007 RID: 7
    [RegisterTypeInIl2Cpp]
    public class wx_StatusHandler : Role
    {
        // Token: 0x06000019 RID: 25 RVA: 0x0000359C File Offset: 0x0000179C
        public wx_StatusHandler() : base(ClassInjector.DerivedConstructorPointer<wx_StatusHandler>())
        {
            ClassInjector.DerivedConstructorBody(this);
        }

        // Token: 0x0600001A RID: 26 RVA: 0x000035B2 File Offset: 0x000017B2
        public wx_StatusHandler(IntPtr ptr) : base(ptr)
        {
        }

        public string GetKillText(string killer)
        {
            Il2CppSystem.Collections.Generic.List<string> returnList = new();

            if (killer == "Masquerade")
            {
                returnList.Add("killed by the <color=#B656DD>Masquerade</color>!");
                returnList.Add("duped by the <color=#B656DD>Masquerade</color>!");
                returnList.Add("struck down by the <color=#B656DD>Masquerade</color>!");
                returnList.Add("countered by the <color=#B656DD>Masquerade</color>!");
                returnList.Add("executed by the <color=#B656DD>Masquerade</color>!");
            }
            if (killer == "Switchblade")
            {
                returnList.Add("killed by the <color=#99FF99>Switch</color><color=#FF9999>blade</color>!");
                returnList.Add("stabbed by the <color=#99FF99>Switch</color><color=#FF9999>blade</color>!");
                returnList.Add("backstabbed by the <color=#99FF99>Switch</color><color=#FF9999>blade</color>!");
                returnList.Add("assassinated by the <color=#99FF99>Switch</color><color=#FF9999>blade</color>!");
                returnList.Add("silenced by the <color=#99FF99>Switch</color><color=#FF9999>blade</color>!");
            }
            if (killer == "Beast")
            {
                returnList.Add("killed by the <color=#D97400>Beast</color>!");
                returnList.Add("mauled by the <color=#D97400>Beast</color>!");
                returnList.Add("destroyed by the <color=#D97400>Beast</color>!");
                returnList.Add("eaten by the <color=#D97400>Beast</color>!");
                returnList.Add("slain by the <color=#D97400>Beast</color>!");
            }
            if (killer ==  "Snake Charmer")
            {
                returnList.Add("killed by the <color=#D97400>Snake Charmer</color>'s <color=#3F8538>Poison</color>!");
                returnList.Add("whittled down by the <color=#D97400>Snake Charmer</color>'s <color=#3F8538>Poison</color>!");
                returnList.Add("incapacitated by the <color=#D97400>Snake Charmer</color>'s <color=#3F8538>Poison</color>!");
                returnList.Add("assassinated by the <color=#D97400>Snake Charmer</color>'s <color=#3F8538>Poison</color>!");
                returnList.Add("bitten and killed by the <color=#D97400>Snake Charmer</color>'s <color=#3F8538>Poison</color>!");
            }
            if (killer == "Caedoccidere")
            {
                returnList.Add("killed by <color=#FF6161>Caedoccidere</color>!");
                returnList.Add("struck down by <color=#FF6161>Caedoccidere</color>!");
                returnList.Add("cut up by <color=#FF6161>Caedoccidere</color>!");
                returnList.Add("torn apart by <color=#FF6161>Caedoccidere</color>!");
                returnList.Add("attacked by <color=#FF6161>Caedoccidere</color>!");
            }
            if (killer == "Carnicarius")
            {
                returnList.Add("killed by <color=#FF6161>Carnicarius</color>!");
                returnList.Add("assassinated by <color=#FF6161>Carnicarius</color>!");
                returnList.Add("targeted by <color=#FF6161>Carnicarius</color>!");
                returnList.Add("shot down by <color=#FF6161>Carnicarius</color>!");
                returnList.Add("sniped by <color=#FF6161>Carnicarius</color>!");
            }
            if (killer == "Sanguitaurus")
            {
                returnList.Add("killed by <color=#FF6161>Sanguitaurus</color>!");
                returnList.Add("mauled by <color=#FF6161>Sanguitaurus</color>!");
                returnList.Add("flayed by <color=#FF6161>Sanguitaurus</color>!");
                returnList.Add("eviscerated by <color=#FF6161>Sanguitaurus</color>!");
                returnList.Add("gored by <color=#FF6161>Sanguitaurus</color>!");
            }
            if (returnList.Count != 0) return returnList[UnityEngine.Random.RandomRangeInt(0, returnList.Count)];

            returnList.Add("killed by the {killer}");
            return returnList[0];
        }
    }
}



public static class CustomStatuses
{
    // Kill Sources
    public static ECharacterStatus beastKill = (ECharacterStatus)251192011; // Beast.
    public static ECharacterStatus caedoccidereKill = (ECharacterStatus)132; // Caedoccidere
    public static ECharacterStatus carniKill = (ECharacterStatus)311814931; // Carnicarius
    public static ECharacterStatus masqueradeKill = (ECharacterStatus)1916514202; // Masquerade
    public static ECharacterStatus minosKill = (ECharacterStatus)133; // Sanguitaurus
    public static ECharacterStatus w_poisonDeath = (ECharacterStatus)1615919152; // Poison
    public static ECharacterStatus switchbladeKill = (ECharacterStatus)1923920382; // Switchblade

    // Actual Statuses
    public static ECharacterStatus w_fiDragonflyTricked = (ECharacterStatus)2018931154; // Tricked (by the Faerie)
    public static ECharacterStatus w_evilOutcast = (ECharacterStatus)1521203119; // Evil Outcast
    public static ECharacterStatus w_exorcised = (ECharacterStatus)524151839; // Repented due to the Exorcist.
    public static ECharacterStatus w_hypnotised = (ECharacterStatus)918919; // Hypnotised
    public static ECharacterStatus w_misled = (ECharacterStatus)968; // Misled
    public static ECharacterStatus w_poisoned = (ECharacterStatus)1615919151; // Poisoned

    // Trackers
    public static ECharacterStatus spentMasquerade = (ECharacterStatus)1916514201; // Spent Masquerade
    public static ECharacterStatus undyingFail = (ECharacterStatus)2114495619; // Taunt, Failed Execution (Undying)
    public static ECharacterStatus undyingDie = (ECharacterStatus)2114495161; // Taunt, On Death (Undying)
    public static ECharacterStatus undyingWin = (ECharacterStatus)2114495239; // Taunt, On Loss (Undying)

    // Names & Alignments
    public static ECharacterStatus w_cryptidName = (ECharacterStatus)318251620; // This character is the Cryptid. Their name shows as 'Cryptid'.
    public static ECharacterStatus mutantGood = (ECharacterStatus)82113114; // Good (Mutant)
    public static ECharacterStatus mutantEvil = (ECharacterStatus)16118119; // Evil (Mutant)
    public static ECharacterStatus w_tergiGood = (ECharacterStatus)2051879715; // Good (Tergiversator/Switchblade)
    public static ECharacterStatus w_tergiEvil = (ECharacterStatus)2051879522; // Evil (Tergiversator/Switchblade)

    // Misc
    public static ECharacterStatus emenveraxIllusion = (ECharacterStatus)542; // Targeted by Emenverax. Currently broken.
    public static ECharacterStatus hiddenRole = (ECharacterStatus)999; // This character is dead and their alignment is hidden. The Evils Killed counter reflects this.
    public static ECharacterStatus leviathanExecTarg = (ECharacterStatus)1252291208; // Used to tell Leviathan who to execute.
    public static ECharacterStatus pilgrimConvert = (ECharacterStatus)543; // Targeted by the Pilgrim. Currently broken.
    public static ECharacterStatus showClaim = (ECharacterStatus)1981523312;
}
public static class KillText
{
    [HarmonyPatch(typeof(Character), nameof(Character.ShowDescription))]
    public static class ChangeKillByDemonText
    {
        public static void Postfix(Character __instance)
        {
            HintInfo info = new HintInfo();
            if (__instance.killedByDemon)
            {
                if (__instance.statuses.Contains(CustomStatuses.beastKill) ||
                __instance.statuses.Contains(CustomStatuses.caedoccidereKill) ||
                __instance.statuses.Contains(CustomStatuses.carniKill) ||
                __instance.statuses.Contains(CustomStatuses.masqueradeKill) ||
                __instance.statuses.Contains(CustomStatuses.minosKill) ||
                __instance.statuses.Contains(CustomStatuses.w_poisonDeath) ||
                __instance.statuses.Contains(CustomStatuses.switchbladeKill))
                {
                    wx_SavedScripts sharedScripts = new();
                    bool also = false;
                    info.text = $"This character is dead & cannot use abilities.\n";
                    if (__instance.statuses.Contains(CustomStatuses.showClaim))
                    {
                        CharacterData targetClaim = __instance.GetCharacterBluffIfAble();
                        string claimColour = "#FFFFFF";
                        if (targetClaim.type == ECharacterType.Villager && targetClaim.startingAlignment == EAlignment.Good) claimColour = "#B656DD";
                        if (targetClaim.type == ECharacterType.Villager && targetClaim.startingAlignment == EAlignment.Evil) claimColour = "#9B2FAE";
                        if (targetClaim.type == ECharacterType.Outcast && targetClaim.startingAlignment == EAlignment.Good) claimColour = "#F6FF72";
                        if (targetClaim.type == ECharacterType.Outcast && targetClaim.startingAlignment == EAlignment.Evil) claimColour = "#FF00DD";
                        if (targetClaim.type == ECharacterType.Minion && targetClaim.startingAlignment == EAlignment.Good) claimColour = "#33D1C6";
                        if (targetClaim.type == ECharacterType.Minion && targetClaim.startingAlignment == EAlignment.Evil) claimColour = "#D97400";
                        if (targetClaim.type == ECharacterType.Demon && targetClaim.startingAlignment == EAlignment.Good) claimColour = "#7A5CFF";
                        if (targetClaim.type == ECharacterType.Demon && targetClaim.startingAlignment == EAlignment.Evil) claimColour = "#FF6161";
                        info.text += $"\nThey claimed that they were the <color={claimColour}>{targetClaim.characterName}</color>.\n";
                    }
                    wx_StatusHandler killText = new();
                    if (__instance.statuses.Contains(CustomStatuses.masqueradeKill))
                    {
                        // info.text += $"\nThey were killed by the <color=#B656DD>Masquerade</color>!";
                        info.text += $"\nThey were {killText.GetKillText("Masquerade")}";
                        also = true;
                    }
                    if (__instance.statuses.Contains(CustomStatuses.switchbladeKill))
                    {
                        info.text += "\nThey were ";
                        if (also) info.text += "also ";
                        //info.text += "killed by the <color=#99FF99>Switch</color><color=#FF9999>blade</color>!";
                        info.text += killText.GetKillText("Switchblade");
                        also = true;
                    }
                    if (__instance.statuses.Contains(CustomStatuses.beastKill))
                    {
                        info.text += "\nThey were ";
                        if (also) info.text += "also ";
                        // info.text += "killed by the <color=#D97400>Beast</color>!";
                        info.text += killText.GetKillText("Beast");
                        also = true;
                    }
                    if (__instance.statuses.Contains(CustomStatuses.w_poisonDeath))
                    {
                        info.text += "\nThey were ";
                        if (also) info.text += "also ";
                        //info.text += "killed by the <color=#D97400>Snake Charmer</color>'s <color=#3F8538>Poison</color>!";
                        info.text += killText.GetKillText("Snake Charmer");
                        also = true;
                    }
                    if (__instance.statuses.Contains(CustomStatuses.caedoccidereKill))
                    {
                        info.text += "\nThey were ";
                        if (also) info.text += "also ";
                        //info.text += "killed by <color=#FF6161>Caedoccidere</color>!";
                        info.text += killText.GetKillText("Caedoccidere");
                        also = true;
                    }
                    if (__instance.statuses.Contains(CustomStatuses.carniKill))
                    {
                        info.text += "\nThey were ";
                        if (also) info.text += "also ";
                        //info.text += "killed by <color=#FF6161>Carnicarius</color>!";
                        info.text += killText.GetKillText("Carnicarius");
                        also = true;
                    }
                    if (__instance.statuses.Contains(CustomStatuses.minosKill))
                    {
                        info.text += "\nThey were ";
                        if (also) info.text += "also ";
                        //info.text += "killed by <color=#FF6161>Sanguitaurus</color>!";
                        info.text += killText.GetKillText("Sanguitaurus");
                        also = true;
                    }
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);

                }

            }
        }
    }
}
public static class ShowStatuses
{

    [HarmonyPatch(typeof(Character), nameof(Character.RevealStatusesIfAble))]
    public static class pvt
    {
        public static void Postfix(Character __instance)
        {
            string name = __instance.chName.text;
            bool maybeHiddenCorruption = false;
            if (__instance.statuses.Contains(CustomStatuses.w_cryptidName) ||
                __instance.statuses.Contains(CustomStatuses.mutantGood) ||
                __instance.statuses.Contains(CustomStatuses.mutantEvil) ||
                __instance.statuses.Contains(CustomStatuses.w_tergiGood) ||
                __instance.statuses.Contains(CustomStatuses.w_tergiEvil) ||
                __instance.statuses.Contains(CustomStatuses.w_fiDragonflyTricked) ||
                __instance.statuses.Contains(CustomStatuses.w_hypnotised) ||
                __instance.statuses.Contains(CustomStatuses.w_misled) ||
                __instance.statuses.Contains(CustomStatuses.w_poisoned) ||
                __instance.statuses.Contains(CustomStatuses.w_exorcised))
            {
                name = __instance.dataRef.characterName.ToUpper();
                maybeHiddenCorruption = true;
            }
            if (__instance.statuses.Contains(CustomStatuses.w_cryptidName) && __instance.dataRef.type == ECharacterType.Minion)
            {
                name = "CRYPTID";
            }

            if (__instance.statuses.Contains(CustomStatuses.mutantGood))
            {
                name = "HUMAN";
            }
            if (__instance.statuses.Contains(CustomStatuses.mutantEvil))
            {
                name = "PARASITE";
            }
            if ((__instance.statuses.Contains(CustomStatuses.mutantEvil) && __instance.alignment == EAlignment.Good) || (__instance.statuses.Contains(CustomStatuses.mutantGood) && __instance.alignment == EAlignment.Evil))
            {
                name = "SYMBIOTE";
            }

            if (__instance.statuses.Contains(CustomStatuses.w_tergiGood))
            {
                name += "<color=#00FF00><size=18>\n<Good></color></size>";
            }
            if (__instance.statuses.Contains(CustomStatuses.w_tergiEvil))
            {
                name += "<color=#FF0000><size=18>\n<Evil></color></size>";
            }

            if (__instance.statuses.Contains(ECharacterStatus.Corrupted))
                if (!__instance.statuses.Contains(CustomStatuses.w_misled))
                    if (!__instance.statuses.Contains(CustomStatuses.w_poisoned))
                        if (maybeHiddenCorruption) name += "<size=18>\n<color=#8043A3><Corrupted></color></size>";

            if (__instance.statuses.Contains(CustomStatuses.w_fiDragonflyTricked))
            {
                if (__instance.statuses.Contains(ECharacterStatus.Corrupted))
                {
                    /*
                    if (__instance.statuses.Contains(w_Mezepheles.w_MezephelesMadness.w_mezephelesMadness))
                    {
                        name += "<size=18>\n<color=#FF0000>Con></color><color=#70E8FF><foun</color><color=#FF00DD>ded></color></size>";
                    }
                    else
                    {
                    */
                        name += "<size=18>\n<color=#70E8FF><Bewil</color><color=#FF00DD>dered></color></size>";
                    //}
                }
                else
                {
                    name += "<size=18>\n<color=#70E8FF><Tricked></color></size>";
                }
            }
            if (__instance.statuses.Contains(CustomStatuses.w_hypnotised))
            {
                name += "<color=#FF00AE><size=18>\n<Hypnotised></color></size>";
            }
            if (__instance.statuses.Contains(CustomStatuses.w_misled))
            {
                name += "<color=#FF00AE><size=18>\n<Misled></color></size>";
            }
            if (__instance.statuses.Contains(CustomStatuses.w_poisoned))
            {
                name += "<color=#3F8538><size=18>\n<Poisoned></color></size>";
            }
            if (__instance.statuses.Contains(CustomStatuses.w_exorcised))
            {
                name += "<color=#FFF596><size=18>\n<Exorcised></color></size>";
            }

            __instance.chName.text = name;
        }
    }
}