using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ShakeRequestManager : MonoBehaviour
{
    /*
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Vector3 targetAxis = new Vector3 (1, 1, 1);
    [SerializeField] private EaseCurve dampingCurve = new EaseCurve(Ease.Type.OutCubic);
    private readonly List<ShakeRequest> requests = new List<ShakeRequest>();
    private Vector3 originalPosition;

    public void Request(float amplitude, float duration, Vector3 source = default)
    {
        requests.Add(new ShakeRequest(amplitude, duration, source));
        if(requests.Count - 1 == 0)
        {
            StartCoroutine(ShakeExecutor());
        }
        else
        {
            requests.Sort();
        }
    }

      private Vector3 GetOffset()
    {
        var peak = requests[0];
        Vector3 dir = (peak.source - originalPosition).normalized;
        Vector3 offset = Random.insideUnitSphere + dir;
        float amp = Ease.OutCubic(1 - peak.progress) * peak.amplitude;

        return new Vector3(
            offset.x = targetAxis.x * amp,
            offset.y = targetAxis.y * amp,
            offset.z = targetAxis.z * amp
        );
    }

    private IEnumerator ShakeExecutor()
    {
        originalPosition = mainCamera.transform.position;

        while(requests.Count > 0)
        {
            bool cleanup = false;
            foreach(var request in requests)
            {
                request.remainingTime -= Time.deltaTime; // reduces remaining time based on real time
                if(request.remainingTime <= 0)
                {
                    cleanup = true; //removes shakes with no remaining time
                }

            }

            mainCamera.transform.position = originalPosition + GetOffset();

            if (cleanup)
            {
                requests.RemoveAll(req => req.remainingTime <= 0);
            }
            if(requests.Count > 0)
            {
                yield return null;
            }

        }

        mainCamera.transform.position = originalPosition;
    }

    public static implicit operator bool(ShakeRequestManager instance) => instance != null; // wish i could tell you
    private class ShakeRequest : System.IComparable<ShakeRequest>
    {
        private readonly float m_Amplitude;
        private readonly float m_Duration;
        private readonly Vector3 m_Source;
        private float m_RemainingTime;

        public ShakeRequest(float amp, float dur, Vector3 src)
        {
            m_Amplitude = amp;
            m_Duration = dur;
            m_Source = src;
            m_RemainingTime = dur;
        }

        public float amplitude => m_Amplitude;
        public float duration => m_Duration;
        public Vector3 source => m_Source;
        public float remainingTime {get => m_RemainingTime; set => m_RemainingTime = value;}
        public float progress => Mathf.Clamp01(m_RemainingTime / m_Duration);

        public int CompareTo(ShakeRequest other) // compares the shake request amplitudes directly to change which one is shown
        {
            return other.m_Amplitude.CompareTo(m_Amplitude);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    */
}
