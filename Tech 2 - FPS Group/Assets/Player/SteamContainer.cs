using System;
using UnityEngine;

public class SteamContainer : MonoBehaviour
{
    [SerializeField] public float maxSteam;

    [NonSerialized] public float steamAmount;

    void Start()
    {
        steamAmount = maxSteam;
    }

    void Update()
    {
        steamAmount -= Time.deltaTime;
    }
}
