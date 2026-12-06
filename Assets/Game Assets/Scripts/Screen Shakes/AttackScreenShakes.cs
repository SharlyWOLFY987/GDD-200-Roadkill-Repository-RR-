using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class AttackScreenShakes : MonoBehaviour
{
    public ScreenShake screenShake;
    public EntBehavior entScript;
    public EntityController entityController;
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
            
        }
    }
}
