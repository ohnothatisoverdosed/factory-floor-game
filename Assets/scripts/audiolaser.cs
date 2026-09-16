using UnityEngine;

public class audiolaser : MonoBehaviour
{

    [Header("Áudio da Torreta")]
    [SerializeField] private AudioClip somDisparo;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        // ... restante da sua inicialização
    }

    // Método acionado pelo Animation Event no frame exato do disparo
    public void IniciarTorreta()
    {
        // 1. Instancia o projétil
        if (preFabProjetil != null && disparador != null)
        {
            Instantiate(preFabProjetil, disparador.position, disparador.rotation);
        }

        // 2. Toca o efeito sonoro no momento do disparo
        if (audioSource != null && somDisparo != null)
        {
            audioSource.PlayOneShot(somDisparo);
        }
    }

}