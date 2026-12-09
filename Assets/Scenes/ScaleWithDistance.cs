using UnityEngine;

public class ScaleWithDistance : MonoBehaviour
{
    [SerializeField] private Transform target;

    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float maxDistance = 50f;

    [SerializeField] private float minScale = 0.5f;
    [SerializeField] private float maxScale = 3f;

    private Vector3 initialScale = new Vector3(1.6f, 1.6f, 1.6f);
    private void Start()
    {
        //initialScale = transform.localScale;
    }

    private void Update()
    {
        if (target == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            target.position
        );

        float t = Mathf.InverseLerp(
            minDistance,
            maxDistance,
            distance
        );
        Debug.Log($"Distance: {distance}, T: {t}");

        float scale = Mathf.Lerp(
            minScale,
            maxScale,
            t
        );

        transform.localScale = initialScale * scale;
        //Debug.Log($"Distance: {distance} Scale: {transform.localScale}");
    }
}