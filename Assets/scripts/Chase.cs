using UnityEngine;

public class Chase : StateMachineBehaviour
{

    private StateMachine npc_ai;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        npc_ai = animator.GetComponent<StateMachine>();
        npc_ai.navMeshAgent.SetDestination(npc_ai.player.transform.position);
        npc_ai.navMeshAgent.speed = 5f;

        animator.SetBool("block", true);
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Metemos no update porque se o player se mover, o NPC iria apenas andar para o ponto
        // onde o player estava quando o NPC entrou no estado "Chase"
        npc_ai.navMeshAgent.SetDestination(npc_ai.player.transform.position);

    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        npc_ai = animator.GetComponent<StateMachine>();
        npc_ai.MoveToNextWaypoint();
        animator.SetBool("block", false);
    }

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
