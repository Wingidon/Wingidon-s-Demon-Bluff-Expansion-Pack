using Il2Cpp;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using MelonLoader;
using System;
using static MelonLoader.MelonLaunchOptions;
using static MelonLoader.Modules.MelonModule;

namespace WingidonExpansionPack;

[RegisterTypeInIl2Cpp]
public class w_Exorcist : Role
{
    Character myTarget;
    public override ActedInfo GetInfo(Character charRef)
    {
        if ((!myTarget) || myTarget == null) return new ActedInfo("I have no target");
        wx_SavedScripts sharedScripts = new();
        int dist = sharedScripts.GetDistanceBetweenCharacters(charRef, myTarget);
        ActedInfo info = ConjureInfo(charRef, dist);
        return info;
    }
    public override ActedInfo GetBluffInfo(Character charRef)
    {
        wx_SavedScripts sharedScripts = new();
        Il2CppSystem.Collections.Generic.List<Character> possibleTargets = new();
        foreach (Character character in Gameplay.CurrentCharacters) possibleTargets.Add(character);
        possibleTargets.Remove(charRef);

        if (possibleTargets.Count == 0) return ConjureInfo(charRef, 0);

        Character chosenTarget = possibleTargets[UnityEngine.Random.RandomRangeInt(0, possibleTargets.Count)];
        int chosenDist = sharedScripts.GetDistanceBetweenCharacters(charRef, chosenTarget);
        return ConjureInfo(charRef, chosenDist);
    }
    private ActedInfo ConjureInfo(Character charRef, int distance)
    {
        Il2CppSystem.Collections.Generic.List<Character> selection = new();
        if (distance == 0)
        {
            selection.Add(charRef);
            return new ActedInfo("I have repented for my sins", selection);
        }

        selection = Characters.Instance.GetCharactersAtRange(distance, charRef);
        string cardPlural = "cards";
        if (distance == 1) cardPlural = "card";
        string info = $"I exorcised a character {distance} {cardPlural} away";
        return new ActedInfo(info, selection);
    }
    public override string Description
    {
        get
        {
            return "Makes Evil repent";
        }
    }
    public override void Act(ETriggerPhase trigger, Character charRef)
    {
        if (trigger == ETriggerPhase.Init)
        {
            // new wx_SavedScripts().DebugMessage($"Initialised {charRef.dataRef.characterName} at #{charRef.id}");
        }
        if (trigger == ETriggerPhase.AfterRoundStart)
        {
            if (charRef.statuses.Contains(ECharacterStatus.BrokenAbility)) return;
            charRef.statuses.AddStatus(ECharacterStatus.BrokenAbility, charRef);
            wx_SavedScripts sharedScripts = new();
            sharedScripts.DebugMessage($"Exorcist at #{charRef.id} acting.");
            Il2CppSystem.Collections.Generic.List<Character> evilCharacters = Characters.Instance.FilterRealAlignmentCharacters(Gameplay.CurrentCharacters, EAlignment.Evil);
            if (evilCharacters.Count == 0)
            {
                sharedScripts.DebugMessage("Why are there no Evil characters? What the hell?");
                return;
            }
            if (evilCharacters.Count == 1)
            {
                sharedScripts.DebugMessage("There is only 1 Evil character, exorcising here could be a problem, becoming Pariah instead");
                CharacterData pariahData = sharedScripts.GetUnderlingDatas(charRef)[1];
                Gameplay.Instance.AddScriptCharacterIfAble(ECharacterType.Outcast, pariahData);
                Il2CppSystem.Collections.Generic.List<ECharacterStatus> myStatuses = new();
                if (charRef.statuses.statuses.Count != 0) foreach (ECharacterStatus status in charRef.statuses.statuses) myStatuses.Add(status);
                EAlignment myAlignment = charRef.alignment;
                charRef.Init(pariahData);
                if (myStatuses.Count != 0) foreach (ECharacterStatus status in myStatuses) charRef.statuses.AddStatus(status, charRef);
                if (myAlignment != charRef.alignment) charRef.ChangeAlignment(myAlignment);
                return;
            }
            myTarget = evilCharacters[UnityEngine.Random.RandomRangeInt(0, evilCharacters.Count)];
            myTarget.ChangeAlignment(EAlignment.Good);
            myTarget.statuses.AddStatus(CustomStatuses.w_exorcised, charRef);
        }
        if (trigger == ETriggerPhase.Day)
        {
            OnActed(ETriggerPhase.Day, charRef, GetInfo(charRef));
        }
    }
    public override void BluffAct(ETriggerPhase trigger, Character charRef)
    {
        if (trigger == ETriggerPhase.Day)
        {
            OnActed(ETriggerPhase.Day, charRef, GetBluffInfo(charRef));
        }
    }
    public w_Exorcist() : base(ClassInjector.DerivedConstructorPointer<w_Exorcist>())
    {
        ClassInjector.DerivedConstructorBody((Il2CppObjectBase)this);
    }
    public w_Exorcist(IntPtr ptr) : base(ptr)
    {
    }
}


