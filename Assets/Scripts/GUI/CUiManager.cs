using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.Audio;


/*******************************************
 * Filename:            CUiManager.cs
 * Date:                08/13/2021
 * Mod. Date:           10/04/2021
 * Mod. Initials:       ARV
 * Author:              Angel Rivera-Velez
 * Purpose:             This controls the managment of the UI and menu(s)
 ******************************************/


public class CUiManager : MonoBehaviour
{

    /***************************************
       * g_menu:                This is the gameobject that will hold the menu 
       * g_submenu:             This is the gameobject that will hold the sub menu
       * g_optionmenu:          This is the gameobject that will hold the option menu
       * g_HUD:                 This is the gameobject that will hold the HUD
       * g_bisHidden:           This is the bool that will tell whether the menu is hidden or not
       * g_bisSubHidden:        This is the bool that will tell whether the sub menu is hidden or not
       * g_bHUDisHidden:        This is the bool that will tell whether the HUD is hidden or not
       * g_bEnemyUIisHidden:    This is the bool that will tell whether the Enemy UI is hidden or not
       * g_bCreditsIsHidden:    This is the bool that will tell whether the Credits scene is hidden or not
       * g_bHowToPlayIsHidden:  This is the bool that will tell whether the How To Play scene is hidden or not
       * g_cPlayerInput:        This is a reference for the player input to affect the input maps
       * g_cAudioMixer:         This is a reference for the audio mixer
       * g_cpaused:             This is a reference for a snapshot of the audio mixer when the game should be paused
       * g_cunpaused:           This is a reference for a snapshot of the audio mixer when the game should be unpaused

    **************************************/
    public static CUiManager instance;
    public GameObject g_menu;
    public GameObject g_submenu;
    public GameObject g_optionmenu;
    public GameObject g_HUD;

    public bool g_bisHidden = true;
    public bool g_bisSubHidden = true;
    public bool g_bisOptionsHidden = true;
    public bool g_bHUDisHidden = false;
    public bool g_bEnemyUIisHidden = false;
    public bool g_bCreditsIsHidden = true;
    public bool g_bHowToPlayIsHidden = true;

    public PlayerInput g_cPlayerInput;
    public AudioMixer g_cAudioMixer;
    public AudioMixerSnapshot g_cpaused;
    public AudioMixerSnapshot g_cunpaused;

    /*******************************************
    * Awake()          Function that covers actions once the uimanager is created
    *                 
    * ins:
    *                  Void
    * 
    * Mod date:        09/01/2021
    * Mod initials:    ARV
    *******************************************/
    void Awake()
    {
        instance = this;
        CGameManager.g_OnGameStateChanged += CGameManager_g_OnGameStateChanged;
        g_cPlayerInput = FindObjectOfType<PlayerInput>();
    }


    /*******************************************
    * OnDestroy()          Function that covers actions once the ui manager is destroyed
    *                 
    * ins:
    *                  Void
    * 
    * Mod date:        08/26/2021
    * Mod initials:    ARV
    *******************************************/
    void OnDestroy()
    {
        CGameManager.g_OnGameStateChanged -= CGameManager_g_OnGameStateChanged;
    }
    /*******************************************
    * CGameManager_g_OnGameStateChanged()          Handles the different gamestates that come from the game manager
    *                 
    * ins:
    *                  Gamestate eState
    * 
    * Mod date:        08/26/2021
    * Mod initials:    ARV
    *******************************************/
    private void CGameManager_g_OnGameStateChanged(CGameManager.GameState eState)
    {
        if (eState == CGameManager.GameState.StartGame)
        {
            StartGame();
        }
        if (eState == CGameManager.GameState.StartLevel)
        {
            TestStart();
        }
        if (eState == CGameManager.GameState.WinLevel)
        {
            Win();
        }
        if (eState == CGameManager.GameState.LoseLevel)
        {
            Lose();
        }
        if (eState == CGameManager.GameState.LoseGame)
        {
            Lose();
        }
        CGameManager.mGameManagerInstance.UpdateGameState(eState);
    }




    /*******************************************
     * StartGame()      Starts the player at the game opening screen
     *               
     * 
     * ins:
     *                  None
     * 
     * Mod date:        09/27/2021
     * Mod initials:    TCC
    *******************************************/
    public void StartGame()
    {
        CAudioManager.cAudioManagerInstance.Play("MenuDefaultButton");
        SceneManager.LoadScene("Game Menu");
        g_menu.SetActive(true);
        g_bisHidden = true;
    }


    /*******************************************
     * OptionsToggle()      Toggles the options menu
     *               
     * 
     * ins:
     *                  InputAction.CallbackContext
     * 
     * Mod date:        09/27/2021
     * Mod initials:    TCC
    *******************************************/
    public void OptionsToggle()
    {
        if (g_bisOptionsHidden == true)
        {
            g_submenu.SetActive(false);
            g_bisSubHidden = true;
            g_optionmenu.SetActive(true);
            g_bisOptionsHidden = false;
        }
        else
        {
            g_submenu.SetActive(true);
            g_bisSubHidden = false;
            g_optionmenu.SetActive(false);
            g_bisOptionsHidden = true;
        }
        CAudioManager.cAudioManagerInstance.Play("OptionsToggle");
    }



    /*******************************************
     * HUDToggle()      Toggles the HUD 
     *               
     * 
     * ins:
     *                  Bool
     * 
     * Mod date:        09/27/2021
     * Mod initials:    TCC
    *******************************************/
    public void HUDToggle(bool m_HUDVisualValue)
    {
        g_HUD.SetActive(m_HUDVisualValue);
        g_bHUDisHidden = !m_HUDVisualValue;
        CAudioManager.cAudioManagerInstance.Play("MenuDefaultButton");
    }



  /*******************************************
   * EnemyUIToggle()      Toggles the enemy UI
   *               
   * 
   * ins:
   *                  None
   * 
   * Mod date:        09/27/2021
   * Mod initials:    TCC
  *******************************************/
    public void EnemyUIToggle(bool m_HUDVisualValue)
    {
        g_HUD.SetActive(m_HUDVisualValue);
        g_bHUDisHidden = !m_HUDVisualValue;
        CAudioManager.cAudioManagerInstance.Play("MenuDefaultButton");
    }


    /*******************************************
     * TestStart()      Starts the player on the first stage of the game
     *                  whether it be the first level or the hub.
     * 
     * ins:
     *                  None
     * 
     * Mod date:        09/27/2021
     * Mod initials:    TCC
    *******************************************/
    public void TestStart()
    {
        CAudioManager.cAudioManagerInstance.Play("MenuDefaultButton");
        SceneManager.LoadScene("HubScene");
        g_menu.SetActive(false);
        g_bisHidden = true;
        Time.timeScale = 1f;
    }

    /*******************************************
     * Restart()      Restarts the level of the scene the character is in
     * 
     * ins:
     *                  None
     * 
     * Mod date:        09/27/2021
     * Mod initials:    TCC
    *******************************************/
    public void Restart()
    {
        CAudioManager.cAudioManagerInstance.Play("MenuDefaultButton");
        Scene mCurrentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(mCurrentScene.buildIndex);
        g_menu.SetActive(false);
        g_bisHidden = true;
        Time.timeScale = 1f;
    }






    /*******************************************
   * TestQuit()           Closes the application while having a case in the event of it
   *                  being in the Unity Editor or running alone in a release version
   *                 
   * ins:
   *                  Void
   * 
   * Mod date:        09/27/2021
   * Mod initials:    TCC
  *******************************************/
    public void TestQuit()
    {
        CAudioManager.cAudioManagerInstance.Play("MenuDefaultButton");
        Debug.Log("The Quit button has been pressed");
        //this only works on certain occasions but i'll see if it works right now - this should now work -- ok good it does thank the lord
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    /*******************************************
   * menuToggle()           Toggles the menu based on if it is hidden or not and changes
   *                  it to be the other.
   * 
   * ins:
   *                  InputAction.CallbackContect context
   * 
   * Mod date:        09/27/2021
   * Mod initials:    TCC
  *******************************************/
    public void menuToggle(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (g_bisHidden == true)
            {
                g_menu.SetActive(true);
                g_bisHidden = false;
                g_cPlayerInput.actions.FindActionMap("Player").Disable();
                g_cPlayerInput.actions.FindActionMap("UI").Enable();
                CAudioManager.cAudioManagerInstance.Play("MenuOpen");
                g_cpaused.TransitionTo(.01f);
                Time.timeScale = 0.1f;
            }
            else
            {
                g_menu.SetActive(false);
                g_bisHidden = true;
                g_cPlayerInput.actions.FindActionMap("Player").Enable();
                g_cPlayerInput.actions.FindActionMap("UI").Disable();
                CAudioManager.cAudioManagerInstance.Play("MenuClose");
                g_cunpaused.TransitionTo(.01f);
                Time.timeScale = 1f;
            }
        }
    }

    /*******************************************
* menuToggle()     Toggles the menu based on if it is hidden or not and changes
*                  it to be the other. (Should be used for the resume button)
* 
* ins:
*                  None
* 
* Mod date:        09/27/2021
* Mod initials:    TCC
*******************************************/
    public void menuToggle()
    {
        if (g_bisHidden == true)
        {
            g_menu.SetActive(true);
            g_bisHidden = false;

            g_cPlayerInput.actions.FindActionMap("Player").Disable();
            g_cPlayerInput.actions.FindActionMap("UI").Enable();
            CAudioManager.cAudioManagerInstance.Play("MenuOpen");
            g_cpaused.TransitionTo(.01f);
            Time.timeScale = 0.001f;
        }
        else
        {
            g_menu.SetActive(false);
            g_bisHidden = true;
            g_cPlayerInput.actions.FindActionMap("Player").Enable();
            g_cPlayerInput.actions.FindActionMap("UI").Disable();
            CAudioManager.cAudioManagerInstance.Play("MenuClose");
            g_cunpaused.TransitionTo(.01f);
            Time.timeScale = 1f;
        }
    }


    /*******************************************
    * Credits()             Opens up the credit scene in the backgound and then switches it with the current scene  
    *                     
    * 
    * ins:
    *                  None
    * 
    * Mod date:        09/27/2021
    * Mod initials:    TCC
    *******************************************/
    public void Credits()
    {

        if (g_bCreditsIsHidden == true)
        {

            //g_bCreditsIsHidden = false;
            CAudioManager.cAudioManagerInstance.Play("MenuOpen");
            StartCoroutine(LoadYourAsyncScene("Credits"));
        }
        else
        {

            //g_bCreditsIsHidden = true;
            CAudioManager.cAudioManagerInstance.Play("MenuClose");
            StartCoroutine(UnloadYourAsyncScene("Credits"));
        }
    }

    /*******************************************
    * LoadYourAsyncScene()      Loads in the scene that is passed in from the parameter in the background and then switches to the scene          
    *                     
    * 
    * ins:
    *                  String
    * 
    * Mod date:        09/11/2021
    * Mod initials:    ARV
    *******************************************/
    IEnumerator LoadYourAsyncScene(string mScenename)
    {
        AsyncOperation masyncLoad = SceneManager.LoadSceneAsync(mScenename, LoadSceneMode.Additive);

        while (!masyncLoad.isDone)
        {
            yield return null;
        }
    }

    /*******************************************
    * UnloadYourAsyncScene()      Unloads the scene that is passed in from the parameter in the background. 
    *                             You need to have scene already loaded for it to switch to or it will throw an error      
    *                     
    * 
    * ins:
    *                  String
    * 
    * Mod date:        09/11/2021
    * Mod initials:    ARV
    *******************************************/
    IEnumerator UnloadYourAsyncScene(string mScenename)
    {
        AsyncOperation masyncLoad = SceneManager.UnloadSceneAsync(mScenename, UnloadSceneOptions.None);

        while (!masyncLoad.isDone)
        {
            yield return null;
        }
    }



    /*******************************************
    * HowToPlay()         Opens up the Howtoplay scene in the backgound and then switches it with the current scene  
    *                     
    * 
    * ins:
    *                  None
    * 
    * Mod date:        09/27/2021
    * Mod initials:    TCC
    *******************************************/
    public void HowToPlay()
    {

        if (g_bHowToPlayIsHidden == true)
        {

            //g_bHowToPlayIsHidden = false;
            CAudioManager.cAudioManagerInstance.Play("MenuOpen");
            StartCoroutine(LoadYourAsyncScene("How To Play"));
        }
        else
        {

            //g_bHowToPlayIsHidden = true;
            CAudioManager.cAudioManagerInstance.Play("MenuClose");
            StartCoroutine(UnloadYourAsyncScene("How To Play"));
        }
    }

    /*******************************************
    * Lose()           Loads the losing scene
    *                  
    *                 
    * ins:
    *                  Void
    * 
    * Mod date:        09/09/2021
    * Mod initials:    ARV
    *******************************************/
    public void Lose()
    {
        StartCoroutine(WaitForSceneLoad(5, "Losing Scene"));
    }

    /*******************************************
* WaitForSceneLoad()      Waits x amount of seconds before loading in the passed in scene
*                  
*                 
* ins:
*                  Float,String
* 
* Mod date:        09/09/2021
* Mod initials:    ARV
*******************************************/
    private IEnumerator WaitForSceneLoad(float mnumofSeconds, string msceneName)
    {
        yield return new WaitForSeconds(mnumofSeconds);
        SceneManager.LoadScene(msceneName);
    }

    /*******************************************
* Win()           Loads the game winning scene
*                  
*                 
* ins:
*                  Void
* 
* Mod date:        09/10/2021
* Mod initials:    ARV
*******************************************/
    public void Win()
    {
        StartCoroutine(WaitForSceneLoad(5, "End Game Scene"));
    }

    /*******************************************
    * SaveGame()       Saves the player's game at that moment in time 
    * 
    * Date:            10/12/2021
    * Mod date:        10/12/2021
    * Mod initials:    TCC
   *******************************************/
    public void SaveGame()
    {
        CSaveSystem.SaveProgress();
    }

    /*******************************************
    * LoadGame()       Loads the player's saved game from the directory 
    * 
    * Date:            10/12/2021
    * Mod date:        10/12/2021
    * Mod initials:    TCC
   *******************************************/
    public void LoadGame()
    {
        CSaveSystem.LoadSave();
    }

}
