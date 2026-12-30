using Il2Cpp;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using MelonLoader;
using MelonLoader.Utils;
using System;
using System.ComponentModel.Design;
using UnityEngine;

namespace WingidonExpansionPack;

[RegisterTypeInIl2Cpp]
public class w_Echo : Role
{
    public w_Echo() : base(ClassInjector.DerivedConstructorPointer<w_Echo>())
    {
        ClassInjector.DerivedConstructorBody((Il2CppObjectBase)this);
    }
    public w_Echo(System.IntPtr ptr) : base(ptr)
    {

    }
    public override void Act(ETriggerPhase trigger, Character charRef)
    {
        if (trigger == ETriggerPhase.Init)
        {
            /*
            wx_SavedScripts sharedScripts = new wx_SavedScripts();
            int trues = 0;
            int falses = 0;
            for (int i = 0; i < 100; i++)
            {
                if (sharedScripts.PercentChance(33)) trues++;
                else falses++;
            }
            sharedScripts.DebugMessage($"33% chance resulted in {trues} trues and {falses} falses.");
            */
            // new wx_SavedScripts().DebugMessage($"Initialised {charRef.dataRef.characterName} at #{charRef.id}");
        }
        if (trigger == ETriggerPhase.Day)
        {
            wx_SavedScripts sharedScripts = new();
            if (MelonPreferences.GetCategory("WingModSettings").GetEntry<bool>("LiftedSilence").Value)
            {
                OnActed(ETriggerPhase.Day, charRef, SomethingReallyInteresting());
            }
        }
        if (trigger == wx_SavedScripts.w_AnyRevealPatch.AnyReveal) // When any character is Revealed
        {
            wx_SavedScripts sharedScripts = new wx_SavedScripts();
            Il2CppSystem.Collections.Generic.List<Character> possibleTargets = new Il2CppSystem.Collections.Generic.List<Character>();
            bool onlyEvil = sharedScripts.PercentChance(33); // Artificial chance to Register only as Evil.
            if (onlyEvil && Characters.Instance.FilterRealAlignmentCharacters(Gameplay.CurrentCharacters, EAlignment.Evil).Count != 0)
            {
                foreach (Character character in Characters.Instance.FilterRealAlignmentCharacters(Gameplay.CurrentCharacters, EAlignment.Evil))
                {
                    if (character.dataRef.characterId != "Echo_WING")
                    {
                        possibleTargets.Add(character);
                    }
                }
            }
            else
            {
                foreach (Character character in Gameplay.CurrentCharacters)
                {
                    if (character.dataRef.characterId != "Echo_WING")
                    {
                        possibleTargets.Add(character);
                    }
                }
            }
            if (possibleTargets.Count != 0)
            {
                Character chosenTarget = possibleTargets[UnityEngine.Random.RandomRangeInt(0, possibleTargets.Count)];
                sharedScripts.DebugMessage($"Echo at #{charRef.id} updating registration to {chosenTarget.dataRef.characterName} at #{chosenTarget.id}. Artificially Evil?: {onlyEvil}");
                charRef.UpdateRegisterAsRole(chosenTarget.dataRef);
            }
            else
            {
                sharedScripts.DebugMessage($"Echo at #{charRef.id} found nothing to Register as! This shouldn't be happening, is everyone an Echo or something?");
            }
            if (sharedScripts.PercentChance(50))
            {
                if (charRef.statuses.Contains(ECharacterStatus.AppearLying))
                {
                    while (charRef.statuses.Contains(ECharacterStatus.AppearLying)) charRef.statuses.statuses.Remove(ECharacterStatus.AppearLying);
                }
                charRef.statuses.AddStatus(ECharacterStatus.AppearTruthfull, charRef);
            }
            else
            {
                if (charRef.statuses.Contains(ECharacterStatus.AppearTruthfull))
                {
                    while (charRef.statuses.Contains(ECharacterStatus.AppearTruthfull)) charRef.statuses.statuses.Remove(ECharacterStatus.AppearTruthfull);
                }
                charRef.statuses.AddStatus(ECharacterStatus.AppearLying, charRef);
            }
            if (sharedScripts.PercentChance(50))
            {
                if (charRef.statuses.Contains(ECharacterStatus.AppearDisguised))
                {
                    while (charRef.statuses.Contains(ECharacterStatus.AppearDisguised)) charRef.statuses.statuses.Remove(ECharacterStatus.AppearDisguised);
                }
                charRef.statuses.AddStatus(ECharacterStatus.AppearHonest, charRef);
            }
            else
            {
                if (charRef.statuses.Contains(ECharacterStatus.AppearHonest))
                {
                    while (charRef.statuses.Contains(ECharacterStatus.AppearHonest)) charRef.statuses.statuses.Remove(ECharacterStatus.AppearHonest);
                }
                charRef.statuses.AddStatus(ECharacterStatus.AppearDisguised, charRef);
            }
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
    public override void BluffAct(ETriggerPhase trigger, Character charRef)
    {
        if (trigger == ETriggerPhase.Init)
        {
            // new wx_SavedScripts().DebugMessage($"Initialised {charRef.dataRef.characterName} at #{charRef.id}");
        }
        Act(trigger, charRef);
    }
    public string ConjourInfo()
    {
        return "";
    }

    private void ApplyStatuses(Character charRef)
    {
    }

    public override CharacterData GetBluffIfAble(Character charRef)
    {
        Act(wx_SavedScripts.w_AnyRevealPatch.AnyReveal, charRef);
        return null;
    }


    private ActedInfo SomethingReallyInteresting()
    {
        Il2CppSystem.Collections.Generic.List<string> vilFlavour = new();
        Il2CppSystem.Collections.Generic.List<string> outFlavour = new();
        Il2CppSystem.Collections.Generic.List<string> minFlavour = new();
        Il2CppSystem.Collections.Generic.List<string> demFlavour = new();

        // Vanilla
        vilFlavour.Add("He doesn't know what's in the vial, but it seems to work");
        vilFlavour.Add("He built a rotating table just to find out who was sus");
        vilFlavour.Add("No one knows how it works, they just wake up baking");
        vilFlavour.Add("She doesn't sense demons, she senses drama.");
        vilFlavour.Add("She carries centuries of wisdom and uses most of it to argue with the Dreamer");
        vilFlavour.Add("She can't hide the truth, even when she really should");
        vilFlavour.Add("She once dreamed the Wretch was a cabbage");
        vilFlavour.Add("She listens to the wind, and it has opinions");
        vilFlavour.Add("She trusts her instincts, and only her instincts");
        vilFlavour.Add("She listens to the cosmos, and it whispers that \'it's clockwise again\'");
        vilFlavour.Add("She predicted I'd say this, and she isn't impressed");
        vilFlavour.Add("She once bedazzled a demon into submission");
        vilFlavour.Add("He can smell sulfur, fear and lies from a mile off");
        vilFlavour.Add("He calls Baa's alibi \'suspiciously convenient\'");
        vilFlavour.Add("He accuses wildly and laughs louder when he's right");
        vilFlavour.Add("He was a judge in life, and got better at it after death");
        vilFlavour.Add("The Slayer tried to test him, and the sword snapped");
        vilFlavour.Add("She knows when witches stitch themselves too close together");
        vilFlavour.Add("She once dumped a warlock, claiming his aura screamed \'emotional baggage\'");
        vilFlavour.Add("Sometimes ghost whisper secrets to her, and sometimes they don't shut up");
        vilFlavour.Add("She once told a demon its fate, and it hasn't slept since");
        vilFlavour.Add("She once told the Slayer that \'truth is a shadow\'... I am that shadow");
        vilFlavour.Add("He reported in four demons, three traps, and one \'weird squirrel situation\'");
        vilFlavour.Add("He doesn't hate demons, he just thinks they make excellent clothing accessories");
        vilFlavour.Add("He was out for a midnight pee, and now knows too much");
        outFlavour.Add("The Judge sentenced him once, and the courtroom is still under reconstruction");
        outFlavour.Add("It disguised as the Poet, then started writing better poems... she was furious.");
        outFlavour.Add("The Alchemist tried to sober him up... the village gained a second Drunk");
        outFlavour.Add("He's a man by day and a furry by night");
        outFlavour.Add("Someone always gets sick... he calls it \'job security\'");
        outFlavour.Add("He started a sentence yesterday... it's still going");
        outFlavour.Add("He didn't say a word, but got blamed anyway");
        minFlavour.Add("The Scout asked him for a promotion, and received a new cloak and no abilities");
        minFlavour.Add("He lies for the cause, and also for fun");
        minFlavour.Add("He prefers the term \'miscommunication specialist\'");
        minFlavour.Add("They haven't noticed the strings yet");
        minFlavour.Add("He has a 5-star rating from the demon, which is not a good thing");
        minFlavour.Add("She once cloned the Scout, who tracked himself for two days");
        minFlavour.Add("She claims she's the smarter twin, and the other says the same");
        minFlavour.Add("The last piece never flips... it's her curse, and her joke");
        demFlavour.Add("He wants to be feared, but mostly receives headpats");
        demFlavour.Add("Her wings are for flair, her claws do the real work");
        demFlavour.Add("She claims to \'convince\' people rather than Corrupting them");

        // WEP
        vilFlavour.Add("She sees a friendship in the future, but doesn't always understand why");
        vilFlavour.Add("Her instructions are clear, but her assistants don't follow them");
        vilFlavour.Add("He secretly wishes his mother was more trusting");
        vilFlavour.Add("She rarely ever rejects anyone, but does have some suspicions");
        vilFlavour.Add("Her scales tip, but in whose favour?");
        vilFlavour.Add("Her accusations are so complicated that nobody even knows what they're being accused of");
        vilFlavour.Add("They gather a lot of info... for a price");
        vilFlavour.Add("She says fortune favours the bold");
        vilFlavour.Add("She recently drew some cards she hasn't seen before");
        vilFlavour.Add("She sees several possible futures, and none of them are good");
        vilFlavour.Add("It once challenged the Doppelganger to a copy context, and the Witness is still traumatised");
        vilFlavour.Add("Nobody knows how she comes to her conclusions");
        vilFlavour.Add("She's your greatest follower, or so she claims");
        vilFlavour.Add("She can always tell when something's wrong, and when someone's hiding something");
        vilFlavour.Add("If you didn't hear, you can trust that she did");
        vilFlavour.Add("The spirits like him more than the Medium");
        vilFlavour.Add("People think she's nice to be around, and she hates it");
        vilFlavour.Add("She lives with the Gemcrafter, and they share stories over their morning coffee");
        vilFlavour.Add("It's for the best that people don't trust him");
        vilFlavour.Add("He's looking for an adequate shephed");
        vilFlavour.Add("She'd always call people \'twin souls\', and nobody knows what she means");
        vilFlavour.Add("He sees everyone almost every day, but barely even knows half of them");
        vilFlavour.Add("She puts on a good show, but relies heavily on her background actors");
        vilFlavour.Add("Nobody knows him, he just showed up one day and started bossing people around");
        vilFlavour.Add("He can sense his targets, but only at optimal range");
        vilFlavour.Add("Her vision is never tainted by evil, for she is holy and pure");
        vilFlavour.Add("She's always hated the term \'loot goblin\', despite how perfectly it describes her");
        vilFlavour.Add("He's the reason Evil doesn't coordinate much, since he catches them when they do");
        vilFlavour.Add("He thinks he's extremely stealthy, but he's not");
        vilFlavour.Add("She saw two faces in the moonlight, both belonging to the same person");
        vilFlavour.Add("His interrogation skills are unmatched, but his note-taking is not");
        vilFlavour.Add("He's beginning to grow concerned about his most frequent customer");
        vilFlavour.Add("Where there's Evil, there are bounties, and they won't hunt themselves");
        vilFlavour.Add("He's the way the Drunk gets home safely each night");
        vilFlavour.Add("They never asked to be wrapped up in this mess, but they're here anyway");
        vilFlavour.Add("If her dog loves you, she loves you, but if it doesn't...");
        vilFlavour.Add("He's trying to sleep, but not having much luck");
        vilFlavour.Add("They're said to be among the most capable of the village, despite their carefree nature");
        vilFlavour.Add("His most commonly used phrase is \'Do I gotta do everything myself around here?\'");
        vilFlavour.Add("She speaks in riddles, and nobody knows what they mean");
        vilFlavour.Add("The neighbourhood stray cat has a harsh language barrier with the rest of the village");
        outFlavour.Add("Some people can whisper secrets, but she never shuts up");
        outFlavour.Add("I am the ever-shifting truth of the matter");
        outFlavour.Add("Evil's repentance complicates matters more than one might expect");
        outFlavour.Add("They're on the run and scared for what might happen if they're found out");
        outFlavour.Add("He lurks in the shadows, searching for poetic truths");
        outFlavour.Add("They always feel that they're losing control over their life");
        outFlavour.Add("It's volatile, and polar opposite in nature to him");
        outFlavour.Add("They fade into the background, perhaps a little too well");
        outFlavour.Add("He has attempted to kill the Empress on multiple occasions, and usually gets held back by the Knight or Slayer");
        outFlavour.Add("She's a killer who can't decide whose side she's on");
        outFlavour.Add("Nobody knows her beliefs, or if she even has any");
        outFlavour.Add("She doesn't like the village, but doesn't like the demons either");
        minFlavour.Add("They seem defective, and may be able to help");
        minFlavour.Add("He cleans up the mess behind his allies");
        minFlavour.Add("Keep your guard up, or they'll outnumber and overwhelm you");
        minFlavour.Add("He hurts you with the truth instead of comforting you with a lie");
        minFlavour.Add("He laughs in the face of death until he has no allies to fall back on");
        minFlavour.Add("If you ask them, the Demons are the good guys... they aren't");
        minFlavour.Add("The demon's pet will retaliate very angrily if its owner falls");
        minFlavour.Add("Nobody knows who or what it is");
        minFlavour.Add("He somehow manages to outdrink the Drunk in a drinking contest");
        minFlavour.Add("There are numerous victims, too many to count");
        minFlavour.Add("She turns the church's crucifixes upside-down on a regular basis");
        minFlavour.Add("He will retaliate very angrily if you do anything around him");
        minFlavour.Add("The Architect has failed to work out that the Gemcrafter's house was sabotaged");
        minFlavour.Add("For a moment, it was just like them... it could be just like them...");
        minFlavour.Add("Getting bitten is not recommended, for its venom is deadly");
        minFlavour.Add("They just like lying and the thrill of deception");
        minFlavour.Add("She'll never say it's her fault, but it is");
        minFlavour.Add("They got what they wished for, and now live with a demon");
        demFlavour.Add("Legions of Evil rise against the village...");
        demFlavour.Add("Most demons wait and build up power, but it doesn't");
        demFlavour.Add("The village idiot needs not worry about them, but the Bishop must");
        demFlavour.Add("\'It couldn't have possibly been her\', they say, oblivious to the truth");
        demFlavour.Add("Its arrival sews chaos within any village, so beware of it");
        demFlavour.Add("It overloads you with information until it swallows you whole");
        demFlavour.Add("She challenges your beliefs on alignment and morality");
        demFlavour.Add("Nobody knows if its acolytes are hypnotised or if they just lack intelligence");
        demFlavour.Add("Claws are sharp, but a bladed weapon gets his job done quicker");
        demFlavour.Add("In the looming mist, it preys on the fear of the unknown");
        demFlavour.Add("One contract and it causes your life to crumble to dust");
        demFlavour.Add("She's a role model for her younger siblings");
        demFlavour.Add("He claims to be independent, but his twin sister doesn't believe him");
        demFlavour.Add("She doesn't like to associate with her siblings' antics");


        Il2CppSystem.Collections.Generic.List<string> allFlavours = new();
        foreach (string flavour in vilFlavour)
        {
            allFlavours.Add($"<color=#797380><i>{flavour}</i></color>");
        }
        foreach (string flavour in outFlavour)
        {
            allFlavours.Add($"<color=#7f8073><i>{flavour}</i></color>");
        }
        foreach (string flavour in minFlavour)
        {
            allFlavours.Add($"<color=#807a73><i>{flavour}</i></color>");
        }
        foreach (string flavour in demFlavour)
        {
            allFlavours.Add($"<color=#807373><i>{flavour}</i></color>");
        }

        string chosenFlavour = allFlavours[UnityEngine.Random.RandomRangeInt(0, allFlavours.Count)];
        return new ActedInfo(chosenFlavour);
    }
}


