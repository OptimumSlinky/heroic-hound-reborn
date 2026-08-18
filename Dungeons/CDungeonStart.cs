using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*******************************************
 * Filename:            CDungeonStart.cs
 * Date:                -----
 * Mod. Date:           10/04/2021
 * Mod. Initials:       MRHA
 * Author:              Trevor Cook
 * Purpose:             Saves player progress
 ******************************************/
public class CDungeonStart : MonoBehaviour
{
    public CBarrier entranceBarrier;

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player") // Only player should trigger travel logic
        {
            if (entranceBarrier)
            {
                entranceBarrier.SetLocked(true);
                entranceBarrier.SetObjective("");
            }

            CSaveSystem.SaveProgress();
        }
    }
}
