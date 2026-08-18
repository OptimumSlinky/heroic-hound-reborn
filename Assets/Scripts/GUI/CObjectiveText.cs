using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CObjectiveText : MonoBehaviour
{
    [SerializeField]
    public GameObject g_canvasObject;
    public bool g_bObjectiveTextShown; 
    public bool g_ObjectiveSeen;

    private void OnTriggerEnter(Collider other)
    {
        if (g_ObjectiveSeen != true)
        {
            if (other.tag == "Player")
            {
                g_canvasObject.SetActive(true);
                g_bObjectiveTextShown = true;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        StartCoroutine(WaitForSeconds(10));
        g_ObjectiveSeen = true;
        if (other.tag == "Player")
        {
            g_canvasObject.SetActive(false);
            g_bObjectiveTextShown = false;
        }
    }


    /*******************************************
* WaitForSeconds()      Waits x amount of seconds before fading the text
*                  
*                 
* ins:
*                  Float
* 
* Mod date:        11/16/2021
* Mod initials:    ARV
*******************************************/
    private IEnumerator WaitForSeconds(float mnumofSeconds)
    {
        yield return new WaitForSecondsRealtime(mnumofSeconds);
        
    }

}
