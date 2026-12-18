using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private bool caught = false;

    void OnCollisionEnter(Collision collision)
    {
        if (caught ||
            GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying)
            return;

        if (collision.gameObject.name == "Police")
        {
            caught = true;

            CollisionSound collisionSound =
                GetComponent<CollisionSound>();

            if (collisionSound != null &&
                collisionSound.crashAudio != null &&
                collisionSound.crashAudio.clip != null)
            {
                GameObject soundObject =
                    new GameObject("PoliceCrashSound");

                AudioSource audio =
                    soundObject.AddComponent<AudioSource>();

                audio.clip = collisionSound.crashAudio.clip;
                audio.volume = collisionSound.crashAudio.volume;
                audio.loop = false;
                audio.playOnAwake = false;
                audio.spatialBlend = 0f;

                DontDestroyOnLoad(soundObject);

                audio.Play();

                Destroy(soundObject, audio.clip.length + 0.1f);
            }

            GameManager.Instance.RestartGame();
        }
    }
}