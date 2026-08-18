/*******************************************
 * Filename:            CPlayerManager.cs
 * Date:                08/15/2021
 * Mod. Date:           08/15/2021
 * Mod. Initials:       TCC
 * Author:              Trevor Cook
 * Purpose:             Manages the player instance and reference for enemy AI logic
 ******************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*******************************************
 * instance:            The specific player instance in-game
 * player:              A GameObject reference to the player for Unity editor use
 ******************************************/
public class CPlayerManager : MonoBehaviour
{
    #region Singleton

    public static CPlayerManager instance;

    private void Awake()
    {
        instance = this;
    }

    #endregion

    public GameObject player;
}
