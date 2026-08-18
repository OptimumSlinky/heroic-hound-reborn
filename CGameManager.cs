using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*******************************************
 * Filename:            CGameManager.cs
 * Date:                08/26/2021
 * Mod. Date:           08/26/2021
 * Mod. Initials:       ARV
 * Author:              Angel Rivera-Velez
 * Purpose:             This manages the game states 
 ******************************************/

public class CGameManager : MonoBehaviour
{
    /***************************************
  * mGameManagerInstance:               An array of audiosources to be held and used
  * eState:                             A reference to the game state that is currently happening.
  * g_OnGameStateChange:                An action that handles the changing of games states
  *                        

  **************************************/
    public static CGameManager mGameManagerInstance;
    public GameState eState;
    public static event Action<GameState> g_OnGameStateChanged;
    public static int mi_QuestItem;

/*******************************************
* Awake()          Function that covers actions once the game manager is created
*                 
* ins:
*                  Void
* 
* Mod date:        08/26/2021
* Mod initials:    ARV
*******************************************/
    void Awake()
    {
        mGameManagerInstance = this;   
    }

    /*******************************************
* Start()          Function that covers actions after awake
*                 
* ins:
*                  Void
* 
* Mod date:        08/26/2021
* Mod initials:    ARV
*******************************************/
    void Start()
    {
        UpdateGameState(GameState.StartLevel);
    }


/*******************************************
* UpdateGameState()          handles the case statements of each of the gamestates and updates them
*                 
* ins:
*                  GameState eNewState
* 
* Mod date:        08/26/2021
* Mod initials:    ARV
*******************************************/
    public void UpdateGameState(GameState eNewState)
    {
        eState = eNewState;
        switch (eNewState)
        {
            case GameState.StartGame:
                break;
            case GameState.StartLevel:
                HandleStartLevel();
                break;
            case GameState.Decide:
                HandleDecide();
                break;
            case GameState.WinLevel:
                break;
            case GameState.LoseLevel:
                break;
            case GameState.WinGame:
                break;
            case GameState.LoseGame:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(eNewState), eNewState, "This is not a valid game state.");
        }
        g_OnGameStateChanged?.Invoke(eNewState);
    }

/*******************************************
* HandleStartLevel()          Function that covers the start level game state
*                 
* ins:
*                  Void
* 
* Mod date:        08/26/2021
* Mod initials:    ARV
*******************************************/
    private void HandleStartLevel()
    {
        UpdateGameState(GameState.Decide);
    }
    /*******************************************
    * HandleDecide()          Function that checks to see if either the player or all the enemies have been killed
    *                         and changes the gamestate accordingly
    *                 
    * ins:
    *                  Void
    * 
    * Mod date:        08/26/2021
    * Mod initials:    ARV
    *******************************************/
    private void HandleDecide()
    {
      Transform  m_cPlayer = CPlayerManager.instance.player.transform;
        CEnemyController[] enemies = new CEnemyController[5];
        enemies = FindObjectsOfType<CEnemyController>();
        
        if (!m_cPlayer.GetComponent<CPlayerController>().m_bIsAlive)
        {
            UpdateGameState(GameState.LoseLevel);
        } else
        {
            int nNumOfAlive = enemies.Length;
            for (int i = 0; i < enemies.Length; i++) {
                if (!enemies[i].m_bIsAlive)
                {
                    nNumOfAlive--;
                }
            }
            if (nNumOfAlive == 0)
            {
                UpdateGameState(GameState.WinLevel);
            }
        }

    }

    /*******************************************
  * GameState()          Enum that holds all the different possible gamestates
 
  *******************************************/
    public enum GameState
    {
        StartGame,
        StartLevel,
        Decide,
        WinLevel,//for now this will take us to the different screens but right now it will just take us to the win/lose game screens
        LoseLevel,
        WinGame,//these will be handled like in the boss rooms and such when we get there
        LoseGame
    }



}
