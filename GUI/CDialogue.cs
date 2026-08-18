using System.Collections;
using System.Collections.Generic;
using UnityEngine;




[System.Serializable]
public class CDialogue
{
    public bool g_bhasobjective;
    public bool g_bobjectivereached;
    public string g_szname;
    public bool g_bkillingObjective;
    public int g_nKillsleft;
    public bool g_bgatheringObjective;
    public bool g_btalkingObjective;
    public bool g_bconversationHad;

    [TextArea(3,10)]
    public string[] g_szsentences;
}
