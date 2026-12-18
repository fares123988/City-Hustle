using UnityEngine;
using System.Collections.Generic;

public class TrafficLightCycle : MonoBehaviour
{
    private class SignalHead
    {
        public Renderer[] lamps;
        public bool firstDirection;
    }

    private List<SignalHead> signals =
        new List<SignalHead>();

    private Material[] activeMaterials =
        new Material[3];

    private Material[] inactiveMaterials =
        new Material[3];

    private float timer;
    private int lastPhase = -1;

    void Start()
    {
        foreach (Transform fixture in transform)
        {
            AddSignal(fixture.Find("Red Signal"), true);
            AddSignal(fixture.Find("Green Signal"), false);
        }

        if (signals.Count == 0)
        {
            Debug.LogWarning("No traffic lights found.");
            return;
        }

        Material source =
            signals[0].lamps[0].sharedMaterial;

        activeMaterials[0] = CreateMaterial(
            source, "#FF3030", true);

        activeMaterials[1] = CreateMaterial(
            source, "#FFD52A", true);

        activeMaterials[2] = CreateMaterial(
            source, "#20E850", true);

        inactiveMaterials[0] = CreateMaterial(
            source, "#592020", false);

        inactiveMaterials[1] = CreateMaterial(
            source, "#66521C", false);

        inactiveMaterials[2] = CreateMaterial(
            source, "#19482A", false);

        ApplyPhase(0);
    }

    void Update()
    {
        if (signals.Count == 0)
            return;

        timer += Time.deltaTime;

        float cycle = timer % 18f;

        int phase;

        if (cycle < 6f)
            phase = 0;
        else if (cycle < 8f)
            phase = 1;
        else if (cycle < 9f)
            phase = 2;
        else if (cycle < 15f)
            phase = 3;
        else if (cycle < 17f)
            phase = 4;
        else
            phase = 5;

        if (phase != lastPhase)
            ApplyPhase(phase);
    }

    void AddSignal(Transform head, bool first)
    {
        if (head == null)
            return;

        Transform red = head.Find("Red Light");
        Transform yellow = head.Find("Yellow Light");
        Transform green = head.Find("Green Light");

        if (red == null || yellow == null || green == null)
            return;

        SignalHead signal = new SignalHead();

        signal.lamps = new Renderer[]
        {
            red.GetComponent<Renderer>(),
            yellow.GetComponent<Renderer>(),
            green.GetComponent<Renderer>()
        };

        if (signal.lamps[0] == null ||
            signal.lamps[1] == null ||
            signal.lamps[2] == null)
            return;

        signal.firstDirection = first;

        signals.Add(signal);
    }

    void ApplyPhase(int phase)
    {
        lastPhase = phase;

        int firstColor = 0;
        int secondColor = 0;

        if (phase == 0)
            secondColor = 2;
        else if (phase == 1)
            secondColor = 1;
        else if (phase == 3)
            firstColor = 2;
        else if (phase == 4)
            firstColor = 1;

        foreach (SignalHead signal in signals)
        {
            int activeColor = signal.firstDirection
                ? firstColor : secondColor;

            for (int i = 0; i < 3; i++)
            {
                signal.lamps[i].sharedMaterial =
                    i == activeColor
                    ? activeMaterials[i]
                    : inactiveMaterials[i];
            }
        }
    }

    Material CreateMaterial(
        Material source, string hex, bool glowing)
    {
        Material material = new Material(source);

        Color color;
        ColorUtility.TryParseHtmlString(hex, out color);

        material.color = color;

        if (glowing)
        {
            material.EnableKeyword("_EMISSION");

            material.SetColor(
                "_EmissionColor", color * 2f);
        }
        else
        {
            material.DisableKeyword("_EMISSION");
        }

        return material;
    }

    void OnDestroy()
    {
        foreach (Material material in activeMaterials)
        {
            if (material != null)
                Destroy(material);
        }

        foreach (Material material in inactiveMaterials)
        {
            if (material != null)
                Destroy(material);
        }
    }
}