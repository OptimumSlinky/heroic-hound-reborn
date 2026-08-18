using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CFinalPortal : MonoBehaviour
{
    public GameObject mc_BossArenaSpawnpoint;

    private void Awake()
    {
        mc_BossArenaSpawnpoint = GameObject.FindWithTag("FinalArena");
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only player should trigger travel logic
        if (other.name == "Player")
        {
            // transport player to the final boss encounter
            other.transform.position = mc_BossArenaSpawnpoint.transform.position;
        }
    }
}
