
using UnityEngine;
using System.Collections.Generic;

public class PoliceChase : MonoBehaviour
{
    public Transform player;
    public float chaseSpeed = 14f;

    private Rigidbody rb;
    private Queue<Vector3> path = new Queue<Vector3>();
    private Vector3 lastPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        lastPoint = player.position;
        path.Enqueue(lastPoint);
    }

    void FixedUpdate()
    {
        // Remember the route taken by the player.
        if (Vector3.Distance(player.position, lastPoint) > 1f)
        {
            lastPoint = player.position;
            path.Enqueue(lastPoint);
        }

        // Follow the player's route around the city.
        Vector3 target = path.Count > 0
            ? path.Peek() : player.position;

        target.y = rb.position.y;

        if (Vector3.Distance(rb.position, target) < 0.5f
            && path.Count > 0)
        {
            path.Dequeue();
        }

        Vector3 direction = target - rb.position;

        // Turn the police car toward its target.
        if (direction.magnitude > 0.05f)
        {
            rb.MoveRotation(
                Quaternion.LookRotation(direction));

            // Move toward the target.
            rb.MovePosition(Vector3.MoveTowards(
                rb.position, target,
                chaseSpeed * Time.fixedDeltaTime));
        }
    }
}
