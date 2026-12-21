using UnityEngine;

public class CannonBullet : MonoBehaviour
{
    private float timer;
    private float tiempoDisparar;
    public GameObject bullet;
    public Transform origin;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tiempoDisparar = Random.Range(1.0f, 4.0f);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if(timer >= tiempoDisparar)
        {
            GameObject nuevaBala = Instantiate(bullet, origin.position, origin.rotation);
            Rigidbody rb = nuevaBala.GetComponent<Rigidbody>();
            rb.AddForce(origin.forward * 3, ForceMode.Impulse);
            tiempoDisparar = Random.Range(1.0f, 4.0f);
            timer = 0;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Caja"))
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            if(rb.linearVelocity.magnitude > 5f)
            {
                Destroy(this.gameObject);
            }
        }
    }
}
