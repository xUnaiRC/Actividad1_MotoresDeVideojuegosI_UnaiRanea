using UnityEngine;

public class Puertas : MonoBehaviour
{
    public int llavesCont;
    public float velocidad;

    public GameObject puerta1;
    public Vector3 destino1;

    public GameObject puerta2;
    public Vector3 destino2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        llavesCont = 0;
        velocidad = 3;

        destino1 = new Vector3(-40, puerta1.transform.position.y, puerta1.transform.position.z);
        destino2 = new Vector3(-40, puerta2.transform.position.y, puerta2.transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        if(llavesCont >= 3)
        {
            puerta1.transform.position = Vector3.MoveTowards(puerta1.transform.position, destino1, velocidad * Time.deltaTime);
        }
        if(llavesCont >= 6)
        {
            puerta2.transform.position = Vector3.MoveTowards(puerta2.transform.position, destino2, velocidad * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Llave"))
        {
            llavesCont++;
            Destroy(other.gameObject);
        }
    }
}
