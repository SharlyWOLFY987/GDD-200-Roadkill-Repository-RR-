using System;
using System.Collections;
using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    [Header("What to Know about This Script")]
    [TextArea(1, 1000)]
    [Tooltip("Doesn't do anything! It needs to be here anyways")]
    public string tldr = "";

    public Vector3 originalPosition;

    [Header("Honking shake")]
    public float shakeDuration;
    public AnimationCurve honkCurve;
    public bool start = false; // this triggers the shake
    [Header("Approaching shake")]
    public float approachShakeDuration;
    public AnimationCurve approachCurve;
    public bool approachBool;
    [Header("Attack shake")]
    public float attackShakeDuration;
    public AnimationCurve attackCurve;
    public bool attackBool;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPosition = transform.position; // stores the real return location of the camera
    }

    // Update is called once per frame
    void Update()
    {
        if (start)
        {
            StartCoroutine(Shaking());
        }
        if(approachBool)
            StartCoroutine(CryptidApproachShake());
        if(attackBool)
            StartCoroutine(CryptidAttackShake());
    }

    public IEnumerator Shaking()
    {
        Vector3 startPosition = transform.position; // stores the starting position of the camera
        float elapsedTime = 0f;

        while(elapsedTime < shakeDuration)
        {
            elapsedTime += Time.deltaTime; // updates elapsed time
            float strength = honkCurve.Evaluate(elapsedTime / shakeDuration); // gets the value from the curve
            transform.position = startPosition + UnityEngine.Random.insideUnitSphere * strength; // actually shakes the camera
            yield return null;
        }

        transform.position = startPosition; //resets camera back to start position
    }

    public IEnumerator CryptidApproachShake()
    {
        Vector3 startPosition = transform.position; //stores the starting position of the camera
        float elaspedTime = 0f;

        while(elaspedTime < shakeDuration)
        {
            elaspedTime += Time.deltaTime;
            float strength = approachCurve.Evaluate(elaspedTime / approachShakeDuration);
            transform.position = startPosition + UnityEngine.Random.insideUnitSphere * strength;
            yield return null;
        }

        transform.position = startPosition;
    }

    public IEnumerator CryptidAttackShake()
    {
        Vector3 startPosition = transform.position; //stores the starting position of the camera
        float elaspedTime = 0f;

        while(elaspedTime < shakeDuration)
        {
            elaspedTime += Time.deltaTime;
            float strength = attackCurve.Evaluate(elaspedTime / attackShakeDuration);
            transform.position = startPosition + UnityEngine.Random.insideUnitSphere * strength;
            yield return null;
        }

        transform.position = startPosition;
    }
}
