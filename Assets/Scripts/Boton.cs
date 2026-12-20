using UnityEngine;

public class Boton : MonoBehaviour
{
    public bool pulsado;
    private float desplazamiento = 0.5f;
    private Vector3 posicionInicio;
    private Vector3 posicionFin;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posicionInicio = transform.position;
        posicionFin = new Vector3(transform.position.x, transform.position.y - 1, transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        if (pulsado)
        {
            transform.position = Vector3.MoveTowards(transform.position, posicionFin, desplazamiento * Time.deltaTime);
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, posicionInicio, desplazamiento * Time.deltaTime);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        pulsado = true;
    }
    private void OnTriggerExit(Collider other)
    {
        pulsado = false;
    }
}
