using UnityEngine;

/*****************************************************
 * Filename:            CEnemyStateManager.cs
 * Date:                11/01/2021
 * Mod. Date:           11/08/2021
 * Mod. Initials:       TCC
 * Author:              Trevor Cook
 * Purpose:             Management class for the enemy state machine
 *****************************************************/
public class CEnemyStateManager: MonoBehaviour
{
    /*****************************************************
    * mc_EnemyObject:       Reference to the enemy GameObject in Unity;
    *                       passed in to allow each state to access various
    *                       needed elements
    * 
    * mc_CurrentState:      The current state within the state machine
    * 
    * mc_Idle:        Instance of the Idle state
    * mc_Pursue:      Instance of the Pursue state
    * mc_Attack:      Instance of the Attack state
    * mc_Dead:        Instance of the Dead state
    *****************************************************/
    public GameObject mc_EnemyObject;

    public CEnemyBaseState mc_CurrentState;

    public CEnemyIdleState mc_Idle = new CEnemyIdleState();
    public CEnemyPursueState mc_Pursue = new CEnemyPursueState();
    public CEnemyAttackState mc_Attack = new CEnemyAttackState();
    public CEnemyDeathState mc_Dead = new CEnemyDeathState();

    // Start is called before the first frame update
    void Start()
    {
        mc_CurrentState = mc_Idle;
        mc_CurrentState.EnterState(this, mc_EnemyObject);
    }
   
    // Update is called once per frame; calls UpdateState() for the current state every frame
    void Update()
    {
        mc_CurrentState.UpdateState(this, mc_EnemyObject);
    }

    /***************************************
     * ChangeState():   Changes the state machine's current state 
     *   
     * Takes in:        CEnemyBaseState
     *                  
     * Date:            11/01/2021
     * Mod date:        11/08/2021
     * Mod initials:    TCC
    **************************************/
    public void ChangeState(CEnemyBaseState newState)
    {
        mc_CurrentState = newState;
        newState.EnterState(this, mc_EnemyObject);
    }
}
