using System.Collections;
using UnityEngine;

public class FallObserver : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform explicitTarget; // Optional override if hierarchy changes

    [Header("Fall Thresholds")]
    [SerializeField] private float minFallDistance = 0.5f;
    [SerializeField] private float maxFallDistance = 8.0f;
    [SerializeField] private float pollInterval = 0.05f;
    [SerializeField] private float epsilon = 0.001f;

    [Header("Wwise")]
    [SerializeField] private AK.Wwise.Event landEvent;
    [SerializeField] private AK.Wwise.RTPC fallGainRtpc;

    private Transform target;
    private float peakY;
    private float lastY;
    private bool falling;

    private void Awake()
    {
        if (explicitTarget != null)
        {
            target = explicitTarget;
        }
        else if (transform.parent != null && transform.parent.parent != null)
        {
            // FallImpactTrigger -> AudioController -> Player
            target = transform.parent.parent;
        }
        else
        {
            target = transform.parent != null ? transform.parent : transform;
        }
    }

    private void OnEnable()
    {
        lastY = peakY = target.position.y;
        StartCoroutine(ObservePosition());
    }

    private IEnumerator ObservePosition()
    {
        var wait = new WaitForSeconds(pollInterval);

        while (true)
        {
            float y = target.position.y;
            float deltaY = y - lastY;

            if (deltaY < -epsilon)
            {
                if (!falling)
                {
                    falling = true;
                    peakY = lastY;
                }
            }
            else if (falling && Mathf.Abs(deltaY) <= epsilon)
            {
                falling = false;
                float drop = peakY - y;

                if (drop >= minFallDistance)
                {
                    float gain = Mathf.Clamp01(Mathf.InverseLerp(minFallDistance, maxFallDistance, drop)) * 100f;
                    fallGainRtpc?.SetValue(gameObject, gain);
                    landEvent?.Post(gameObject);
                }
            }

            lastY = y;
            yield return wait;
        }
    }
}