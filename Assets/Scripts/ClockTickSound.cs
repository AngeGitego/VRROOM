using UnityEngine;

public class ClockTickSound : MonoBehaviour
{
    public AudioSource tickAudioSource;

    private int lastSecond = -1;

    void Update()
    {
        int currentSecond = System.DateTime.Now.Second;
        if (currentSecond != lastSecond)
        {
            tickAudioSource.Play();
            lastSecond = currentSecond;
        }
    }
}
