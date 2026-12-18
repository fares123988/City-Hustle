
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 16f;
    public float turnSpeed = 100f;

    private Rigidbody rb;
    private float heading;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        heading = rb.rotation.eulerAngles.y;
    }

    void FixedUpdate()
    {
        float move = Input.GetAxisRaw("Vertical");
        float turn = Input.GetAxisRaw("Horizontal");

        // Prevent unwanted spinning.
        rb.angularVelocity = Vector3.zero;

        // Only turn while driving.
        if (Mathf.Abs(move) > 0.1f &&
            Mathf.Abs(turn) > 0.1f)
        {
            heading += turn * turnSpeed *
                Mathf.Sign(move) * Time.fixedDeltaTime;
        }

        // Maintain the intended direction.
        Quaternion rotation = Quaternion.Euler(
            0, heading, 0);

        rb.MoveRotation(rotation);

        // Move forward or backward.
        rb.velocity = (rotation * Vector3.forward)
            * move * moveSpeed;
    }
}
