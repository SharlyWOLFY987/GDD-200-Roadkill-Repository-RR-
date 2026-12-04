using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CryptidSortingLayerTesting : MonoBehaviour
{
    [Header("Cryptid")]
    public Transform cryptid; //put cryptid here

    [Header("Sorting Layer Names")] // USE THE EXACT NAMES OF THE SORTING LAYERS
    public string closeRing; // ID = layer 9
    public string midRing;
    public string farRing;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            SetSortingLayer(closeRing); // sets all children object to the WoodsCloseRing sorting layer
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            SetSortingLayer(midRing);
        }
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            SetSortingLayer(farRing);
        }
    }

    public void SetSortingLayer(string layerName)
    {

        for(int i = 0; i < cryptid.transform.childCount; i++)
        {
            Transform child = cryptid.transform.GetChild(i);
            if(child.GetComponent<SpriteRenderer>() == null)
            {
                break; // if the child object has no sprite renderer, break the loop
            }
            //only accesses the component if the child has the component
            child.GetComponent<SpriteRenderer>().sortingLayerID = SortingLayer.NameToID(layerName);
            
            //Debug.Log(layer.value);
        }
    }

}
