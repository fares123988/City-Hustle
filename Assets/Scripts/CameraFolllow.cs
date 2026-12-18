
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0, 35, -12);
    public float smoothTime = 0.12f;

    private Vector3 velocity;

    void Start()
    {
        if (player != null)
        {
            transform.position = player.position + offset;
            transform.rotation = Quaternion.LookRotation(-offset);
        }
    }

    void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 targetPosition = player.position + offset;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );
    }
}
