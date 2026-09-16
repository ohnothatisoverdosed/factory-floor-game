using UnityEditor;
using UnityEngine;

public class Gerrador : MonoBehaviour
{

    public GameObject objGerrar;
    public float tempoGeracao = 2f;
    private float timer = 0;



    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        Debug.Log("preparando para instanciar");
        if (timer > tempoGeracao)
        { 
            Instantiate(objGerrar,transform.position,transform.rotation);
            Debug.Log("Instanciado");
            timer = 0;
        
        }

    }
}
