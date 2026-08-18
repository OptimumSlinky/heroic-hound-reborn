using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/***************************************
* Filename:            CBillboard.cs
* Date:                08/19/2021
* Mod. Date:           08/19/2021
* Mod. Initials:       ARV
* Author:              Angel Rivera-Velez
* Purpose:             This script is used to give a billboarding effect
*                       on anything
***************************************/


public class CBillboard : MonoBehaviour
{
    /***************************************
   * g_camera:     Reference to the camera that will be billboarded to
   **************************************/
    public Transform g_camera;

    /*******************************************
     * LateUpdate()          Updates late after camera has done things and such
     * 
     * Mod date:        09/1/2021
     * Mod initials:    MRHA
    *******************************************/
    private void Start()
    {
        g_camera = Camera.main.transform;
    }

    void LateUpdate()
    {
        transform.LookAt(transform.position + g_camera.forward);
    }
}
