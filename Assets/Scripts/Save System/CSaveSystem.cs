/*******************************************
 * Filename:            CPlayerState.cs
 * Date:                09/15/2021
 * Mod. Date:           10/12/2021
 * Mod. Initials:       TCC
 * Author:              Trevor Cook
 * Purpose:             Class for storing player's data for save/load function
 ******************************************/
using System.IO;
using UnityEngine;

public static class CSaveSystem
{
    public static void SaveProgress()
    {
        CPlayerState playerData = new CPlayerState();
        string saveJSON = JsonUtility.ToJson(playerData);
        string path = Application.persistentDataPath + "/save.txt";
        File.WriteAllText(path, saveJSON);
        Debug.Log("Player data saved.");        
    }

    public static void LoadSave()
    {
        string filepath = Application.persistentDataPath + "/save.txt";
        if (File.Exists(filepath))
        {
            string saveFile = File.ReadAllText(filepath);
            CPlayerState savedState = JsonUtility.FromJson<CPlayerState>(saveFile);

            CPlayerManager.instance.player.transform.position = savedState.mt_PlayerPosition;
            GameObject.FindGameObjectWithTag("Player").GetComponent<CHealth>().m_fCurrentHealth = savedState.mf_Health;
            GameObject.FindGameObjectWithTag("Player").GetComponent<CHealth>().UpdateHealthBar();
            CPlayerInventory.instance.m_Items.Clear(); // Clear player inventory to avoid duplicate items

            for (int i = 0; i < savedState.mi_PlayerInventory; i++)
            {
                CItem mc_Bag = (CItem)Resources.Load("Bag of Goodies");
                CPlayerInventory.instance.AddItem(mc_Bag);
            }

            if (savedState.mi_QuestItems == 1)
            {
                // Add Red Crystal
                CItem mc_RedCrys = (CItem)Resources.Load("Red Crystal");
                CPlayerInventory.instance.AddItem(mc_RedCrys);
            }

            if (savedState.mi_QuestItems == 2)
            {
                // Add both
                CItem mc_RedCrys = (CItem)Resources.Load("Red Crystal");
                CPlayerInventory.instance.AddItem(mc_RedCrys);

                
                CItem mc_BlueCrys = (CItem)Resources.Load("Blue Crystal");
                CPlayerInventory.instance.AddItem(mc_BlueCrys);
            }

            Debug.Log("Player data loaded.");
        }

        else
        {
            Debug.LogError("Checkpoint save file not found in" + filepath);
            
        }
    }
}
