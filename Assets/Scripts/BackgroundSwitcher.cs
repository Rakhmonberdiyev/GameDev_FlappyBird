using UnityEngine;

public class BackgroundSwitcher : MonoBehaviour
{
    public GameObject dayBackground;
    public GameObject nightBackground;
    public float switchTime = 5f;

    private float timer;
    private bool isNight = false;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= switchTime)
        {
            isNight = !isNight; // Toggle the boolean
            dayBackground.SetActive(!isNight);
            nightBackground.SetActive(isNight);
            timer = 0; // Reset the clock
        }
    }
}