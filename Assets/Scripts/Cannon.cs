using UnityEngine;

public class Cannon : MonoBehaviour
{
    public GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        //mirar hacia el jugador
        Vector3 direccion = player.transform.position - transform.position;
        direccion.y = 0;
        transform.LookAt(transform.position + direccion);
    }
}
