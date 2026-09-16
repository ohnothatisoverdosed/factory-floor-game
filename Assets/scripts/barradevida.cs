using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class barradevida : MonoBehaviour
{
    public TextMeshProUGUI textohp;
    public int vidamaxima = 20;
    public int vidaatual;
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vidaatual = vidamaxima;
        textohp.text = ($" Vida atual: {vidaatual}");
        
    }

    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"));
        
        Debug.Log("O player se foi");

    }

    public void ReceberDano(int valorDano)
    {
        vidaatual -= valorDano;
        
        if (vidaatual <= 0)
        {
            vidaatual = 0;
Debug.Log("O player se foi");
            Destroy(gameObject, 1f);
            
        }
        textohp.text = ($" Vida atual: {vidaatual}");

    }



}
