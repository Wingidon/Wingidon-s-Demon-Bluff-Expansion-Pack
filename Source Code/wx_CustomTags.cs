using HarmonyLib;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using Il2CppRewired.Glyphs;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using UnityEngine;
using static MelonLoader.MelonLaunchOptions;

namespace WingidonExpansionPack
{
    // Token: 0x02000007 RID: 7
    [RegisterTypeInIl2Cpp]
    public class wx_CustomTags : Role // Code by LRZH
    {
        public static void InsertStatusHints()
        {
            GameObject corruptionHint = GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint/View (2)");
            // Update the Corruption text to be correct before inserting statuses, until this is *properly* implemented
            corruptionHint.transform.FindChild("View/Text").gameObject.GetComponent<TextMeshProUGUI>().text = "<color=orange>CORRUPTED:</color> Corrupted characters will Lie and their ability will not work.";

            /*
            // Create Haunted Hint
            GameObject hauntedView = GameObject.Instantiate(corruptionHint);
            hauntedView.transform.parent = GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint").gameObject.transform;
            hauntedView.transform.position = corruptionHint.transform.position;
            hauntedView.transform.localScale = new Vector3(1, 1, 1);
            hauntedView.name = "View (Haunted)";
            hauntedView.SetActive(true);
            GameObject hauntedChild = hauntedView.transform.FindChild("View/Text").gameObject;
            TextMeshProUGUI hauntedText = hauntedChild.GetComponent<TextMeshProUGUI>();
            hauntedText.text = "<color=#777777>HAUNTED:</color> Haunted characters Silence the information of any characters picking them.";
            */

            // Create Misled Hint
            GameObject misledView = GameObject.Instantiate(corruptionHint);
            misledView.transform.parent = GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint").gameObject.transform;
            misledView.transform.position = corruptionHint.transform.position;
            misledView.transform.localScale = new Vector3(1, 1, 1);
            misledView.name = "View (Misled)";
            misledView.SetActive(true);
            GameObject misledChild = misledView.transform.FindChild("View/Text").gameObject;
            TextMeshProUGUI misledText = misledChild.GetComponent<TextMeshProUGUI>();
            misledText.text = "<color=#FF00AE>MISLED:</color> Misled characters are characters who have been Corrupted and turned Evil.";

            // Create Hypnotised Hint
            GameObject hypnotisedView = GameObject.Instantiate(corruptionHint);
            hypnotisedView.transform.parent = GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint").gameObject.transform;
            hypnotisedView.transform.position = corruptionHint.transform.position;
            hypnotisedView.transform.localScale = new Vector3(1, 1, 1);
            hypnotisedView.name = "View (Hypnotised)";
            hypnotisedView.SetActive(true);
            GameObject hypnotisedChild = hypnotisedView.transform.FindChild("View/Text").gameObject;
            TextMeshProUGUI hypnotisedText = hypnotisedChild.GetComponent<TextMeshProUGUI>();
            hypnotisedText.text = "<color=#FF00AE>HYPNOTISED:</color> Hypnotised characters are characters who have been turned Evil, but are still Truthful & Pure.";

            // Create Snake Charmer Poisoned Hint
            GameObject poisonView = GameObject.Instantiate(corruptionHint);
            poisonView.transform.parent = GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint").gameObject.transform;
            poisonView.transform.position = corruptionHint.transform.position;
            poisonView.transform.localScale = new Vector3(1, 1, 1);
            poisonView.name = "View (Poisoned)";
            poisonView.SetActive(true);
            GameObject poisonChild = poisonView.transform.FindChild("View/Text").gameObject;
            TextMeshProUGUI poisonText = poisonChild.GetComponent<TextMeshProUGUI>();
            poisonText.text = "<color=#3F8538>POISONED:</color> Poisoned characters are Corrupted and act as such. After a certain number of Reveals, they die.";

            // Set Tags (Character Type and Alignment) to be the last sibling
            GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint/Tags").transform.SetAsLastSibling();
        }
        // Token: 0x06000019 RID: 25 RVA: 0x0000359C File Offset: 0x0000179C
        public wx_CustomTags() : base(ClassInjector.DerivedConstructorPointer<wx_CustomTags>())
        {
            ClassInjector.DerivedConstructorBody(this);
        }

        // Token: 0x0600001A RID: 26 RVA: 0x000035B2 File Offset: 0x000017B2
        public wx_CustomTags(IntPtr ptr) : base(ptr)
        {
        }
    }
    
    
    // Code by LRZH
    // This is such a jank way of doing this but until I find out how the real game does this it'll have to do.
    // Is occasionally causing a NullReferenceException. Woe is me.
    [HarmonyPatch(typeof(Character), nameof(Character.OnHover))]
    public static class StatusHoverUpdate
    {
        public static void Postfix(Character __instance)
        {
            // Corruption Patcher
            if ((__instance.bluff == null && __instance.dataRef.tags.Contains(ECharacterTag.Corrupt))
                ||
                (__instance.bluff && __instance.bluff.tags.Contains(ECharacterTag.Corrupt))
                ||
                (__instance.revealed && __instance.dataRef.tags.Contains(ECharacterTag.Corrupt)))
            {
                GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint/View (2)").SetActive(true);
            }
            else
            {
                GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint/View (2)").SetActive(false);
            }

            // Misled
            if (__instance.revealed && __instance.statuses.Contains(CustomStatuses.w_misled))
            {
                GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint/View (Misled)").SetActive(true);
            }
            else
            {
                GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint/View (Misled)").SetActive(false);
            }

            // Hypnotised
            if (__instance.revealed && __instance.statuses.Contains((ECharacterStatus)918919))
            {
                GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint/View (Hypnotised)").SetActive(true);
            }
            else
            {
                GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint/View (Hypnotised)").SetActive(false);
            }

            // Poisoned
            if (__instance.revealed && __instance.statuses.Contains((ECharacterStatus)1615919152))
            {
                GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint/View (Poisoned)").SetActive(true);
            }
            else
            {
                GameObject.Find("Game/MoreInfo/InfoPanels/CharacterHint/View (Poisoned)").SetActive(false);
            }
        }
    }
}
