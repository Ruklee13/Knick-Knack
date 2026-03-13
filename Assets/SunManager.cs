using UnityEngine;

public class SunManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public Light sun;
    public float daySpeed = 10f; // How fast the sun rotates
    public GameObject[] nightLights; // We will put your car and street lights in here

    void Update()
    {
        // 1. Slowly rotate the sun around the X axis
        sun.transform.Rotate(Vector3.right * daySpeed * Time.deltaTime);

        // 2. Check if the sun has set
        // If the sun's forward direction is pointing UP (greater than 0), it is under the map!
        bool isNight = sun.transform.forward.y > 0;

        // 3. Turn the night lights on or off
        foreach (GameObject lightObj in nightLights)
        {
            if (lightObj != null && lightObj.activeSelf != isNight)
            {
                lightObj.SetActive(isNight);
            }
        }
    }
}
