using System;
using System.Collections.Generic;
using UnityEngine;

public class SteamDetector : MonoBehaviour
{
    [SerializeField] float steamThreshold = 20;

    List<SteamContainer> steamContainers = new List<SteamContainer>();

    protected bool triggered = false;
    public Action<SteamContainer> Detected;


    private void Update()
    {
        if (triggered) return;

        foreach (SteamContainer container in steamContainers)
        {
            if (container.steamAmount >= steamThreshold)
            {
                triggered = true;
                SteamDetected(container);
                Detected.Invoke(container);
                return;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        SteamContainer steam;
        if (TryGetSteam(other, out steam) && !steamContainers.Contains(steam))
        {
            steamContainers.Add(steam);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (triggered) return;
        
        SteamContainer steam;
        if (TryGetSteam(other, out steam) && steamContainers.Contains(steam))
        {
            steamContainers.Remove(steam);
        }
    }

    bool TryGetSteam(Collider other, out SteamContainer steam)
    {
        if (other.attachedRigidbody != null)
        {
            if (other.attachedRigidbody.TryGetComponent<SteamContainer>(out steam))
            {
                return true;
            }
        }

        steam = null;
        return false;        
    }

    protected virtual void SteamDetected(SteamContainer steam)
    {

    }
}
