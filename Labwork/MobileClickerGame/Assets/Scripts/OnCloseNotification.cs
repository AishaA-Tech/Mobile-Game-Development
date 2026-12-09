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

        var notification = new AndroidNotification();
        notification.Title = "Come Back!!!";
        notification.Text = "Play one more time and beat your last score";
        notification.SmallIcon = "small_icon";
        notification.LargeIcon = "big_small"
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
