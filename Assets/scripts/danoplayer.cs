
using UnityEngine;


public class danoPlayer : MonoBehaviour
{
    public int dano = 5;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {



            barradevida vida = other.gameObject.GetComponent<barradevida>();

            vida.ReceberDano(dano);


         
        }

    }
}
