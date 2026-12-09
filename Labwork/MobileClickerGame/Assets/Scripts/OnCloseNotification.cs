using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Notifications.Android;

public class OnCloseNotification : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // A new channel for notifs
        var channel = new AndroidNotificationChannel()
        {
            Id = "channel_id",
            Name = "Default Channel",
            Importance = Importance.Default,
            Description = "Generic notification"

        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel); ;

    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            AndroidNotification notification = new AndroidNotification()
            {
                Title = "Come Back!!!",
                Text = "Play one more time and beat your last score",
                SmallIcon = "small_icon",
                LargeIcon = "big_small",
                FireTime = System.DateTime.Now.AddSeconds(1), // Timed notif

            };

            // Send notification
            int identifier = AndroidNotificationCenter.SendNotification(notification, "channel_id");
        }

    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
