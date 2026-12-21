using UnityEngine;

public class CannonBullet : MonoBehaviour
{
    private float timer;
    private float tiempoDisparar;
    public GameObject bullet;
    public Transform origin;
    public GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        tiempoDisparar = Random.Range(1.0f, 4.0f);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        Vector3 direccion = transform.position - player.transform.position;
        float longitud = direccion.magnitude;

        if(timer >= tiempoDisparar && longitud <= 20f)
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
            if(rb.linearVelocity.magnitude > 3f)
            {
                Destroy(this.gameObject);
            }
        }
    }
}
