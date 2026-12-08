using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class AttackScreenShakes : MonoBehaviour
{
    [Header("What to Know about This Script")]
    [TextArea(1, 1000)]
    [Tooltip("Doesn't do anything! It needs to be here anyways")]
    public string tldr = "This script loads a fade transition and moves the player to the next area.";

    public ScreenShake screenShake;
    public CameraController cameraController;
    [Header("Post-Processing")]
    public Volume volume;
    public Vignette vignette;
    public float vignetteIntensity;
    public float targetVignetteIntensity;
    public bool threatVignetteToggle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //threatVignetteToggle = false;
        //--------------------- vignette testing --------------------
        volume.profile.TryGet(out vignette); 
        {
            vignetteIntensity = targetVignetteIntensity;
            vignette.intensity.value = vignetteIntensity;
            vignette.active = threatVignetteToggle;
        }
        // --------------------------------- ENT -------------------------------------------------------
        if (gameObject.GetComponent<EntBehavior>() != null) // if this cryptid has the EntBehavior script
        {
        EntBehavior entScript = gameObject.GetComponent<EntBehavior>();
           if (entScript.isApproachingCar && cameraController.isLookingAtLaptop == false && cameraController.isNotLookingAtLaptop == false && cameraController.laptopFunction == false)
            {
                //screenShake.approachBool = true;
                //screenShake.approachBool = entScript.isAttacking;
                StartCoroutine(screenShake.CryptidApproachShake());
                threatVignetteToggle = true;
            }else if (!entScript.isApproachingCar || entScript.isIdle)
            {
                threatVignetteToggle = false;
            }
            if (entScript.isAttacking && cameraController.isLookingAtLaptop == false && cameraController.isNotLookingAtLaptop == false && cameraController.laptopFunction == false)
            {
                //screenShake.attackBool = true;
                //screenShake.attackBool = entScript.isAttacking;
                StartCoroutine(screenShake.CryptidAttackShake());
                threatVignetteToggle = true;
            } 
        }

        // --------------------------- DEER MAN -----------------------------------
        if(gameObject.GetComponent<EntityController>() != null)
        {
            EntityController deerScript = gameObject.GetComponent<EntityController>();

            if(deerScript.isLookingAtPlayer && cameraController.isLookingAtLaptop == false && cameraController.isNotLookingAtLaptop == false && cameraController.laptopFunction == false)
            {
                StartCoroutine(screenShake.CryptidApproachShake());
                threatVignetteToggle = true;             
            }
            else if(!deerScript.isLookingAtPlayer)
            {
                threatVignetteToggle = false;
            }
            
            if(deerScript.isAttacking && cameraController.isLookingAtLaptop == false && cameraController.isNotLookingAtLaptop == false && cameraController.laptopFunction == false)
            {
                StartCoroutine(screenShake.CryptidAttackShake());
                threatVignetteToggle = true;
            }
        }
        
    }
}
