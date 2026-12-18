
using UnityEngine;

public class GameplayAudio : MonoBehaviour
{
    private AudioSource sound;

    void Start()
    {
        sound = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.IsPlaying)
        {
            if (!sound.isPlaying)
                sound.Play();
        }
        else
        {
            if (sound.isPlaying)
                sound.Stop();
        }
    }
}
