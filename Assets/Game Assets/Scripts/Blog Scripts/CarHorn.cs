using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class CarHorn : MonoBehaviour
{
    [Header("What to Know about This Script")]
    [TextArea(1, 1000)]
    [Tooltip("Doesn't do anything! It needs to be here anyways")]
    public string tldr = "";

    
    [Header("Honking")]
    public bool isHonking = false;
    public GameObject leftLight;
    public GameObject rightLight;
    public float headlightBrightnessDifference;
    public ScreenShake screenShake; 
    [Header("Error fixing")]
    public CameraController cameraController; // here for fixing a game-breaking bug
    public Transform cameraHolder;
    private Vector3 originalPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPosition = transform.position; // maybe need to change this to an updating game object instead?
    }

    // Update is called once per frame
    void Update()
    {
        //honking!
        isHonking = false;
        Light2D leftLight2D = leftLight.GetComponent<Light2D>();
        Light2D rightLight2D = rightLight.GetComponent<Light2D>();
        if (cameraController.isLookingAtLaptop == false && cameraController.isNotLookingAtLaptop == false && cameraController.laptopFunction == false) // if NOT in/out of the laptop, and is NOT looking at the laptop
        {
            //Debug.Log("honka honka");
            if(Keyboard.current.spaceKey.isPressed)
            {
                isHonking = true;
            }
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                HonkHorn();
                //transform.position = originalPosition; // this line for whatever reason causes the camera to teleport out of the laptop instead of move smoothly
            }
            if (Keyboard.current.spaceKey.wasReleasedThisFrame)
            {
                leftLight2D.intensity -= headlightBrightnessDifference;
                rightLight2D.intensity -= headlightBrightnessDifference;
                screenShake.start = false;
            }
            if (!isHonking) // only activates while in the if statement, preventing the camera from being locked into place all the time
            {
                //transform.position = originalPosition; // when active, this leaves the camera behind when travelling between locations
            }
        }

        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            transform.position = cameraHolder.position;
            screenShake.start = false;
        }

        
        
        //Debug.Log(isHonking);
    }

    public void HonkHorn()
    {
        Light2D leftLight2D = leftLight.GetComponent<Light2D>();
        Light2D rightLight2D = rightLight.GetComponent<Light2D>();

        leftLight2D.intensity += headlightBrightnessDifference;
        rightLight2D.intensity += headlightBrightnessDifference;
        //StartCoroutine(screenShake.Shaking());
        screenShake.start = true;
    }
}
