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

    // O caminho até ao jogador só é recalculado algumas vezes por segundo
    private const float INTERVALO_CAMINHO = 0.25f;
    private float proximoCalculo = 0f;
    private NavMeshPath path;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        path = new NavMeshPath();
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            return;
        }

        distanceToPlayer = (transform.position - player.transform.position);
        animator.SetFloat("distanceToPlayer", distanceToPlayer.magnitude);

        if (Time.time >= proximoCalculo)
        {
            proximoCalculo = Time.time + INTERVALO_CAMINHO;
            bool encontrado = navMeshAgent.CalculatePath(player.transform.position, path);
            animator.SetBool("pathIsValid", encontrado && path.status == NavMeshPathStatus.PathComplete);
        }

        if (distanceToPlayer.magnitude <= 3f)
        {
            animator.SetBool("block", true);
        }
    }

    // É necessário metê-lo público para aceder noutros scripts
    public void MoveToNextWaypoint()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            return;
        }

        // Neste caso, a dimensão do array de Waypoints será 3
        currentTarget = (currentTarget + 1) % waypoints.Length;

        // Esta função vai fazê-lo desviar de todos os objetos no mapa
        navMeshAgent.SetDestination(waypoints[currentTarget].position);
    }
}
