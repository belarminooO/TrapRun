using UnityEngine;
using System.Collections;

public class Cannon : MonoBehaviour
{
    public float bulletForce = 10000.0f;
    public Transform shootPosition;
    public Rigidbody myBullet;
    public AudioClip fireSound; // AudioClip para o som de disparo
    private AudioSource audioSource; // Componente AudioSource
    private Rigidbody bulletInstance;
    public ParticleSystem muzzleFlash;
    [SerializeField] private Animator animador; // Referência ao Animator (opcional no Inspector)
    private bool isfiring = false; // Flag para controlar o estado de disparo
    [Range(0f, 1f)] public float fireDelayOffset = 0f; // Ajuste fino do delay (padrão: 0 segundos)

    void Start()
    {
        // Inicializa AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Obtém o Animator, se não estiver atribuído no Inspector
        if (animador == null)
        {
            animador = GetComponent<Animator>();
            if (animador == null)
            {
                Debug.LogError("Animator não encontrado no canhão! Adicione um componente Animator ou atribua no Inspector.");
                return; // Sai do Start se o Animator não estiver disponível
            }
        }


        // Inicia a sequência de disparos do canhão
        proximoDisparo();
    }

    private void executar()
    {
        // Verifica se o animador está disponível
        //if (animador == null)
        //{
        //    Debug.LogWarning("Animator não está disponível. A animação de disparo não será executada.");
        //    fire();
        //    return;
        //}

        // Ativa a animação de disparo
        animador.SetBool("Disparo", true);
        isfiring = true;

        // Inicia a coroutine para delay e efeitos
        float duracaoAnimacao = ObterDuracaoAnimacao();
        if (duracaoAnimacao > 0)
        {
            StartCoroutine(DispararComAtraso(duracaoAnimacao + fireDelayOffset));
        }
        else
        {
            Debug.LogWarning("Duração da animação 'Disparo' não encontrada. Usando 0.5f como fallback.");
            StartCoroutine(DispararComAtraso(0.5f + fireDelayOffset));
        }
    }

    private IEnumerator DispararComAtraso(float atraso)
    {
        yield return new WaitForSeconds(atraso); // Aguarda o delay baseado na duração da animação
        fire();
        Invoke(nameof(resetfire), 0f); // Reset imediato após os efeitos
    }

    private void fire()
    {
        muzzleFlash.Play();
        bulletInstance = Instantiate(myBullet, shootPosition.position, shootPosition.rotation);
        bulletInstance.AddForce(Vector3.right * bulletForce);

        // Toca o som de disparo com debug
        if (fireSound != null && audioSource.isActiveAndEnabled)
        {
            audioSource.PlayOneShot(fireSound);
            Debug.Log("Tocando som de disparo: " + fireSound.name);
        }
        else
        {
            Debug.LogError("somDisparo é nulo ou AudioSource não está ativo!");
        }

        Destroy(bulletInstance.gameObject, 4.0f);
    }

    private void resetfire()
    {
        if (animador != null && isfiring)
        {
            animador.SetBool("Disparo", false);
            isfiring = false;
        }
    }

    private float ObterDuracaoAnimacao()
    {
        if (animador != null && animador.runtimeAnimatorController != null)
        {
            foreach (AnimationClip clip in animador.runtimeAnimatorController.animationClips)
            {
                if (clip.name.ToLower() == "disparo2") // Mantém o nome da animação original
                {
                    Debug.Log("Animação encontrada: " + clip.name + ", duração: " + clip.length);
                    return clip.length;
                }
            }
            Debug.LogWarning("Animação 'Disparo' não encontrada. Animações");
        }
        return 0f; // Retorna 0 se a animação não for encontrada
    }


    private void proximoDisparo()
    {
        // Agenda o próximo disparo com um atraso aleatório entre 2 e 3 segundos
        float delay = Random.Range(2.0f, 3.0f);
        Invoke(nameof(executar), delay);

        // Agenda o próximo disparo após o atual
        Invoke(nameof(proximoDisparo), delay);
    }
}