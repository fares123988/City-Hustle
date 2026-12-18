
using UnityEngine;

public class PoliceLights : MonoBehaviour
{
    public GameObject redLight;
    public GameObject blueLight;

    void Update()
    {
        bool flash = Mathf.FloorToInt(Time.time * 4) % 2 == 0;

        redLight.SetActive(flash);
        blueLight.SetActive(!flash);
    }
}
