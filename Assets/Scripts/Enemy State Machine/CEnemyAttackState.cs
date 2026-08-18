using UnityEngine;
using UnityEngine.AI;

/*****************************************************
 * Filename:            CEnemyAttackState.cs
 * Date:                11/01/2021
 * Mod. Date:           11/08/2021
 * Mod. Initials:       TCC
 * Author:              Trevor Cook
 * Purpose:             Concrete attack state
 *****************************************************/

public class CEnemyAttackState : CEnemyBaseState
{
    /*****************************************************
    * mc_Player:        Reference to the player for pathfinding and attack logic
    * mc_EnemyNav:      Reference to the enemy NavMeshAgent for NavMesh control
    * mc_EnemyAnim:     Reference to the enemy Animator for triggering animations
    * mc_EnemyHealth:   Reference to the enemy's CHealth script
    *****************************************************/
    private Transform mc_Player;
    private NavMeshAgent mc_EnemyNav;
    private Animator mc_EnemyAnim;
    private CHealth mc_EnemyHealth;

    /***************************************
     * EnterState():    Called whenever an enemy changes states, this function is called
     *                  and establishes necessary references and linkages for state functionality
     *   
     * Takes:           CEnemyStateManager, GameObject
     *                  
     * Date:            11/01/2021
     * Mod date:        11/08/2021
     * Mod initials:    TCC
    **************************************/
    public override void EnterState(CEnemyStateManager enemyState, GameObject enemyObj)
    {
        mc_Player = CPlayerManager.instance.player.transform;
        mc_EnemyNav = enemyObj.GetComponent<NavMeshAgent>();
        mc_EnemyAnim = enemyObj.GetComponentInChildren<Animator>();
        mc_EnemyHealth = enemyObj.GetComponent<CHealth>();
    }

    /***************************************
     * UpdateState():   Called within Unity's Update() function, handles all of a given state's 
     *                  functionality and updates
     *   
     * Takes:           CEnemyStateManager, GameObject
     *                  
     * Date:            11/01/2021
     * Mod date:        11/08/2021
     * Mod initials:    TCC
    **************************************/
    public override void UpdateState(CEnemyStateManager enemyState, GameObject enemyObj)
    {
        mf_DistanceToPlayer = Vector3.Distance(mc_Player.position, mc_EnemyNav.transform.position);
        FacePlayer();

        if (mc_EnemyHealth.m_fCurrentHealth <= 0)
        {
            enemyState.ChangeState(enemyState.mc_Dead);
        }
                   
        if (!mb_IsAttacking && mf_DistanceToPlayer < mf_ProjectileRadius)
        {
            FacePlayer();
            mb_IsAttacking = true;
            mc_EnemyAnim.SetBool("b_TargetInRange", true); 
        }

        else if (mf_DistanceToPlayer >= mf_ProjectileRadius)
        {
            mb_IsAttacking = false;
            mc_EnemyAnim.SetBool("b_TargetInRange", false);
            enemyState.ChangeState(enemyState.mc_Pursue);
        }
    }

    /***************************************
    * FacePlayer()     Makes sure enemy is facing player at all times once player is detected
    *
    *
    * 
    * Mod date:        08/15/2021
    * Mod initials:    TCC
    **************************************/
void FacePlayer()
    {
        Vector3 tDirection = (mc_Player.position - mc_EnemyNav.transform.position).normalized; // Get the player's direction
        Quaternion qLookRotation = Quaternion.LookRotation(new Vector3(tDirection.x, 0, tDirection.z)); // Calculates the rotation needed to face player
        mc_EnemyNav.transform.rotation = Quaternion.Slerp(mc_EnemyNav.transform.rotation, qLookRotation, Time.deltaTime * 15f); // Performs the rotation with interpolation
    }
}
