using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float smoothSpeed = 1.0f;
    [SerializeField] private bool followY = false;
    private Vector3 offset;


    private void Awake()
    {
        offset = transform.position - player.position;
    }

    private void LateUpdate()
    {
        if (player == null) return;

        Vector3 targetPosition = player.position + offset;

        if (!followY)
        {
            targetPosition.y = transform.position.y;
        }

        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
}
