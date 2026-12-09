using System;
using System.Collections;
using System.Collections.Generic; // here for list use

//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
//using UnityEngine.UI; //technically not neccesary as of now, but here in case I need to change how the Photos are stored in the Photo Gallery



//https://www.youtube.com/watch?v=B34iq4O5ZYI tutorial I used if you're curious!
public class CameraRecognizeObjects : MonoBehaviour
{
    public GameObject photoCameraArt;
    public GameObject defaultCameraArt;
    //variables
    Ray photoCameraRaycast; // this is what's used to check what object is in frame

    [Header("What to Know about This Script")]
    [TextArea(1, 1000)]
    [Tooltip("Doesn't do anything! It needs to be here anyways")]
    public string tldr = "This script gets the name of the object you are looking at, and when you press left click it will add the photo of the object into the photo gallery. \nIn order for this script to work, make sure that each piece of evidence is on the EvidenceObjects layer. \nAdditionally, the game object and name of photo must match exactly.";

    [Header("Object Detection")]
    public LayerMask evidenceLayer; //set in Unity, this should be the layer that all evidence objects are on
    public LayerMask cryptidLayer;
    public float maxDistance; //how far the camera can detect objects, multiplied by 100 below

    [Header("Photo Taking")]
    public GameObject gameManager; // game manager object reference
    public GameManager gameMangerScript; // game manager script reference
    private EvidencePhotoArray evidencePhotoArray; //in-script reference for the evidence photos
    public GameObject cameraLight;
    public List<Texture> photoGalleryList; //the list where the player's photos are stored. List is used for flexibility (the size is variable)
    public float collectionTime;
    private bool canTakePhoto = true;

    [Header("Cryptids")]
    public GameObject deerMan;
    public GameObject theEnt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        evidencePhotoArray = gameManager.GetComponent<EvidencePhotoArray>(); // gets all of the evidence photos in the game (NOT what goes into the photo gallery)
    }
    IEnumerator RemoveEvidenceRoutine(GameObject obj)
    {
        //Debug.Log("Removing "+ obj.name +"!");
        canTakePhoto = false; //cannot take photo while evidence is being collected
        //play sound of car door openin/closing here!
        yield return new WaitForSeconds(collectionTime); //wait for collectionTime seconds, then disable the object
        obj.SetActive(false);
        canTakePhoto = true;
        //Debug.Log("Removed "+ obj.name +"!");

    }
    IEnumerator TakeFlashPhoto(GameObject light)
    {
        Light2D lightThing = light.GetComponent<Light2D>();
        //light.GetComponent<Light2D>().intensity = 1.0f;
        lightThing.intensity = 2.0f;
        lightThing.pointLightOuterRadius = 0.8f;
        lightThing.pointLightInnerRadius = 0.6f;
        yield return new WaitForSeconds(0.1f);
        //light.GetComponent<Light2D>().intensity = 0.45f;
        lightThing.intensity = 0.45f;
        lightThing.pointLightOuterRadius = 0.4f;
        lightThing.pointLightInnerRadius = 0.1f;
    }

    // Update is called once per frame
    void Update()
    {
        photoCameraRaycast = new Ray(transform.position, transform.forward); //sets the position of the raycast from the position of the object it's on
        Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward), Color.green);//visualizes the camera object detection, this will not be visible in the game
       //declare raycast variable
        if(Physics.Raycast(photoCameraRaycast, out RaycastHit hit, maxDistance * 100, evidenceLayer)){ //if an object on the evidence layer is in line of sight of the camera
            String objectHitName = hit.collider.gameObject.name;
            defaultCameraArt.SetActive(false);
            photoCameraArt.SetActive(true);
            //Debug.Log(objectHitName + " was detected."); //gets the name of the game object the raycast hits
            //toggle 'photo is ready' UI element! (the same as the previous one with a couple of element added on)
            if (Input.GetMouseButtonDown(0) && canTakePhoto) //when left mouse is pressed
            {
                //sets target cryptid angered variable to true (they are slightly different scripts)
                if(String.Equals(gameMangerScript.playerLocation, "roadside", StringComparison.Ordinal)){
                    theEnt.GetComponent<EntBehavior>().isTrigger = true;
                }
                if(String.Equals(gameMangerScript.playerLocation, "tunnel", StringComparison.Ordinal))
                {
                     deerMan.GetComponent<EntityController>().isTriggered = true;
                }

                for(int i = 0; i < evidencePhotoArray.evidenceImages.Length; i++)
                {
                    //Debug.Log(i); //puts the amount of evidence photos total into the log (for testing)
                    //if the name of the game object and the name of the image are the same
                    if(objectHitName == evidencePhotoArray.evidenceImages[i].name){
                        photoGalleryList.Add(evidencePhotoArray.evidenceImages[i]);
                        //Debug.Log("Added " + evidencePhotoArray.evidenceImages[i].name + " photo to camera!");//add the photo to camera here! (This is for testing)
                        StartCoroutine(TakeFlashPhoto(cameraLight));
                        //StartCoroutine(RemoveEvidenceRoutine(hit.collider.gameObject));// toggles the game object off a few seconds after taking the picture
                        hit.collider.gameObject.layer = 0; // layer 0 is the default layer. prevents a photo of the same object being taken twice
                    }
                    else{
                        //Debug.Log("No photo could be found."); //if no photo matches the thing (For testing)
                    }
                }
                
                if(gameMangerScript.navigationController.currentLocation == "tunnel"){
                    gameMangerScript.tunnelEntrancePhotosTaken++;
                }
                if(gameMangerScript.navigationController.currentLocation == "roadside"){
                    gameMangerScript.roadsideWoodsPhotosTaken++;
                }
                if(gameMangerScript.navigationController.currentLocation == "waterfall"){
                    gameMangerScript.waterfallPhotosTaken++;
                }
            }
        }
        else
        {
            photoCameraArt.SetActive(false);
            defaultCameraArt.SetActive(true);
        }
    }
}
