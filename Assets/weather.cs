using UnityEngine;
using TMPro;
using UnityEngine.Networking;
using System.Collections; 

public class weather : MonoBehaviour
{
    public TextMeshPro myText;
    public string key = "b94a7f319795c34b8534bf2a2b3386b4";

    [System.Serializable]
    public class WeatherData { public MainData main; }

    [System.Serializable]
    public class MainData { public float temp; }

    void Start()
    {
        // This tells it to run UpdateWeather once at the start, then every 600 seconds
        InvokeRepeating("UpdateWeather", 0f, 600f);
    }

    // Changed from Update() to UpdateWeather() so it doesn't run every frame!
    void UpdateWeather()
    {
        StartCoroutine(GetWeather());
    }

    IEnumerator GetWeather() 
    {
        string url = $"https://api.openweathermap.org/data/2.5/weather?q=Tokyo&appid={key}&units=metric";

        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success) 
            {
                WeatherData data = JsonUtility.FromJson<WeatherData>(webRequest.downloadHandler.text);
                myText.text = $"Weather:\n{data.main.temp}°C"; 
            }
            else
            {
                myText.text = "error";
            }
        }
    }
}