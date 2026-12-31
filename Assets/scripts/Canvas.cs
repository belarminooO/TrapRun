using UnityEngine;
using TMPro;

public class Canvas : MonoBehaviour
{
    public TMP_Text canvasText; // Texto original, não utilizado para as novas mensagens
    public TMP_Text timerCountText; // Texto para exibir o temporizador
    public TMP_Text messageText; // Texto para exibir mensagens do jogo

    private float elapsedTime = 0f; // Tempo decorrido
    private bool isTimerRunning = false; // Controle do temporizador
    private float initialMessageTime = 10f; // Tempo para exibir a mensagem inicial
    private bool isInitialMessageActive = true; // Controle da mensagem inicial
    private float finalMessageTime = 10f; // Tempo para exibir a mensagem final
    private bool isFinalMessageActive = false; // Controle da mensagem final

    void Start()
    {
        if (canvasText == null)
        {
            Debug.LogError("canvasText não atribuído no script Canvas!");
        }

        if (timerCountText == null)
        {
            Debug.LogError("timerCountText não atribuído no script Canvas!");
        }
        else
        {
            timerCountText.text = "0 hrs 0 min 0 seg";
        }

        if (messageText == null)
        {
            Debug.LogError("messageText não atribuído no script Canvas!");
        }
        else
        {
            messageText.text = "Para começar o jogo, colete o checkpoint";
        }
    }

    void Update()
    {
        if (isTimerRunning)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerDisplay();
        }

        if (isInitialMessageActive)
        {
            initialMessageTime -= Time.deltaTime;
            if (initialMessageTime <= 0f)
            {
                HideInitialMessage();
            }
        }

        if (isFinalMessageActive)
        {
            finalMessageTime -= Time.deltaTime;
            if (finalMessageTime <= 0f)
            {
                HideFinalMessage();
            }
        }
    }

    public void StartTimer()
    {
        isTimerRunning = true;
        elapsedTime = 0f;
        UpdateTimerDisplay();
        HideInitialMessage(); 
    }

    public void StopTimer(int totalCheckpoints)
    {
        isTimerRunning = false;
        if (messageText != null)
        {
            messageText.text = $"Parabéns! Você concluiu todos os {totalCheckpoints} checkpoints em {(timerCountText != null ? timerCountText.text : "pouco tempo")}";
            isFinalMessageActive = true;
            finalMessageTime = 10f; 
        }
    }

    private void UpdateTimerDisplay()
    {
        int hours = Mathf.FloorToInt(elapsedTime / 3600);
        int minutes = Mathf.FloorToInt((elapsedTime % 3600) / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);

        if (timerCountText == null)
        {
            return;
        }

        timerCountText.text = $"{hours} hrs {minutes} min {seconds} seg";
    }

    private void HideInitialMessage()
    {
        isInitialMessageActive = false;
        if (messageText != null && !isFinalMessageActive)
        {
            messageText.text = "";
        }
    }

    private void HideFinalMessage()
    {
        isFinalMessageActive = false;
        if (messageText != null)
        {
            messageText.text = "";
        }
    }
}
