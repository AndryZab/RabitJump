using System;
using System.Collections.Generic;
using UnityEngine;


public static class EventManager
{

    public static event EventHandler OnRabbitPlayerDead;
    public static void EventRabbitPlayerDead()
    {
        SafeTriggerEvent(OnRabbitPlayerDead);
    }
    private static void SafeTriggerEvent(EventHandler @event, object sender = null)
    {
        if (@event == null)
        {
            return;
        }

        var exceptions = new List<Exception>();
        foreach (var handler in @event.GetInvocationList())
        {
            try
            {
                handler.DynamicInvoke(sender, EventArgs.Empty);
            }
            catch (Exception e)
            {
                exceptions.Add(e);
                Debug.LogException(e);
            }
        }

    }
    private static void SafeTriggerEvent<T>(EventHandler<T> @event, T args, object sender = null)
    {
        if (@event == null)
        {
            return;
        }

        var exceptions = new List<Exception>();
        foreach (var handler in @event.GetInvocationList())
        {
            try
            {
                handler.DynamicInvoke(sender, args);
            }
            catch (Exception e)
            {
                exceptions.Add(e);
                Debug.LogException(e);
            }
        }

    }
}
