using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/*****************************************************
 * Filename:            CCameraTrack.cs
 * Date:                08/13/2021
 * Mod. Date:           09/19/2021
 * Mod. Initials:       TCC
 * Author:              Matthew Hoekstra-Abel
 * Purpose:             Add to a camera  to track 
 *                      a game object [m_cTarget]
*****************************************************/
public class CCameraTrack : MonoBehaviour
{
    /*****************************************************
    * m_cCamera:            Camera instance
    * m_cTarget:            The target to focus upon
    * m_tCameraOffset:      The camera's default position in reference to the target
    * 
    * m_fTurnSpeed:         Multiplier for camera rotation around player
    * m_fCurrentRotation:   Current rotation of the camera around the player on the y-axis
    * 
    * m_bCameraTurningLeft: Boolean for smooth camera rotation to the left
    * m_bCameraTurningRight: Boolean for smooth camera rotation to the right
    *****************************************************/

    public Transform m_cCamera;
    public GameObject m_cTarget;
    public Vector3 m_tCameraOffset = new Vector3( 40, 10, -40 );

    public float m_fTurnSpeed;
    public float m_fCurrentRotation;

    private bool m_bCameraTurningLeft = false;
    private bool m_bCameraTurningRight = false;

    /***************************************
     * TurnCameraLeft():    Allows the player to rotate the camera view towards the left
     *                 
     *                  
     * Date:            09/19/2021
     * Mod date:        10/05/2021
     * Mod initials:    TCC
    **************************************/
    public void TurnCameraLeft(InputAction.CallbackContext cValue)
    {
        if (cValue.started)
        {
            m_bCameraTurningLeft = true;
        }

        if (cValue.canceled)
        {
            m_bCameraTurningLeft = false;
        }
    }

    /***************************************
     * TurnCameraRight():    Allows the player to rotate the camera view towards the right
     *                 
     *                  
     * Date:            09/19/2021
     * Mod date:        10/05/2021
     * Mod initials:    TCC
    **************************************/
    public void TurnCameraRight(InputAction.CallbackContext cValue)
    {
        if (cValue.started)
        {
            m_bCameraTurningRight = true;
        }

        if (cValue.canceled)
        {
            m_bCameraTurningRight = false;
        }
    }
        
    private void Start()
    {
        m_cCamera.position = m_cTarget.transform.position + m_tCameraOffset;
    }

    private void Update()
    {
        m_cCamera.position = m_cTarget.transform.position + m_tCameraOffset;
        m_cCamera.LookAt(m_cTarget.transform.position);
        
        if (m_bCameraTurningLeft)
        {
            m_fCurrentRotation -= m_fTurnSpeed * Time.deltaTime;
        }

        else if (m_bCameraTurningRight)
        {
            m_fCurrentRotation += m_fTurnSpeed * Time.deltaTime;
        }

        m_cCamera.RotateAround(m_cTarget.transform.position, Vector3.up, m_fCurrentRotation);
    }
   
}
