using Il2Cpp;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using MelonLoader;
using System;
using System.ComponentModel.Design;
using UnityEngine;

namespace WingidonExpansionPack;

[RegisterTypeInIl2Cpp]
public class w_Shapeshifter : Role
// Idea by Sarkasmo (https://discord.com/channels/1148903384968089640/1556213074485186580/1556213074485186580)
// Lies and Disguises as an Outcast.
{
    public w_Shapeshifter() : base(ClassInjector.DerivedConstructorPointer<w_Shapeshifter>())
    {
        ClassInjector.DerivedConstructorBody((Il2CppObjectBase)this);
    }
    public w_Shapeshifter(System.IntPtr ptr) : base(ptr)
    {

    }
    public override void Act(ETriggerPhase trigger, Character charRef)
    {
        if (trigger == ETriggerPhase.Init)
        {
            // new wx_SavedScripts().DebugMessage($"Initialised {charRef.dataRef.characterName} at #{charRef.id}");
        }
        if (trigger == ETriggerPhase.Start)
        {
        }
    }
    public override ActedInfo GetInfo(Character charRef)
    {
        return new ActedInfo("");
    }
    public override ActedInfo GetBluffInfo(Character charRef)
    {
        return new ActedInfo("");
    }
    public string ConjourInfo()
    {
        return "";
    }

    public override CharacterData GetBluffIfAble(Character charRef)
    {
        Il2CppSystem.Collections.Generic.List<CharacterData> bluffableOutcasts = new();
        foreach (CharacterData character in Gameplay.Instance.GetAllAscensionCharacters())
        {
            if (character.type == ECharacterType.Outcast && character.bluffable) bluffableOutcasts.Add(character);
        }
        CharacterData bluff = bluffableOutcasts[UnityEngine.Random.RandomRangeInt(0, bluffableOutcasts.Count)];
        Gameplay.Instance.AddScriptCharacterIfAble(bluff.type, bluff);
        return bluff;
    }
}


