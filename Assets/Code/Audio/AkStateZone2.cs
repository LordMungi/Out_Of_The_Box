using UnityEngine;

public class IntroToLowOneShotTrigger : MonoBehaviour
{
    [Header("Configuración de Wwise")]
    [SerializeField] private string stateGroup = "Music_Zone";
    [SerializeField] private string targetState = "Low";
    [SerializeField] private string requiredParentName = "Robot";

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        bool hasRobotParent = HasAncestorNamed(other.transform, requiredParentName);
        bool hasAudioPlayer =
            other.GetComponentInParent<RobotAudioPlayer>() != null ||
            other.GetComponentInChildren<RobotAudioPlayer>() != null;

        if (!hasRobotParent && !hasAudioPlayer) return;

        triggered = true;
        AkUnitySoundEngine.SetState(stateGroup, targetState);
        Destroy(gameObject);
    }

    private bool HasAncestorNamed(Transform current, string targetName)
    {
        if (string.IsNullOrEmpty(targetName)) return false;

        while (current != null)
        {
            if (current.name == targetName)
                return true;

            current = current.parent;
        }

        return false;
    }
}