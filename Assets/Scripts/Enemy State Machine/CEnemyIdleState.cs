using UnityEngine;
using UnityEngine.AI;

/*****************************************************
 * Filename:            CEnemyIdleState.cs
 * Date:                11/01/2021
 * Mod. Date:           11/08/2021
 * Mod. Initials:       TCC
 * Author:              Trevor Cook
 * Purpose:             Concrete idle state
 *****************************************************/
public class CEnemyIdleState : CEnemyBaseState
{
    /*****************************************************
    * mc_Player:        Reference to the player for pathfinding and attack logic
    * mc_EnemyNav:      Reference to the enemy NavMeshAgent for NavMesh control
    * mc_EnemyHealth:   Reference to the enemy's CHealth script
    *****************************************************/
    private Transform mc_Player;
    private NavMeshAgent mc_EnemyNav;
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

        if (!mb_IsAlive || !mc_Player.GetComponent<CPlayerController>().m_bIsAlive)
        {
            return;
        }

        if (mc_EnemyHealth.m_fCurrentHealth <= 0)
        {
            enemyState.ChangeState(enemyState.mc_Dead);
        }

        else if (!mb_IsAlerted) // If the enemy is not alerted:
        {
            if (mf_DistanceToPlayer <= mf_LookRadius) // If the player is within the enemy's vision sphere:
            {
                FacePlayer(); // Turn them to the player
                enemyState.ChangeState(enemyState.mc_Pursue);
            }
        }
    }

    /***************************************
    * FacePlayer()         Makes sure enemy is facing player at all times once player is detected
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
