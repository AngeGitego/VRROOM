using UnityEngine;
using System;

public class AnalogClock : MonoBehaviour
{
    [Header("Assign your clock hands here")]
    public Transform hourHand;
    public Transform minuteHand;
    public Transform secondHand;

    void Update()
    {
        DateTime now = DateTime.Now;

        float hour = now.Hour % 12;
        float minute = now.Minute;
        float second = now.Second + now.Millisecond / 1000f;

        // Calculate rotation angles
        float hourAngle = (hour + minute / 60f) * 30f;   // 360° / 12h
        float minuteAngle = (minute + second / 60f) * 6f; // 360° / 60m
        float secondAngle = second * 6f;                  // 360° / 60s
        Debug.Log("Time=" + hour + ":" + minute + ":" + second);

        // Apply rotations (negative Z for clockwise rotation)
        if (hourHand) hourHand.localRotation = Quaternion.Euler(hourAngle, 0, 0);
        if (minuteHand) minuteHand.localRotation = Quaternion.Euler(minuteAngle, 0, 0);
        if (secondHand) secondHand.localRotation = Quaternion.Euler(secondAngle, 0, 0);
    }
}