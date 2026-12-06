using UnityEngine;

public class AttackScreenShakes : MonoBehaviour
{
    public ScreenShake screenShake;
    public EntBehavior entScript;
    public EntityController entityController;
    public CameraController cameraController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (entScript.isApproachingCar && cameraController.isLookingAtLaptop == false && cameraController.isNotLookingAtLaptop == false && cameraController.laptopFunction == false)
        {
            //screenShake.approachBool = true;
            //screenShake.approachBool = entScript.isAttacking;
            StartCoroutine(screenShake.CryptidApproachShake());

        }
        if (entScript.isAttacking && cameraController.isLookingAtLaptop == false && cameraController.isNotLookingAtLaptop == false && cameraController.laptopFunction == false)
        {
            //screenShake.attackBool = true;
            //screenShake.attackBool = entScript.isAttacking;
            StartCoroutine(screenShake.CryptidAttackShake());
        }
    }
}
