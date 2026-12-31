using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] private GameObject player; // Referência ao jogador
    [SerializeField] private List<GameObject> checkPoints; // Lista de checkpoints
    [SerializeField] private Vector3 vectorPoint; // Ponto de retorno
    [SerializeField] private Canvas canvas; // Referência ao script Canvas
    [SerializeField] private Slider progressSlider; // Referência ao Slider

    private Animator playerAnimator; // Referência ao Animator do jogador
    private float fallTime = 0f; // Tempo que isFalling está ativo
    private const float MAX_FALL_TIME = 0.5f; // Limite de 0.5 segundos
    private bool atingido = false;
    private int checkpointsCollected = 0; // Contador de checkpoints coletados
    private readonly HashSet<GameObject> coletados = new HashSet<GameObject>(); // Evita contar o mesmo checkpoint duas vezes

    void Start()
    {
        // Verifica se o player está atribuído
        if (player == null)
        {
            Debug.LogError("Player não atribuído no script CheckPoint!");
            return;
        }

        // Antes do primeiro checkpoint, o jogador volta ao sítio onde começou
        if (vectorPoint == Vector3.zero)
        {
            vectorPoint = player.transform.position;
        }

        // Verifica se o canvas está atribuído
        if (canvas == null)
        {
            Debug.LogError("Canvas não atribuído no script CheckPoint!");
            return;
        }

        // Verifica se o slider está atribuído
        if (progressSlider == null)
        {
            Debug.LogError("ProgressSlider não atribuído no script CheckPoint!");
            return;
        }

        // Configura o slider com o número total de checkpoints
        progressSlider.maxValue = checkPoints.Count;
        progressSlider.value = 0;

        // Obtém o Animator do jogador
        playerAnimator = player.GetComponent<Animator>();
        if (playerAnimator == null)
        {
            Debug.LogError("Animator não encontrado no jogador!");
            return;
        }
    }

    void Update()
    {
        if (playerAnimator != null && playerAnimator.GetBool("isFalling"))
        {
            fallTime += Time.deltaTime; // Incrementa o tempo enquanto isFalling está ativo

            if (fallTime >= MAX_FALL_TIME)
            {
                Reposicionar();
            }
        }
        else if (atingido)
        {
            Reposicionar();
        }
        else
        {
            fallTime = 0f; // Reseta o contador se isFalling não estiver ativo
        }
    }

    // Leva o jogador para o último checkpoint, sem a velocidade que trazia
    private void Reposicionar()
    {
        // Um CharacterController ativo ignora a mudança direta de posição
        CharacterController controller = player.GetComponent<CharacterController>();
        bool controllerAtivo = controller != null && controller.enabled;
        if (controllerAtivo)
        {
            controller.enabled = false;
        }

        player.transform.position = vectorPoint;

        Rigidbody corpo = player.GetComponent<Rigidbody>();
        if (corpo != null && !corpo.isKinematic)
        {
            corpo.linearVelocity = Vector3.zero;
            corpo.angularVelocity = Vector3.zero;
        }

        if (controllerAtivo)
        {
            controller.enabled = true;
        }

        fallTime = 0f; // Reseta o contador
        atingido = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Add devolve false se este checkpoint já tiver sido contado
        if (checkPoints.Contains(other.gameObject) && coletados.Add(other.gameObject))
        {
            vectorPoint = other.transform.position; // Atualiza o ponto de retorno
            checkpointsCollected++;

            // Atualiza o slider
            progressSlider.value = checkpointsCollected;

            // Se for o primeiro checkpoint, inicia o temporizador
            if (checkpointsCollected == 1)
            {
                canvas.StartTimer();
            }

            // Se for o último checkpoint, para o temporizador
            if (checkpointsCollected == checkPoints.Count)
            {
                canvas.StopTimer(checkPoints.Count);
            }

            Destroy(other.gameObject); // Destrói o checkpoint
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("mybullet"))
        {
            atingido = true;
        }
    }
}
