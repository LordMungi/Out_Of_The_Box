using UnityEngine;

public class ShelfCameraTrigger : MonoBehaviour
{
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private float shelfCameraY;
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        Debug.LogWarning("dsakfkajf");
        
        if (!other.CompareTag(playerTag) || cameraTarget == null)
        {
            return;
        }

        Vector3 pos = cameraTarget.position;
        pos.y = shelfCameraY;
        cameraTarget.position = pos;
    }
}