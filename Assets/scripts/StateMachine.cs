using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class StateMachine : MonoBehaviour
{
    public GameObject player;
    public Transform[] waypoints;
    public int currentTarget = 0;
    public NavMeshAgent navMeshAgent;

    private Animator animator;
    private Vector3 distanceToPlayer;

    private Vector3 worldDeltaPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        distanceToPlayer = (transform.position - player.transform.position);
        animator.SetFloat("distanceToPlayer", distanceToPlayer.magnitude);


        NavMeshPath path = new NavMeshPath();
        navMeshAgent.CalculatePath(player.transform.position, path); // Esta função não deveria estar no Update (normalmente)

        if (path.status != NavMeshPathStatus.PathComplete)
        {
            animator.SetBool("pathIsValid", false);

        }
        else
        {
            animator.SetBool("pathIsValid", true);
        }

        if (distanceToPlayer.magnitude <= 3f)
        {
            animator.SetBool("block", true);
        }
    }

    // É necessário metê-lo público para aceder noutros scripts
    public void MoveToNextWaypoint()
    {

        // Neste caso, a dimensão do array de Waypoints será 3
        currentTarget = (currentTarget + 1) % waypoints.Length;

        // Esta função vai fazê-lo desviar de todos os objetos no mapa
        navMeshAgent.SetDestination(waypoints[currentTarget].position);
    }
}
