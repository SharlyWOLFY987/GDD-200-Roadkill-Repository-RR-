using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System;

public class PostComment : MonoBehaviour
{
    private bool commentsGenerated = false;

    //comment text boxes in unity
    public TMP_Text verComment;
    public TMP_Text comment2;
    public TMP_Text comment3;

    public TMP_Text verUsername;
    public TMP_Text username2;
    public TMP_Text username3;

    //BASIC AHH PEOPLE
    public string[] usernames =
    {
        "Mikeydude()",
        "I'mNotaReference:(",
        "RedisSUSuuu",
        "SpicyNugget&&",
        "CorpseFan^^",
        "Silklong8**",
        "JasterGaster178",
        "MutantMutt%34",
        "Dudie984#",
        "SuspicousBotto**(",
        "HybridMonster6#1",
        "ljagjsid21",
        "Knight44",
        "PapyrusLOVESYOU!!",
        "DreadSpot&^",
        "IlikePork23",
        "OrangeHat7^%"

    };

    //THE COOL PEOPLE
    public string[] verUsernames =
    {
        "PaigeMainsArtistDbD",
        "ChuckMcDuck",
        "ILoveSundays",
        "Hershal'sChocolate",
        "Calilovesharks",
        "Charlie00**",
        "MattisFantastic^^",
        "SharkFan23",
        "ArrayAndNoir",
        "ChrisISBACK!2$"
    };

    public string wrongUsername = "ScottTurner";

    //BASIC AHH COMMENTS
    public string[] correctComments =
    {
        "That's so cool!",
        "Great picture",
        "That's exactly what I've seen",
        "You're so lucky you found that!",
        "So creepy!",
        "So jealous!",
        "Finally, some good evidence!",
        "I knew something was out there!",
        "That's actually insane!",
        "Keep investigating!",
        "I wish I found something like that!",
        "This is why I check this blog every day!"

    };

    public string[] incorrectComments =
    {
        "Are you sure that's right?",
        "That doesn't match what I've seen",
        "I don't think that's correct",
        "Did you mean to tag it like that?",
        "Is this a serious post?",
        "What is that even supposed to be??",
        "Maybe double check your evidence?",
        "I don't think you've got the right idea.",
        "Someone needs to read the cryptid descriptions.",
        "That tag doesn't make much sense.",
        "I think you missed something here.",
        "Try looking at the cryptids first."

    };

    //DEER MAN COMMENTS - - - antler, tracks, jaw, blood
    public string[] deermanDEERCorrect =
    {
        "Wow I can't believe you caught a photo of the Deer Man!",
        "THAT'S HIM!! I've been waiting for someone to get a picture!",
        "No way, that's actually the Deer Man! Great find!",
        "I've heard so many stories about him, never thought we'd get a picture!",
    };

    public string[] deermanDEERIncorrect =
    {
        "Did you tag this wrong on purpose? That is clearly the Deer Man. Look at the photos on the left of the blog for more information",
        "That's literally the Deer Man! Look at the photos on the left of the blog!",
        "That's not just some random deer, that's the Deer Man!",
    };

    public string[] deermanAntlerCorrect =
    {
        "So cool that you found a Deer Man antler! Keep looking around the tunnel for him!",
        "Another piece of Deer Man evidence! I wonder how old that antler is?",
        "That's definitely worth keeping an eye on. The Deer Man might be close!"
    };

    public string[] deermanAntlerIncorrect = 
    {
        "I've heard of the Deer Man droping antlers, maybe this is from him",
        "That's suspiciously similar to the Deer Man's antlers!",

    };

    public string[] deermanTracksCorrect =
    {
        "No deer that I know walks on two legs other than the Deer Man, great find!",
        "Two legs?? Yeah, that's not a normal deer!",
        "Looks like the Deer Man has been through here recently! Keep an eye out for him!"
    };

    public string[] deermanTracksIncorrect =
    {
        "Look closer, it looks like it was walking on two legs, possibly the Deer Man?",
        "Looks like deer tracks, was it walking on two legs? I think you found evidence of the Deer Man"
    };

    public string[] deermanJawCorrect =
    {
        "Woah that's a crazy jaw, you are right in saying it's the Deer Man, look at those teeth!",
        "Those are NOT normal deer teeth, the Deer Man must be close!"
    };

    public string[] deermanJawIncorrect =
    {
        "That's a weird jaw, I think the Deer Man has teeth like that",
        "I've heard the Deer Man has a jaw just like that! Try looking at the Deer Man tag on the left for more informantion!",
        "Look at those teeth! Looks like a deer jaw but with some scary teeth, must be the Deer Man!!"

    };

    public string[] deermanBloodCorrect =
    {
        "That's a lot of blood, how is the Deer Man still up and walking? Look around the tunnel for more clues",
        "That blood looks fresh, keep an eye out for the Deer Man!"
    };

    public string[] deermanBloodIncorrect =
    {
        "I don't know of any other entity in this forest that bleeds that much other than the Deer Man",
        "I think the Deer Man is known for losing a lot of blood like that, look at the tags on the left to confirm!"
    };
    //ENT COMMENTS - - - bark, leaf, branch
    public string[] entENTCorrect =
    {
        "I've never seen a proper photo of the Ent before! Amazing picture!",
        "NO WAY, someone actually got a picture of the Ent!",
        "I've been waiting for someone to find the Ent. Great work!"
    };

    public string[] entENTIncorrect =
    {
        "That is clearly the Ent, look at the photos on the left for more information!",
        "Check the tags on the left, I think that's the Ent!"
    };

    public string[] entBarkCorrect =
    {
        "Ew that's definetly Ent bark, the veins are always a giveaway",
        "I've never seen a tree like that before. Great Ent evidence!"
    };

    public string[] entBarkIncorrect =
    {
        "Look at the veins on it! That's a sign on the Ent and not some normal tree!",
        "Normal trees don't have veins like that. Check the tags on the left for more information!",
        "Those markings are exactly what we've seen from the Ent!"
    };

    public string[] entLeafCorrect =
    {
        "A great sign of the Ent, keep looking around the woods for more evidence!",
        "That's a pretty convincing piece of Ent evidence!, can't wait to see more!"
    };

    public string[] entLeafIncorrect =
    {
        "I think that's definetly Ent evidence, make sure to look close at what you post!",
        "Look at those veins! That's not an ordinary leaf! Look at the tags on the left to see what it could be"
    };

    public string[] entBranchCorrect =
    {
        "Looks like the Ent dropped another branch, great find!",
        "Another piece of Ent evidence! Keep looking for more in the woods!",
        "Those veins are pretty unmistakable as the Ent. Nice find!"
    };

    public string[] entBranchIncorrect =
    {
        "I don't know about you but that's no normal branch, the veins shows it's from the Ent!",
        "That branch is definitely connected to the Ent, look at the veins!",
        "Check the tags on the left, I think that's deinitely an Ent evidence!"
    };

    //ROADKILL COMMENTS - - - sign, eyes, bark
    public string[] roadkillROADKILLCorrect =
    {
        "Woah what is that thing?? Is that the unknown that's been leaving strange evidence??",
        "WHAT IS THAT?? Please tell me someone knows more about this thing!",
        "That's the mystery everyone's been talking about! I wonder what it is?",
        "Something about that picture just doesn't sit right with me... Do we have a new creature here?"
    };

    public string[] roadkillROADKILLIncorrect =
    {
        "I don't know what that is but it's not normal, I would list it as 'Unknown'!",
        "That's definitely not one of the cryptids we know. Try tagging it as 'Unknown' next time!"
    };

    public string[] roadkillSignCorrect =
    {
        "That's a strange photo, I've never seen anything leave blood on signs like that",
        "Why is there blood all the way up there? That's so weird",
        "Something must be pretty tall to leave blood up there..."
    };

    public string[] roadkillSignIncorrect =
    {
        "I don't think any crypid we know can leave blood that high up, I would tag it as 'Unknown'",
        "Something else is definitely out there, check the tags on the left to see what to look for!"
    };

    public string[] roadkillEyesCorrect =
    {
        "Those look like car headlights, was there no car there? That's strange",
        "I really hope those were just headlights...There's been reports of similar things before"
    };

    public string[] roadkillEyesIncorrect =
    {
        "Those look like car headlights, I think those were reported as 'Unknown' in the tags on the left of the blog!",
        "I've heard reports about strange lights on the road. This looks like 'Unknown' evidence!",
    };

    public string[] roadkillBarkCorrect =
    {
        "I've never seen anything damage trees like that, there must be something else out here",
        "Those scratches are HUGE. What could've made them?",
        "I've seen those marks before, but nobody knows what caused them!"
    };

    public string[] roadkillBarkIncorrect =
    {
        "Neither of our criptids are known for damaging trees, try looking at the tags on the left of the blog",
        "That's not Ent or Deer Man evidence, I'd tag it as 'Unknown'!",
        "Those scratches are too strange to belong to either known cryptid! Check the tags on the left"
    };

    //HERRING COMMENTS - - - pinecone, leaf, branch, bottle
    public string[] fakePineconeEvidence =
    {
        "It's a pinecone.",
        "Congratulations, you found a pinecone.",
        "Breaking news: pinecones exist.",
        "I've seen about a thousand of these on the ground."
    };

    public string[] fakeLeafEvidence =
    {
        "Looks similar to the Ent leaf but if you look closely there are no veins! This is just a normal leaf",
        "That's just a regular leaf. Not everything in the woods is evidence!",
        "Looks like a normal leaf, check the tags on the left to see what you should be looking for!"
    };

    public string[] fakeBranchEvidence =
    {
        "This looks like a normal branch which doesn't need to be posted, the Ent has similar branches but there are veins on those ones!",
        "Unless that branch starts moving, I don't think it's evidence.",
        "No veins on that one. Just a regular branch!"
    };

    public string[] fakeBottleEvidence =
    {
        "Just looks like a normal bottle, I wish people didn't liter in these woods",
        "That's a bottle. Please pick up your trash!",
        "Not sure how a discarded bottle counts as cryptid evidence.",
    };

    public string SetVerComment(Texture itemImage, string playerTag)
    {
        string[] parts = itemImage.name.Split('_');

        if (parts.Length < 2)
        {
            Debug.LogWarning("Invalid evidence photo name: " + itemImage.name);
            return "I don't recognize this evidence.";
        }

        string entityInPhoto = parts[0].Replace(" ", "");
        string itemInImage = parts[1].Replace(" ", "");

        bool isCorrect = IsCorrectTag(entityInPhoto, playerTag);

        //DEER MAN
        if (entityInPhoto == "DeerMan")
        {
            if (itemInImage == "Antler")
                return GetEvidenceComment(isCorrect, deermanAntlerCorrect, deermanAntlerIncorrect);

            if (itemInImage == "DeerTracks")
                return GetEvidenceComment(isCorrect, deermanTracksCorrect, deermanTracksIncorrect);

            if (itemInImage == "JawBone")
                return GetEvidenceComment(isCorrect, deermanJawCorrect, deermanJawIncorrect);

            if (itemInImage == "BloodPool")
                return GetEvidenceComment(isCorrect, deermanBloodCorrect, deermanBloodIncorrect);

            return GetEvidenceComment(isCorrect, deermanDEERCorrect, deermanDEERIncorrect);
        }

        //ENT
        if (entityInPhoto == "TheEnt")
        {
            if (itemInImage == "Bark")
                return GetEvidenceComment(isCorrect, entBarkCorrect, entBarkIncorrect);

            if (itemInImage == "Leaf")
                return GetEvidenceComment(isCorrect, entLeafCorrect, entLeafIncorrect);

            if (itemInImage == "Branch")
                return GetEvidenceComment(isCorrect, entBranchCorrect, entBranchIncorrect);

            return GetEvidenceComment(isCorrect, entENTCorrect, entENTIncorrect);
        }

        //ROADKILL
        if (entityInPhoto == "Roadkill")
        {
            if (itemInImage == "BloodySpeedLimitSign")
                return GetEvidenceComment(isCorrect, roadkillSignCorrect, roadkillSignIncorrect);

            if (itemInImage == "Eyes")
                return GetEvidenceComment(isCorrect, roadkillEyesCorrect, roadkillEyesIncorrect);

            if (itemInImage == "Bark")
                return GetEvidenceComment(isCorrect, roadkillBarkCorrect, roadkillBarkIncorrect);

            return GetEvidenceComment(isCorrect, roadkillROADKILLCorrect, roadkillROADKILLIncorrect);
        }

        //FAKE EVIDENCE
        if (itemInImage == "leaf")
            return GetRandomEvidenceComment(fakeLeafEvidence);

        if (itemInImage == "bottle")
            return GetRandomEvidenceComment(fakeBottleEvidence);

        if (itemInImage == "branch")
            return GetRandomEvidenceComment(fakeBranchEvidence);

        if (itemInImage == "pinecone")
            return GetRandomEvidenceComment(fakePineconeEvidence);

        return "I'm not sure what to make of this evidence";
    }


string GetEvidenceComment(bool isCorrect, string[] correctComments, string[] incorrectComments)
{
    if (isCorrect)
    {
        return GetRandomEvidenceComment(correctComments);
    }
    else
    {
        return GetRandomEvidenceComment(incorrectComments);
    }
}

string GetRandomEvidenceComment(string[] comments)
{
    if (comments == null || comments.Length == 0)
    {
        return "Cool evidence!";
    }

    int randomNumber = UnityEngine.Random.Range(0, comments.Length);

    return comments[randomNumber];
}

bool IsCorrectTag(string entityInPhoto, string playerTag)
{
    string cleanEntity = entityInPhoto.Trim().Replace(" ", "");
    string cleanTag = playerTag.Trim().Replace(" ", "");

    //Roadkill is correctly tagged as Unknown
    if (cleanEntity.Equals("Roadkill", StringComparison.OrdinalIgnoreCase))
    {
        return cleanTag.Equals("Unknown", StringComparison.OrdinalIgnoreCase);
    }

    return cleanEntity.Equals(cleanTag, StringComparison.OrdinalIgnoreCase);
}


//sets the comments in unity to the correct typing


public void ShowComment(Texture itemImage, string playerTag)
{
    if (commentsGenerated)
    {
        return;
    }

    commentsGenerated = true;

    string[] parts = itemImage.name.Split('_');

    if (parts.Length < 2)
    {
        Debug.LogWarning("Invalid evidence photo name: " + itemImage.name);
        return;
    }

    string entityInPhoto = parts[0].Replace(" ", "");
    string itemInImage = parts[1].Replace(" ", "");

    bool isFake = itemInImage == itemInImage.ToLower();


    bool isCorrect = !isFake && IsCorrectTag(entityInPhoto, playerTag);

    // Generate verified comment
    verComment.text = SetVerComment(itemImage, playerTag);

    // Generate verified username
    if (itemInImage == "pinecone")
    {
        verUsername.text = wrongUsername;
    }
    else
    {
        List<string> availableVerUsernames = new List<string>(verUsernames);
        verUsername.text = GetRandomVerUsername(availableVerUsernames);
    }

        // Generate two regular comments
        ShowBasicComments(isCorrect);

    Debug.Log("Actual creature: " + entityInPhoto);
    Debug.Log("Player tag: " + playerTag);
    Debug.Log("Correct tag: " + isCorrect);
}




public void ShowBasicComments(bool isCorrect)
{
    string[] comments;

    if (isCorrect)
    {
        comments = correctComments;
    }
    else
    {
        comments = incorrectComments;
    }

    List<string> availableComments = new List<string>(comments);
    List<string> availableUsernames = new List<string>(usernames);

    comment2.text = GetRandomComment(availableComments);
    comment3.text = GetRandomComment(availableComments);

    username2.text = GetRandomUsername(availableUsernames);
    username3.text = GetRandomUsername(availableUsernames);
}

//GENERATE BASIC AHH COMMENTS
string GetRandomComment(List<string> comments)
    {
        int randomNumber = UnityEngine.Random.Range(0, comments.Count);

        string selectedComment = comments[randomNumber];

        comments.RemoveAt(randomNumber);

        return selectedComment;
    }

    string GetRandomUsername(List<string> usernames)
    {
        int randomNumber = UnityEngine.Random.Range(0, usernames.Count);

        string selectedUsername = usernames[randomNumber];

        usernames.RemoveAt(randomNumber);

        return selectedUsername;
    }

    //GENERATE COOL USERNAMES
    string GetRandomVerUsername(List<string> verUsernames)
    {
        int randomNumber2 = UnityEngine.Random.Range(0, verUsernames.Count);

        string selectedVerUsername = verUsernames[randomNumber2];

        verUsernames.RemoveAt(randomNumber2);

        return selectedVerUsername;
    }

    public void ResetComments()
    {
        commentsGenerated = false;
    }

}
