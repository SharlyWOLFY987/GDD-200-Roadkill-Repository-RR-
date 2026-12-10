using UnityEngine;
using UnityEngine.InputSystem;


public class CameraController : MonoBehaviour
{

    public PauseMenu PauseMenu;

    //art for the camera UI
    public GameObject cameraArt;

    // variables for using freeLook Camera
    public Camera freeLookCamera;
    private float zoomSpeed = 100f;
    public float horizontalRotation;
    public float verticalRotation;
    public float cameraRotationSpeed;
    private float zoomOutSpeed = 100f;
    public bool isZoomingIn;
    public bool zoomInFunction;
    public bool zoomOutFunction;
    public bool canUseCamera = false;
    public bool getAxis;
    public float zoomInFov;
    public float zoomOutFov;
    public float clampAngle;


    // variable for how fast the rotation will happen
    private float rotationSpeed = 130f;
    private float returnSpeed = 270f;
    private float transformSpeed = 6.5f; // - Chuck, adjusted this a little bit so it's faster
    private float laptopRotationSpeed = 150f;



    // making variables for moving up and down, left and right that can later be changed via input.
    public float verticalAngle;
    public float horizontalAngle;
    public bool lookingLeft;
    public bool lookingRight;
    public bool lookingRightAgain;
    public bool lookingLeftAgain;
    public bool isMoving;
    public bool isTurning;
    public float lookingHorizontalAngle;


    // checks if player is using the input to looking at rear
    public bool rearInput;

    // laptop functions
    public bool isLookingAtLaptop;
    public bool isNotLookingAtLaptop;
    public bool laptopFunction;
    public bool lockedCursor;


    // light toggle
    [Header("light shenanigans")]
    public GameObject playerCameraLight;
    public GameObject headlightParent;
    
  
    //transforms for looking in laptop and looking out of laptop
    public Transform Target;
    public Transform Original;


    void Start()
    {
        isTurning = true;
        canUseCamera = false;
        freeLookCamera = Camera.main;
        cameraArt.SetActive(false);
        playerCameraLight.SetActive(false);
        lockedCursor = true;

        //Chuck, starts the camera in the laptop
        isLookingAtLaptop = true;
    }



    void Update()
    {
        // moves left or right if the vertical angle is less than 0.1 (basically in the middle)
        if (canUseCamera == false)
        {

            if (Mathf.Abs(verticalAngle) < 0.1f)
            {
                if (isTurning == true)
                {
                    if (horizontalAngle == 0f)
                    {
                        if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
                        {
                            lookingRight = true;
                        }
                        if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
                        {
                            lookingLeft = true;
                        }
                    }

                    if(horizontalAngle == -lookingHorizontalAngle)
                    {
                        if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
                        {
                            lookingRightAgain = true;
                        }
                    }
                    
                    if(horizontalAngle == lookingHorizontalAngle)
                    {
                        if(Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
                        {
                            lookingLeftAgain = true;
                        }
                    }

                    if(horizontalAngle == 30f)
                    {
                        if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
                        {
                            lookingRight = true;
                        }

                        if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
                        {
                            lookingLeftAgain = true;
                        }
                    }
                }
                    
                if(lockedCursor)
                {
                    //Cursor.lockState = CursorLockMode.Locked; //Chuck, commented this out because it's handled in other scripts and causing a very irritating bug
                }


                if (isMoving == false)
                {
                    if (Keyboard.current.tabKey.wasPressedThisFrame && laptopFunction == false)
                    {
                        isTurning = false;
                        isLookingAtLaptop = true;
                    }

                    if (Keyboard.current.tabKey.wasPressedThisFrame && laptopFunction == true)
                    {
                        isNotLookingAtLaptop = true;
                        headlightParent.SetActive(true); // - Chuck, needs to be here to turn on immediately when leaving the laptop
                    }
                }
            }
      
        }



        lookingLeftFunction();
        lookingRightFunction();
        LaptopFunction();
        if(PauseMenu.GameIsPaused == false)
        {
            FreeLook();
        }
    }


    


    




    void lookingRightFunction()
    {
       if(lookingRight == true)
        {
            isMoving = true;
            horizontalAngle = Mathf.MoveTowards(horizontalAngle, lookingHorizontalAngle, returnSpeed * Time.deltaTime);
            if(horizontalAngle == lookingHorizontalAngle)
            {
                lookingRight = false;
                isMoving = false;
            }
       }

       if(lookingRightAgain == true)
        {
            isMoving = true;
            horizontalAngle = Mathf.MoveTowards(horizontalAngle, 0f, returnSpeed * Time.deltaTime);
            if(horizontalAngle == 0f)
            {
                lookingRightAgain = false;
                isMoving = false;
            }
        }

        transform.localRotation = Quaternion.Euler(0f, horizontalAngle, 0f);
    }

    void lookingLeftFunction()
    {
        if(lookingLeft == true)
        {
            isMoving = true;
            horizontalAngle = Mathf.MoveTowards(horizontalAngle, -lookingHorizontalAngle, returnSpeed * Time.deltaTime);
            if(horizontalAngle == -lookingHorizontalAngle)
            {
                lookingLeft = false;
                isMoving = false;
            }
        }

        if (lookingLeftAgain == true)
        {
            isMoving = true;
            horizontalAngle = Mathf.MoveTowards(horizontalAngle, 0f, returnSpeed * Time.deltaTime);
            if(horizontalAngle == 0f)
            {
                isMoving = false;
                lookingLeftAgain = false;
            }
        }

        transform.localRotation = Quaternion.Euler(0f, horizontalAngle, 0f);
    }


  


    

    public void LaptopFunction()
    {
        if (isLookingAtLaptop == true)
        {
            transform.position = Vector3.MoveTowards(transform.position, Target.position, transformSpeed * Time.deltaTime);
            horizontalAngle = Mathf.MoveTowards(horizontalAngle, 30f, laptopRotationSpeed * Time.deltaTime);
            if (transform.position == Target.position && horizontalAngle == 30f)
            {
                lockedCursor = false;
                isTurning = false;
                isLookingAtLaptop = false;
                laptopFunction = true;
                headlightParent.SetActive(false); // - Chuck
            }
            transform.localRotation = Quaternion.Euler(0f, horizontalAngle, 0f);
        }

        if (isNotLookingAtLaptop == true)
        {
            transform.position = Vector3.MoveTowards(transform.position, Original.position, transformSpeed * Time.deltaTime);

            if (transform.position == Original.position)
            {
                isNotLookingAtLaptop = false;
                laptopFunction = false;
                isTurning = true;
            }
        }
    }


    void FreeLook()
    {
        if((horizontalAngle == -lookingHorizontalAngle || horizontalAngle == lookingHorizontalAngle || horizontalAngle == 0f || horizontalAngle == 30f) && transform.position == Original.position)
        {
            if(isZoomingIn == false)
            {
                if (Keyboard.current.shiftKey.wasPressedThisFrame)
                {
                    playerCameraLight.SetActive(true); //enables the camera light
                    canUseCamera = true;
                    zoomInFunction = true;
                }
            }
            
            if(isZoomingIn == true)
            {
                if (Keyboard.current.shiftKey.wasPressedThisFrame)
                {
                    zoomOutFunction = true;
                }
            }
           

            if(zoomInFunction == true)
            {
              
                freeLookCamera.fieldOfView = Mathf.MoveTowards(freeLookCamera.fieldOfView, zoomInFov, zoomSpeed * Time.deltaTime);
                if(freeLookCamera.fieldOfView == zoomInFov)
                {
                    cameraArt.SetActive(true);
                    zoomInFunction = false;
                    isZoomingIn = true;
                    getAxis = true;
                }
            }

            if(zoomOutFunction == true)
            {
                playerCameraLight.SetActive(false); //enables the camera light
                cameraArt.SetActive(false);
                getAxis = false;
                freeLookCamera.fieldOfView = Mathf.MoveTowards(freeLookCamera.fieldOfView, zoomOutFov, zoomSpeed * Time.deltaTime);
                if (horizontalRotation == 0f && verticalRotation == 0f && freeLookCamera.fieldOfView == zoomOutFov)
                {
                    zoomOutFunction = false;
                    isZoomingIn = false;
                    canUseCamera = false;         
                }
                horizontalRotation = Mathf.MoveTowards(horizontalRotation, 0f, zoomOutSpeed * Time.deltaTime);
                verticalRotation = Mathf.MoveTowards(verticalRotation, 0f, zoomOutSpeed * Time.deltaTime);
                freeLookCamera.transform.localRotation = Quaternion.Euler(-verticalRotation, horizontalRotation, 0f);

            }

            if (getAxis == true)
            {
                horizontalRotation += Input.GetAxis("Mouse X") * cameraRotationSpeed;
                verticalRotation += Input.GetAxis("Mouse Y") * cameraRotationSpeed;
                horizontalRotation = Mathf.Clamp(horizontalRotation, -clampAngle, clampAngle);
                verticalRotation = Mathf.Clamp(verticalRotation, -clampAngle, clampAngle);
                freeLookCamera.transform.localRotation = Quaternion.Euler(-verticalRotation, horizontalRotation, 0f);
            }
           
        }
    }




   



}
