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

    void Start()
    {
        // Verifica se o player está atribuído
        if (player == null)
        {
            Debug.LogError("Player não atribuído no script CheckPoint!");
            return;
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
            Debug.Log("Tempo de queda: " + fallTime + " segundos");

            if (fallTime >= MAX_FALL_TIME)
            {
                Debug.Log("Jogador caiu por mais de 0.5 segundos! Reposicionando para: " + vectorPoint);
                player.transform.position = vectorPoint;
                fallTime = 0f; // Reseta o contador
                atingido = false;
            }
        }
        else if (atingido)
        {
            Debug.Log("ATINGIDOO! Reposicionando para: " + vectorPoint);
            player.transform.position = vectorPoint;
            fallTime = 0f; // Reseta o contador
            atingido = false;
        }
        else
        {
            fallTime = 0f; // Reseta o contador se isFalling não estiver ativo
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Colidiu com: " + other.gameObject.name + ", Tag: " + other.gameObject.tag);
        if (checkPoints.Contains(other.gameObject))
        {
            vectorPoint = other.transform.position; // Atualiza o ponto de retorno
            Debug.Log("Checkpoint atingido! Novo vectorPoint: " + vectorPoint);
            checkpointsCollected++;

            // Atualiza o slider
            progressSlider.value = checkpointsCollected;

            // Se for o primeiro checkpoint, inicia o temporizador
            if (checkpointsCollected == 1)
            {
                canvas.StartTimer();
                Debug.Log("Primeiro checkpoint coletado! Temporizador iniciado.");
            }

            // Se for o último checkpoint, para o temporizador
            if (checkpointsCollected == checkPoints.Count)
            {
                canvas.StopTimer(checkPoints.Count);
                Debug.Log("Último checkpoint coletado! Temporizador parado.");
            }

            Destroy(other.gameObject); // Destrói o checkpoint
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Colisão com: " + collision.gameObject.name + ", Tag: " + collision.gameObject.tag);
        if (collision.gameObject.CompareTag("mybullet"))
        {
            Debug.Log("*********PLAYER ATINGIDO*********");
            atingido = true;
        }
    }
}