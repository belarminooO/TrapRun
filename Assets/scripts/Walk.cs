using UnityEngine;

public class Walk : StateMachineBehaviour
{

    private StateMachine npc_ai;
    private float distanceToWaypoint;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        npc_ai = animator.GetComponent<StateMachine>();
        npc_ai.MoveToNextWaypoint();
        npc_ai.navMeshAgent.speed = 1f;

        animator.SetBool("block", false);
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks

    // Calculamos a distância entre o NPC e o Player no Walk porque se ela fosse calculada no NPC_AI,
    // iria estar sempre a ser calculada mesmo quando não fosse necessário.
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (npc_ai.waypoints == null || npc_ai.waypoints.Length == 0)
        {
            return;
        }

        // Calcula a distância para satisfazer a condição se transição entre o "Walk" e o "Rest"
        distanceToWaypoint = (npc_ai.transform.position - npc_ai.waypoints[npc_ai.currentTarget].position).magnitude;
        animator.SetFloat("distanceToWaypoint", distanceToWaypoint);
    }
}
