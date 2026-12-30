using UnityEngine;

public class ObjectGrab : MonoBehaviour
{
    Rigidbody rb;
    public bool agarrando;
    public static ObjectGrab objetoAgarrado;
    public GameObject player;
    public float alturaObjeto;

    private float fuerzaDisparo = 20f;

    private LayerMask layerCaja;
    private LayerMask layerPlayer;

    public float distanciaJugador;
    public static ObjectGrab ultimaCajaAgarrada;

    private float timerMov = 0f;
    private float duracionMov = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        player = GameObject.FindGameObjectWithTag("Player");

        layerCaja = LayerMask.NameToLayer("Box");
        layerPlayer = LayerMask.NameToLayer("Player");
    }

    // Update is called once per frame
    void Update()
    {
        timerMov += Time.deltaTime;

        if (agarrando == true)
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

        if (ultimaCajaAgarrada == this && !agarrando && timerMov < duracionMov)
        {
            distanciaJugador = Vector3.Distance(transform.position, player.transform.position);

            if (distanciaJugador < 1f)
            {
                transform.position += player.transform.forward;
            }
        }
    }

    private void OnMouseDown()
    {
        agarrando = true;
        objetoAgarrado = this;
        gameObject.layer = layerCaja;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        ultimaCajaAgarrada = this;
        IgnorarColision(true);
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

            IgnorarColision(true);
        }
    }

    private void OnMouseUp()
    {
        if (objetoAgarrado == this)
        {
            timerMov = 0f;
            agarrando = false;
            objetoAgarrado = null;
            gameObject.layer = 0;
            rb.collisionDetectionMode = CollisionDetectionMode.Discrete;
            IgnorarColision(false);
        }
    }

    private void DispararObjeto()
    {
        agarrando = false;
        objetoAgarrado = null;

        gameObject.layer = 0;

        rb.useGravity = true;
        rb.isKinematic = false;

        rb.AddForce(player.transform.forward * fuerzaDisparo, ForceMode.Impulse);

        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        IgnorarColision(false);
    }

    private void IgnorarColision(bool ignorar)
    {
        Physics.IgnoreLayerCollision(layerCaja, layerPlayer, ignorar);
    }
}
