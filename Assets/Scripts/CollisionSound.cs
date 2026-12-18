
using UnityEngine;

public class CollisionSound : MonoBehaviour
{
    public AudioSource crashAudio;

    private float lastCrash = -1f;

    void OnCollisionEnter(Collision collision)
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            crashAudio == null)
            return;

        if (collision.relativeVelocity.magnitude < 2f)
            return;

        Transform hit = collision.collider.transform;

        while (hit != null)
        {
            string name = hit.name.ToLower();

            if (name.StartsWith("building") ||
                name.StartsWith("city building") ||
                name.StartsWith("warehouse") ||
                name.StartsWith("tree trunk") ||
                name.Contains("rock") ||
                name.StartsWith("bench"))
            {
                if (Time.time - lastCrash > 0.3f)
                {
                    crashAudio.PlayOneShot(crashAudio.clip);
                    lastCrash = Time.time;
                }

                return;
            }

            hit = hit.parent;
        }
    }
}
