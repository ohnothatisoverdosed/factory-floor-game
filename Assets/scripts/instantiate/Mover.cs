using UnityEngine;

public class Mover : MonoBehaviour
{
    private Rigidbody2D rb;
    public float velocidade = 2f;
    public float tempoDestruicao = 1f;

    void Start()
    {
    rb = GetComponent<Rigidbody2D>();    
    }

    // Update is called once per frame
    void Update()
    {
       rb.linearVelocity =  Vector2.up * velocidade;
        Destroy(gameObject, tempoDestruicao);

    }






}
