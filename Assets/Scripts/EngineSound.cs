
using UnityEngine;

public class EngineSound : MonoBehaviour
{
    private AudioSource engine;

    void Start()
    {
        engine = GetComponent<AudioSource>();
    }

    void Update()
    {
        float move = Input.GetAxis("Vertical");

        if (Mathf.Abs(move) > 0.1f &&
            GameManager.Instance != null &&
            GameManager.Instance.IsPlaying)
        {
            if (!engine.isPlaying)
                engine.Play();

            engine.pitch = 1f + Mathf.Abs(move) * 0.4f;
        }
        else
        {
            engine.Stop();
        }
    }
}
