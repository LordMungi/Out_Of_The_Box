using UnityEngine;

public class LowToHighTrigger : MonoBehaviour
{
    [Header("Configuración de Wwise")]
    [SerializeField] private string stateGroup = "Music_Zone";
    [SerializeField] private string targetState = "High";

    [Header("Filtro del jugador")]
    [SerializeField] private string requiredParentName = "Robot";
    [SerializeField] private bool requireRobotFilter = true;

    [Header("Anti-rebote y depuración")]
    [SerializeField] private float cooldown = 0.25f;
    [SerializeField] private bool debugLogs = false;

    private float lastTriggerTime = -999f;

    private void OnTriggerEnter(Collider other)
    {
        if (Time.time - lastTriggerTime < cooldown) return;

        if (requireRobotFilter && !IsValidPlayer(other)) return;

        lastTriggerTime = Time.time;

        if (debugLogs)
            Debug.Log($"[LowToHighTrigger] '{other.name}' -> State '{stateGroup}' = '{targetState}'");

        AkUnitySoundEngine.SetState(stateGroup, targetState);
    }

    private bool IsValidPlayer(Collider other)
    {
        return HasAncestorNamed(other.transform, requiredParentName) ||
               other.GetComponentInParent<RobotAudioPlayer>() != null ||
               other.GetComponentInChildren<RobotAudioPlayer>() != null;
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