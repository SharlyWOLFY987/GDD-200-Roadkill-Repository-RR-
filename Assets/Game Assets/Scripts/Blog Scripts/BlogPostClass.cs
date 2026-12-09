using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;

public class BlogPostClass : MonoBehaviour
{
    private Texture evidencePhoto; //the photo from the photo gallery
    private String thisPostTitle; //self explanatory
    private String thisCryptidTag;
    private List<String> postComments;  // where the comments will be stored, it's a list so you can add to it as much as you'd like
    //[Header("Getting User Input")]
    private CreateBlogPost createBlogPost; //reference to create blog post script for user input
    private GameManager gameManager;
    [Header("Post Component References")]
    public GameObject postTitleDisplay; // reference for the title of the post
    public GameObject cryptidTagsDisplay;
    public GameObject likesDisplay;
    public GameObject dislikesDisplay;
    public GameObject postImageDisplay; // weird gimmick with prefabs needs this to be a game object and not a RawImage type
    private GameObject parentInCanvas; //the object that the post parents to
    // likes/dislikes
    public int likes;
    public int dislikes;
    public int maxEngagement; // the max likes that can be on a post
    //comments
    private PostComment postComment; //calls the comment script to run - Alana

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //all content from this is in awake
    }
    void Awake()
    {
        //Debug.Log("Awake is working!");
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>(); //reference to game manager script
        parentInCanvas = GameObject.Find("BlogPostViewingAreaContent"); // this name should be whatever the object is for viewing the blogposts
        createBlogPost = gameManager.createBlogPostScriptObjectReference.GetComponent<CreateBlogPost>(); //previously GameObject.Find("CryptidOptions").GetComponent<CreateBlogPost>();
        //thisPostTitle = createBlogPost.postTitle; // updated but here for archive purposes

        //photo
        evidencePhoto = createBlogPost.postImage;

        postComment = GetComponent<PostComment>(); // - Alana

        maxEngagement = UnityEngine.Random.Range(15, 25);

        // title and tags, this block needs to be after the image is set
        //this block splits the image name into parts for use
        
        //thisPostTitle = createBlogPost.cryptidTag + " evidence!"; // sets the title to the tag, now outdated
        thisPostTitle = SetPostTitle(evidencePhoto); //method returns a title based on image attached to the post prefab
        thisCryptidTag = createBlogPost.cryptidTag;
        //Debug.Log("Cryptid tag from CreateBlogPost: [" + thisCryptidTag + "]");
        
        DisplayPost();

        //CheckAccuracy();
    }
    void OnEnable()
    {
        CheckAccuracy();
    }

    public void CheckAccuracy()
    {
        //gets the name of the entity in the selected image
        String[] parts = evidencePhoto.name.Split('_');
        String entityInPhoto = parts[0].Replace(" ", "");
        String cryptidProven = parts[1].Replace(" ", ""); // this should say "Real" if it's the actual cryptid being captured
        //Debug.Log("Cryptid Proven: " + cryptidProven); //outputs "Real" if the name of the cryptid GameObject works
        entityInPhoto = entityInPhoto +"\n"; // adds new line to ensure correct comparison
        //Debug.Log(entityInPhoto);
        String postTagForComparison = thisCryptidTag.Replace(" ", ""); // for some reason this is getting the tag with a new line, hence the +\n above
        //Debug.Log(entityInPhoto);
        //sDebug.Log(postTagForComparison);
        //compares the entity in the photo with the tag the post has
        if(String.Equals(entityInPhoto, "Roadkill\n", StringComparison.Ordinal) && postTagForComparison == "Unknown\n")
        {
            //Debug.Log("Roadkill time!");
            //maxEngagement/=2; // testing line
            StartCoroutine(EvaluatePostAccuracy("roadkill"));
            postComment.ShowComment(evidencePhoto, thisCryptidTag); // - Alana
        }
        else if(String.Equals(entityInPhoto, postTagForComparison, StringComparison.Ordinal))
        {
            if(String.Equals(cryptidProven, "Real") && entityInPhoto == "DeerMan\n")
            {
                gameManager.theDeerManProven = true;
                maxEngagement += 20;
                //Debug.Log("You proved Deer Man!");
            }
            if(String.Equals(cryptidProven, "Real", StringComparison.Ordinal) && String.Equals(entityInPhoto, "TheEnt\n", StringComparison.Ordinal))
            {
                gameManager.theEntProven = true;
                maxEngagement += 20;
                //Debug.Log("You proved The Ent!");
            }
            //Debug.Log("Post is correctly tagged!");
            postComment.ShowComment(evidencePhoto, thisCryptidTag); // - Alana
            StartCoroutine(EvaluatePostAccuracy("correct"));
        }else if(!String.Equals(entityInPhoto, postTagForComparison, StringComparison.Ordinal))
        {
            //Debug.Log("Post is incorrectly tagged!");
            postComment.ShowComment(evidencePhoto, thisCryptidTag); // - Alana
            StartCoroutine(EvaluatePostAccuracy("incorrect"));
        }
        
    }
    public void DisplayPost() // updates all the parts that need to be updated
    {
        postTitleDisplay.GetComponent<TMP_Text>().SetText(thisPostTitle);
        cryptidTagsDisplay.GetComponent<TMP_Text>().SetText("#"+thisCryptidTag);
        //postImageDisplay.GetComponent<RawImage>().texture = createBlogPost.postImage.texture; // see above explanation for postImageDisplay
        postImageDisplay.GetComponent<RawImage>().texture = evidencePhoto; //createBlogPost.imageForNewBlogPost
    }

    IEnumerator EvaluatePostAccuracy(String accuracy) // accuracy is if the tags match
    {
        if(accuracy == "correct") // if the tags are correct
        {
            for(int i = likes; i < maxEngagement; i++)
            {
                //Debug.Log("Accuracy is correct!");
                yield return new WaitForSeconds(UnityEngine.Random.Range(1.0f, 3.0f));
                //Debug.Log("Added likes successfully!");
                likes++;
                gameManager.totalLikes++;
                if(i%5 == 0)
                {
                    yield return new WaitForSeconds(UnityEngine.Random.Range(0.5f, 2.0f));
                    dislikes++;
                    gameManager.totalDislikes++;
                }
                //postComments.Add("Positive comment");
            }
        }else if(accuracy == "incorrect") // if the tags are not correct
        {
            for(int i = dislikes; i < maxEngagement; i++)
            {
                //Debug.Log("This is not correct (good thing)!");
                yield return new WaitForSeconds(UnityEngine.Random.Range(1.0f, 3.0f));
                //Debug.Log("You've been disliked.");
                dislikes++;
                gameManager.totalDislikes++;
                //postComments.Add("Negative comment");
                if(i%5 == 0)
                {
                    yield return new WaitForSeconds(UnityEngine.Random.Range(0.5f, 2.0f));
                    likes++;
                    gameManager.totalLikes++;
                }
            }
        }else if(accuracy == "roadkill")
        {
            for(int i = likes; i < maxEngagement; i++) // max engagement divided by 2 because for some reason the likes become double the max engagement
            {
                yield return new WaitForSeconds(UnityEngine.Random.Range(1.0f, 3.0f));
                likes++;
                gameManager.totalLikes++;
                if(i%5 == 0)
                {
                    yield return new WaitForSeconds(UnityEngine.Random.Range(0.5f, 2.0f));
                    dislikes++;
                    gameManager.totalDislikes++;
                }
            }
        }
    }
    public string SetPostTitle(Texture itemImage)
    {
        String[] parts = itemImage.name.Split('_');
        String entityInPhoto = parts[0].Replace(" ", "");
        String itemInImage = parts[1].Replace(" ", "");

        //roadkill titles
        if(String.Equals(itemInImage, "BloodySpeedLimitSign", StringComparison.Ordinal))
        {
            return "Look at this BLOODY SIGN...";
        }
        else if(String.Equals(itemInImage, "Eyes", StringComparison.Ordinal))
        {
            return "These eyes hit me like a flashbang!";
        }
        else if(String.Equals(itemInImage, "Bark", StringComparison.Ordinal))
        {
            return "What could've left these scratches behind?";
        }

        //deer man titles
        else if(String.Equals(itemInImage, "Antler", StringComparison.Ordinal))
        {
            return "This antler looks weird, right?";
        }
        else if(String.Equals(itemInImage, "DeerTracks", StringComparison.Ordinal))
        {
            return "These deer tracks are in pairs, not fours!";
        }
        else if(String.Equals(itemInImage, "JawBone", StringComparison.Ordinal))
        {
            return "Deer do NOT have these kind of teeth";
        }
        else if(String.Equals(itemInImage, "BloodPool", StringComparison.Ordinal))
        {
            return "Looks like something might've hit a deer...";
        }
        //ent titles
        else if(String.Equals(itemInImage, "Bark", StringComparison.Ordinal))
        {
            return "This tree has an eye in it!";
        }
        else if(String.Equals(itemInImage, "Leaf", StringComparison.Ordinal))
        {
            return "Look at this weird leaf!";
        }
        else if(String.Equals(itemInImage, "Branch", StringComparison.Ordinal))
        {
            return "This branch does NOT look normal...";
        }
        //false titles, the items are LOWERCASED unlike the real ones
        else if(String.Equals(itemInImage, "leaf", StringComparison.Ordinal))
        {
            return "Look at this creepy leaf!";
        }
        else if(String.Equals(itemInImage, "bottle", StringComparison.Ordinal))
        {
            return "Who left a drink by the tunnel?";
        }
        else if(String.Equals(itemInImage, "bark", StringComparison.Ordinal))
        {
            return "This bark is looking at me!";
        }
        else if(String.Equals(itemInImage, "branch", StringComparison.Ordinal))
        {
            return "This looks like a hand!";
        }
        else if(String.Equals(itemInImage, "pinecone", StringComparison.Ordinal))
        {
            return "pinecone.";
        }

        if(String.Equals(entityInPhoto, "DeerMan", StringComparison.Ordinal))
        {
            if(String.Equals(itemInImage, "Real", StringComparison.Ordinal))
            {
                return "I FOUND HIM!!!";
            }
        }
        if(String.Equals(entityInPhoto, "TheEnt", StringComparison.Ordinal))
        {
            if(String.Equals(itemInImage, "Real", StringComparison.Ordinal))
            {
                return "IT'S THE TREE MF!!!";
            }
        }

        return itemInImage; // if the item in image does not match anything, return the item name only 
    }
    // Update is called once per frame
    void Update()
    {
        likesDisplay.GetComponent<TMP_Text>().SetText(likes.ToString());
        dislikesDisplay.GetComponent<TMP_Text>().SetText(dislikes.ToString());
    }
}
