using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public GameObject player;
    public int playerLives = 3;
    private Vector3 origin;

    public Image[] corazones;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        origin = player.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if(playerLives <= 0)
        {
            player.transform.position = origin;
            playerLives = 3;
            for(int i = 0; i < corazones.Length; i++)
            {
                corazones[i].enabled = true;
            }
        }
    }

    void QuitarVidas()
    {
        playerLives--;
        for (int i = 0; i < corazones.Length; i++)
        {
            corazones[i].enabled = i < playerLives;
        }
    }

    void RecuperarVidas()
    {
        playerLives++;
        for (int i = 0; i < corazones.Length; i++)
        {
            corazones[i].enabled = i < playerLives;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            QuitarVidas();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Corazon"))
        {
            RecuperarVidas();
            Destroy(other.gameObject);
        }
    }
}
