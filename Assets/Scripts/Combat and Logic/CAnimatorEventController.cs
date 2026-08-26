using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
/***************************************
* Filename:            CAnimatorEventController.cs
* Date:                08/19/2021
* Mod. Date:           11/22/2021
* Mod. Initials:       MRHA
* Author:              Matthew Hoekstra-Abel
* Purpose:             This script is used to enable and disable a weapon hitbox by communicating with the animator
***************************************/

public class CAnimatorEventController : MonoBehaviour
{

    /***************************************
    * m_cWeapon:        This is a reference to the weapon's script.
    * m_cObject:        This is a reference to the animated object.
    * mc_Boss:          This is a reference to the animated object.
    ***************************************/
    public CWeapon m_cWeapon;
    public GameObject m_cEnemy;
    public GameObject mc_Boss;

    // Projectile stuff
    public Transform mc_ProjectilePoint;
    public GameObject mt_ProjectilePrefab;


    /*******************************************
     * AttackStart:     Tells m_cWeapon an attack is starting
     * 
     * Mod date:        11/01/2021
     * Mod initials:    TCC
    *******************************************/
    public void AttackStart()
    {
        m_cWeapon.ToggleWeaponHitbox(true);
        if (m_cEnemy)
        {
            //m_cEnemy.PlayAttackSound();
        }
    }
    /*******************************************
     * AttackEnd:       Tells m_cWeapon the attack has ended
     * 
     * Mod date:        08/19/2021
     * Mod initials:    MRHA
    *******************************************/
    public void AttackEnd()
    {
        m_cWeapon.ToggleWeaponHitbox(false);
    }
    /*******************************************
     * PlayerEndAction  Toggles CPlayerController's m_bPerformingAction variable
     * 
     * Mod date:        08/19/2021
     * Mod initials:    MRHA
    *******************************************/
    public void PlayerEndAction()
    {
        CPlayerController.instance.m_bPerformingAction = false;
    }
    /*******************************************
     * PlayerDeductStamina      Reduces player's stamina by a 
     *                          value set in the animation event
     * 
     * Mod date:        11/19/2021
     * Mod initials:    MRHA
    *******************************************/
    public void PlayerDeductStamina(float fValue)
    {
        CPlayerController.instance.ModifyStamina(-fValue);
    }
    /*******************************************
     * PlayerLunge      Shoot the player forward
     * 
     * Mod date:        11/26/2021
     * Mod initials:    MRHA
    *******************************************/
    public void PlayerLunge()
    {
        CPlayerController.instance.Lunge();
    }

    /*******************************************
     * DisableNavMesh:  Stops movement of this object's parent
     * 
     * Mod date:        11/01/2021
     * Mod initials:    TCC
    *******************************************/
    public void DisableNavMesh()
    {
        if (mc_Boss != null)
        {
            mc_Boss.GetComponent<CEnemyStateManager>().mc_CurrentState.mb_IsAttacking = true;
            mc_Boss.GetComponent<NavMeshAgent>().isStopped = true;
        }

        else if (m_cEnemy != null)
        {
            //m_cEnemy.GetComponent<CEnemyStateManager>().mc_CurrentState.mb_IsAttacking = true;
            m_cEnemy.GetComponent<NavMeshAgent>().isStopped = true;
        }
    }

    /*******************************************
     * DisableNavMesh:  Resumes movement of this object's parent
     * 
     * Mod date:        11/01/2021
     * Mod initials:    TCC
    *******************************************/
    public void EnableNavMesh()
    {
        if (mc_Boss != null)
        {
            mc_Boss.GetComponent<CEnemyStateManager>().mc_CurrentState.mb_IsAttacking = false;
            mc_Boss.GetComponent<NavMeshAgent>().isStopped = false;
        }

        else if (m_cEnemy != null)
        {
            m_cEnemy.GetComponent<CEnemyController>().m_bIsAttacking = false;
            m_cEnemy.GetComponent<NavMeshAgent>().isStopped = false;
        }
    }

    public void DeathFinished()
    {
        m_cEnemy.GetComponent<CController>().m_bIsAlive = false;
        // m_cEnemy.GetComponent<CEnemyStateManager>().mc_CurrentState.mb_IsAlive = false;
    }

    public void ProjectileAttack()
    {
        Instantiate(mt_ProjectilePrefab, mc_ProjectilePoint.position, mc_ProjectilePoint.rotation);
    }
}
