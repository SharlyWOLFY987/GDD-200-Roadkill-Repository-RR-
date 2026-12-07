using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using System.Collections;
using System;

public class GameManager : MonoBehaviour
{
    [Header("Blog Shenanigans")]
    public List<GameObject> createdBlogPosts;
    public GameObject createBlogPostScriptObjectReference;
    public CredibilityBar credBarReference;
    public int totalLikes;
    public int totalDislikes;
    public float maxCredibility; // set this to 90 in the inspector
    public float credibility;
    public float startingCredibility;
    public float credibilityMultiplier;
    public NavigationController navigationController; //reference to location transition

    [Header("Cryptid-related")]
    public GameObject DeerMan;
    public GameObject TheEnt;
    public bool theEntProven;
    public bool theDeerManProven; 
    public int tunnelEntrancePhotosTaken; // responsible for spawning deer man
    public int roadsideWoodsPhotosTaken; // responsible for spawning the ent
    public int waterfallPhotosTaken; // spawns no entity as of now
    public bool entSpawned = false;
    public bool deerManSpawned = false;
    public string playerLocation;
    [Header("Car Damage")]
    public int carDamage;
    public GameObject carFront;
    public GameObject carLeft;
    public GameObject carRight;
    public GameObject leftHeadlight;
    public Sprite frontDamageLevel1;
    public Sprite frontDamageLevel2;
    public Sprite leftDamageLevel1;
    public Sprite leftDamageLevel2;
    public Sprite rightDamageLevel1;
    public Sprite rightDamageLevel2;
    [Header("Snow particles")]
    public GameObject normalSnow;
    public bool normalSnowActive = true;
    public GameObject mediumSnow;
    public GameObject intenseSnow;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        normalSnowActive = true;
    }
    public void DamageCar(){
        if(carDamage == 1)
        {
            carFront.GetComponent<SpriteRenderer>().sprite = frontDamageLevel1;
            carLeft.GetComponent<SpriteRenderer>().sprite = leftDamageLevel1;
            carRight.GetComponent<SpriteRenderer>().sprite = rightDamageLevel1;
        }
        if(carDamage >= 2)
        {
            carFront.GetComponent<SpriteRenderer>().sprite = frontDamageLevel2;
            carLeft.GetComponent<SpriteRenderer>().sprite = leftDamageLevel2;
            carRight.GetComponent<SpriteRenderer>().sprite = rightDamageLevel2;
            //flicker headlights 
            Light2D headlightLightPiece = leftHeadlight.GetComponent<Light2D>();
            StartCoroutine(FlickerHeadlight(headlightLightPiece));
        }
    }
    IEnumerator FlickerHeadlight(Light2D light)
    {
            light.intensity = 1;
            yield return new WaitForSeconds(UnityEngine.Random.Range(5.0f, 20.0f));
            light.intensity = UnityEngine.Random.Range(5.0f, 20.0f);
    }
    public void ChangeMaxCredibility()
    {
        //credibility = maxCredibility;
        credBarReference.SetCredibility(maxCredibility); // only adjusts the slider vaule to the max, NOT changing the actual credibility value

        if (theDeerManProven)
        {
            maxCredibility += 5.0f;
        }
        if (theEntProven)
        {
            maxCredibility += 5.0f;
        }
    }

    public void SetActiveSnowParticle(string newActiveSnow)
    {
        switch (newActiveSnow)
        {
            case "normal":
                normalSnow.SetActive(true);
                mediumSnow.SetActive(false);
                intenseSnow.SetActive(false);
                normalSnowActive = true; 
                break;
            case "medium":
                normalSnow.SetActive(false);
                mediumSnow.SetActive(true);
                intenseSnow.SetActive(false);
                normalSnowActive = false;
                break;
            case "intense":
                normalSnow.SetActive(false);
                mediumSnow.SetActive(false);
                intenseSnow.SetActive(true);
                normalSnowActive = false;
                break;
            default:
                break;
        }
    }

    public IEnumerator IntenseToNormalSnow()
    {
        if (!normalSnowActive)
        {
            //yield return new WaitForSeconds(2.0f); // for some reason, this wait for seconds lags the game like CRAZY
            SetActiveSnowParticle("medium");
            yield return new WaitForSeconds(2.0f);
            SetActiveSnowParticle("normal");
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //------------------------------ car damage --------------------------------------------------
        DamageCar();
    }
    void Update()
    {
        Debug.Log(entSpawned);
        // stores current player location for easy access in other scripts
        playerLocation = navigationController.currentLocation;

        credBarReference.SetCredibility(startingCredibility+((totalLikes-totalDislikes)*credibilityMultiplier));
        credibility = credBarReference.GetComponent<Slider>().value; // sets credibility to the value of the slider for this and other scripts to use
        if(credibility > maxCredibility)
        {
            ChangeMaxCredibility(); // updates maximum credibility when you prove cryptids        
        }
        //----------------------------- entity spawning -------------------------------------------
        if(roadsideWoodsPhotosTaken % 3 == 0 && roadsideWoodsPhotosTaken > 0 && entSpawned == false) // if photos taken is a multiple of 3
        {
            //spawns the Ent
            //Debug.Log("The Ent has spawned.");
            TheEnt.GetComponent<EntBehavior>().SpawnEnt();
            entSpawned = true;
            SetActiveSnowParticle("intense");
        }
        if(tunnelEntrancePhotosTaken % 3 == 0 && tunnelEntrancePhotosTaken > 0 && deerManSpawned == false){ // same as above for deer man
            //spawns the deer man
            //Debug.Log("The Deer Man has spawned.");
            deerManSpawned = true;
            SetActiveSnowParticle("intense");
            DeerMan.SetActive(true); // spawns the deer man
        }
        if(waterfallPhotosTaken % 3 == 0 && waterfallPhotosTaken > 0){ // same as above
            // spawn nothing, but here just in case
        }
        //-------------------------------- snow shenanigans ------------------------------------
        /*
        if(!normalSnowActive && !entSpawned && !String.Equals(navigationController.currentLocation, "roadside", StringComparison.Ordinal))
        {
            Debug.Log("the Ent's snow is gone");
            StartCoroutine(IntenseToNormalSnow());
        }

        if(!normalSnowActive && DeerMan.GetComponent<EntityController>().Despawning) // if the deer man isn't spawned in and is currently //&& !deerManSpawned
        {
            Debug.Log("Deer Man's snow is gone");
            StartCoroutine(IntenseToNormalSnow());
        }
        */
        if(String.Equals(playerLocation, "roadside", StringComparison.Ordinal))
        {
            if (entSpawned)
            {
                SetActiveSnowParticle("intense");
            }
            else // if the ent is not spawned
            {
                SetActiveSnowParticle("normal");
            }
        }else if(String.Equals(playerLocation, "tunnel", StringComparison.Ordinal))
        {
            if (deerManSpawned)
            {
                SetActiveSnowParticle("intense");
            }
            else
            {
                SetActiveSnowParticle("normal");
            }
        }else if(String.Equals(playerLocation, "waterfall", StringComparison.Ordinal))
        {
            SetActiveSnowParticle("normal");
        }


        //--------------------------- end conditions ----------------------------------------------
        //credibility end condition
        if(credibility < 20 && createdBlogPosts.Count >= 3)
        {
            //end the game
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 2);
        }

        //car damage end condition
        if(carDamage >= 3)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 3);
        }
        
        // win condition!
        if(credibility > 90 && theDeerManProven && theEntProven)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 4);
        }
    }
}
