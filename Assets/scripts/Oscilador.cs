using UnityEngine;

public class Oscilador : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player"; // Tag do jogador para verificação
    [SerializeField] private bool desativarAoColidir = true; // Determina se o Collider será configurado como trigger


    void Start()
    {
        // Obtém o Collider do objeto
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            // Configura Is Trigger com base no valor de desativarAoColidir
            collider.isTrigger = desativarAoColidir;

            // Aviso se o Collider não foi encontrado
            if (collider == null)
            {
                Debug.LogWarning($"O objeto {gameObject.name} não possui um Collider!");
            }
        }
    }

    // OnTriggerEnter é chamado quando outro collider entra no trigger
    private void OnTriggerEnter(Collider other)
    {
        // Verifica se o objeto que colidiu tem a tag do jogador e se a desativação está habilitada
        if (other.CompareTag(playerTag) && desativarAoColidir)
        {
            Debug.LogWarning("DESATIVADO");
            gameObject.SetActive(false); // Desativa o objeto atual
        }
    }
}