using System;
using UnityEngine;

public class ClockTime : MonoBehaviour
{

    public Transform hourHand;
    public Transform minuteHand;
    public Transform secondHand;

    // Update is called once per frame
    void Update()
    {
        DateTime time = DateTime.Now;

        secondHand.localRotation = Quaternion.Euler(time.Second * 6f, 0f, 0f);
        minuteHand.localRotation = Quaternion.Euler(time.Minute * 6f, 0f, 0f);
        hourHand.localRotation = Quaternion.Euler(time.Hour * 30f + time.Minute * 0.5f, 0f, 0f);
    }
}
