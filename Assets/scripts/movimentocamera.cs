using UnityEngine;

public class movimentocamera : MonoBehaviour
{
    [SerializeField] private Transform posicaoPlayer;
    [SerializeField] private float alturacamera = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    private void LateUpdate()
    {
        Vector3 vector2 = new(posicaoPlayer.position.x, posicaoPlayer.position.y + alturacamera, transform.position.z);
       transform.position = vector2;
    }
}
