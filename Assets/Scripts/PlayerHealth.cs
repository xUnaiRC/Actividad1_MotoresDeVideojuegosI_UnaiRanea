using UnityEngine;
using static UnityEngine.UI.Image;

public class PlayerHealth : MonoBehaviour
{
    public GameObject player;
    public int playerLives = 3;
    private Vector3 origin;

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
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            if (rb.linearVelocity.magnitude > 5f)
            {
                playerLives--;
            }
        }
    }
}
