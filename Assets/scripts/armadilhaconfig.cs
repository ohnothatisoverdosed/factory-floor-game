using Unity.VisualScripting;
using UnityEngine;

public class armadilhaconfig : MonoBehaviour
{
    public enum TipoArmadilha { serra, torreta };


    [Header("Configuraçao da armadilha")]
    [SerializeField] private TipoArmadilha tipo = TipoArmadilha.serra;
    [Header("Áudio da Torreta")]
    [SerializeField] private AudioClip somDisparo;
    private AudioSource audioSource;



    public GameObject preFabProjetil;

    private Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        switch (tipo) 
        {
            case TipoArmadilha.serra:
                Debug.Log("serra selecionada");
                //Animation.SetInteger("Estado", 1);
                break;

            case TipoArmadilha.torreta:
                Debug.Log("torreta selecionada");

                break;

        }
    }
    public void Disparar()
    {
        Instantiate(preFabProjetil, transform.position, transform.rotation);
        audioSource.PlayOneShot(somDisparo);

    }



}
