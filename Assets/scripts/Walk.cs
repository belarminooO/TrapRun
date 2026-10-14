using UnityEngine;

public class Walk : StateMachineBehaviour
{

    private StateMachine npc_ai;
    private float distanceToWaypoint;

    private int cont = 0;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //cont = cont + 1;
        if (cont == 2)
        {
            //npc_ai = animator.GetComponent<StateMachine>();
            //npc_ai.currentTarget = npc_ai.currentTarget + 1;
            //npc_ai.MoveToNextWaypoint();
            //animator.SetBool("block", false);
            Debug.Log("ENTROUUUUUUUUUUUUUUUUUUUUUUUUUUUUUUU");
        }

        if (cont == 1)
        {
            //npc_ai = animator.GetComponent<StateMachine>();
            //npc_ai.MoveToNextWaypoint();
            //npc_ai.navMeshAgent.speed = 1f;

            //animator.SetBool("block", false);


        }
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
        // Calcula a distância para satisfazer a condição se transição entre o "Walk" e o "Rest"
        distanceToWaypoint = (npc_ai.transform.position - npc_ai.waypoints[npc_ai.currentTarget].position).magnitude;
        animator.SetFloat("distanceToWaypoint", distanceToWaypoint);
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
