using UnityEngine;
using TMPro;
using System;

public class Time1 : MonoBehaviour
{
    public TextMeshPro myText;

    [Header("Day/Night System")]
    public GameObject[] neonLights;
    public AudioSource ambientAudioSource;
    public AudioClip dayMusic;
    public AudioClip nightMusic;

    [Header("Developer Debug Tools")]
    public bool useFakeTime = false;
    [Range(0, 23)]
    public int fakeHour = 20; // Defaults to 8 PM (Night)

    private bool isNightCurrently = false;
    private bool firstRun = true; 

    void Update()
    {
        // 1. Get the real Tokyo time
        DateTime Ttime = DateTime.UtcNow.AddHours(9);

        // 2. override the hour if the debug box is checked
        int currentHour = useFakeTime ? fakeHour : Ttime.Hour;

        // 3. Update the text display
        if (useFakeTime)
        {
            myText.text = $"Time (DEBUG):\n{fakeHour}:00:00";
        }
        else
        {
            myText.text = "Time:\n" + Ttime.ToString("HH:mm:ss");
        }

        // 4. Determine if it is night (6 PM to 6 AM)
        bool isNightTime = currentHour >= 18 || currentHour < 6;

        // 5. Flip the switches!
        if (isNightTime && (!isNightCurrently || firstRun))
        {
            isNightCurrently = true;
            firstRun = false;
            ToggleLights(true);
            ChangeMusic(nightMusic);
        }
        else if (!isNightTime && (isNightCurrently || firstRun))
        {
            isNightCurrently = false;
            firstRun = false;
            ToggleLights(false);
            ChangeMusic(dayMusic);
        }
    }

    void ToggleLights(bool turnOn)
    {
        foreach (GameObject light in neonLights)
        {
            if (light != null) light.SetActive(turnOn);
        }
    }

    void ChangeMusic(AudioClip newClip)
    {
        if (ambientAudioSource != null && newClip != null)
        {
            ambientAudioSource.clip = newClip;
            ambientAudioSource.Play();
        }
    }
}