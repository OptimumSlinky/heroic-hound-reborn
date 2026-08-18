/*******************************************
 * Filename:            CBossController.cs
 * Date:                10/19/2021
 * Mod. Date:           10/19/2021
 * Mod. Initials:       TCC
 * Author:              Trevor Cook
 * Purpose:             This controls the final boss AI
 ******************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class CEnemyStateController : CController
{
    public float m_fLookRadius = 35f;
    public float m_fAttackRadius = 25f;
    public float mf_BackoffRadius = 2f;
    private float mf_DistanceToPlayer;

    private bool mb_BossAlive = true;
    public bool mb_BossAlerted = false;
    public bool mb_IsAttacking = false;
    public bool mb_PlayerIsAlive;

    private Transform mc_Player;
    private NavMeshAgent mc_Boss;
    public Animator mc_BossAnim;
    public Transform mc_ProjectilePoint;
    public GameObject mt_ProjectilePrefab;

    // Start is called before the first frame update
    void Start()
    {
        mc_Boss = GetComponent<NavMeshAgent>();
        mc_Player = CPlayerManager.instance.player.transform;
        mb_PlayerIsAlive = mc_Player.GetComponent<CPlayerController>().m_bIsAlive;
    }

    // Update is called once per frame
    void Update()
    {
        if (!mb_PlayerIsAlive)
            return;

        mf_DistanceToPlayer = Vector3.Distance(mc_Player.position, transform.position); // Distance between the player and the enemy

        if (!mb_BossAlerted) // If the enemy is not alerted:
        {
            if (mf_DistanceToPlayer <= m_fLookRadius) // If the player is within the enemy's vision sphere:
            {
                mb_BossAlerted = true;
                FacePlayer(); // Turn them to the player
            }
        }
        else // If the enemy is alerted...
        {
            if (mb_BossAlive && !mb_IsAttacking)
                FacePlayer(); // Face the player

            if (mf_DistanceToPlayer <= m_fAttackRadius || mb_IsAttacking) // If the player is close enough to attack or still attacking
            {
                // stop moving
                mc_BossAnim.SetBool("isWalking", false);
                FacePlayer();

                // Attack with projectile
                // LaunchProjectile();
                mc_BossAnim.SetTrigger("launchProjectile");
            }

            else if (mf_DistanceToPlayer <= mc_Boss.stoppingDistance)
            {
                mc_BossAnim.SetBool("isWalking", false);
            }

            else // If the player is not in attack range
            {
                Pursue();
            }

            if (mf_DistanceToPlayer <= mf_BackoffRadius)
            {
                transform.position += Vector3.back;
            }
        }
    }

    /***************************************
    * FacePlayer()         Makes sure enemy is facing player at all times once player is detected
    *
    *
    * 
    * Mod date:        10/19/2021
    * Mod initials:    TCC
    **************************************/
    void FacePlayer()
    {
        Vector3 tDirection = (mc_Player.position - transform.position).normalized; // Get the player's direction
        Quaternion qLookRotation = Quaternion.LookRotation(new Vector3(tDirection.x, 0, tDirection.z)); // Calculates the rotation needed to face player
        transform.rotation = Quaternion.Slerp(transform.rotation, qLookRotation, Time.deltaTime * 15f); // Performs the rotation with interpolation
    }

    /***************************************
    * Pursue()         Makes enemy follow player
    * 
    * Mod date:        10/19/2021
    * Mod initials:    TCC
    **************************************/
    void Pursue()
    {
        mc_Boss.SetDestination(mc_Player.position);    // Sets enemy to pursue player
        mc_BossAnim.SetBool("isWalking", true); // Walk towards them
    }

    /***************************************
    * Fireball()       Launches fireball projectile at the player
    * 
    * Mod date:        10/19/2021
    * Mod initials:    TCC
    **************************************/
    public void LaunchProjectile()
    {
        if (!mb_IsAttacking)
        {
            // FacePlayer();
            mb_IsAttacking = true;
            // mc_BossAnim.SetTrigger("launchProjectile");
            Instantiate(mt_ProjectilePrefab, mc_ProjectilePoint.position, mc_ProjectilePoint.rotation);
        }
    }

    /***************************************
    * Die()             Triggers death animation
    *
    *
    * 
    * Mod date:         10/19/2021
    * Mod initials:     TCC
    **************************************/
    public override void Die()
    {
        mc_BossAnim.SetTrigger("bossDied");
        if (this.gameObject.tag == "FinalBoss")
        {
            CUiManager.instance.Win();
        }
    }

    /***************************************
    * Respawn()             I live, I die, I live again!
    *
    *
    * 
    * Mod date:             10/19/2021
    * Mod initials:         TCC
    **************************************/
    public override void Respawn()
    {

    }

    /***************************************
    * OnDrawGizmosSelected()         Allows visual debugging of enemy detection radius
    *
    *
    * 
    * Mod date:        10/19/2021
    * Mod initials:    TCC
    **************************************/
    void OnDrawGizmosSelected()
    {
        // Draw the enemy's awareness sphere for debugging
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, m_fLookRadius);

        // Draw the enemy's attack sphere for debugging
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, m_fAttackRadius);
    }
}
