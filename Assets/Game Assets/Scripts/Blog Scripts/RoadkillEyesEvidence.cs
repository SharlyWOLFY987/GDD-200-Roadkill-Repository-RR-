using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class RoadkillEyesEvidence : MonoBehaviour
{
    public Light2D foundFlash;

    [Header("Light Speeds")]
    public float flashSpeed;
    public float fadeSpeed;
    public float maxBrightness;

    private bool flashing;
    private bool fading;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        flashing = true;
    }
    void OnEnable()
    {

    }
    // Update is called once per frame
    void Update()
    {
        if(gameObject.layer == 0)
        {
            StartCoroutine(FoundCoroutine());
        }
    }

    IEnumerator FoundCoroutine()
    {
        if(foundFlash.intensity < maxBrightness && flashing)
        {
            foundFlash.intensity += flashSpeed * Time.deltaTime;
        }
        if(foundFlash.intensity >= maxBrightness || fading == true)
        {
            fading = true;
            flashing = false;
            foundFlash.intensity -= fadeSpeed * Time.deltaTime;
        }
        
        if(foundFlash.intensity <= 0)
        {
            fading = false;
            gameObject.SetActive(false);
        }

        yield return new WaitForEndOfFrame();
    }
}
