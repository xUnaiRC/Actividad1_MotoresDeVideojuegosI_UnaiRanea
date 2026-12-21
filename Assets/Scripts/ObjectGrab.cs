using UnityEngine;

public class ObjectGrab : MonoBehaviour
{
    Rigidbody rb;
    public bool agarrando;
    public static ObjectGrab objetoAgarrado;
    public GameObject player;
    public float alturaObjeto;

    private float fuerzaDisparo = 20f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if(agarrando == true)
        {
            rb.useGravity = false;
        }
        else
        {
            rb.useGravity = true;
        }

        if (objetoAgarrado == this && Input.GetMouseButtonDown(1))
        {
            DispararObjeto();
        }
    }

    private void OnMouseDown()
    {
        agarrando = true;
        objetoAgarrado = this;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }
    private void OnMouseDrag()
    {
        if (agarrando && objetoAgarrado == this)
        {
            Vector3 posicionMouse = Input.mousePosition;

            posicionMouse.z = Camera.main.WorldToScreenPoint(transform.position).z;

            Vector3 nuevaPosicion = Camera.main.ScreenToWorldPoint(posicionMouse);

            alturaObjeto += Input.GetAxis("Mouse ScrollWheel");

            nuevaPosicion.y = player.transform.position.y + alturaObjeto;

            transform.position = nuevaPosicion;
        }
    }

    private void OnMouseUp()
    {
        if (objetoAgarrado == this)
        {
            agarrando = false;
            objetoAgarrado = null;
            rb.collisionDetectionMode = CollisionDetectionMode.Discrete;
        }
    }

    private void DispararObjeto()
    {
        agarrando = false;
        objetoAgarrado = null;

        rb.useGravity = true;
        rb.isKinematic = false;

        rb.AddForce(player.transform.forward * fuerzaDisparo, ForceMode.Impulse);

        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

}
