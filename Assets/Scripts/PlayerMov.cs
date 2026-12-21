using UnityEngine;

public class PlayerMov : MonoBehaviour
{
    public float velocidad = 1.0f;
    public float fuerzaSalto = 1.0f;
    public Rigidbody rb;
    private ObjectGrab objectGrab;
    public bool seMueve;
    public bool tocaSuelo;

    public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        seMueve = true;
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 movimiento = new Vector3(horizontal, 0, vertical);

        if (seMueve)
        {
            rb.transform.position += movimiento * velocidad * Time.deltaTime;
        }

        float angulo = Mathf.Atan2(vertical, -horizontal) * Mathf.Rad2Deg;

        bool estaAgarrando = ObjectGrab.objetoAgarrado != null;

        if (estaAgarrando)
        {
            //Conseguir vector para mirar a objeto
            Vector3 mirarObjeto = ObjectGrab.objetoAgarrado.transform.position - transform.position;
            float anguloDireccion = Mathf.Atan2(mirarObjeto.x, mirarObjeto.z) * Mathf.Rad2Deg;
            rb.transform.rotation = Quaternion.Euler(0, anguloDireccion, 0);

            seMueve = false;
        }
        else
        {
            if (movimiento.magnitude > 0.1f)
            {
                rb.transform.rotation = Quaternion.Euler(0, angulo - 90, 0);
            }
            seMueve = true;
        }

        salto();

        if(animator != null)
        {
            animator.SetBool("IsPointing", estaAgarrando);
            animator.SetBool("IsMoving", seMueve && movimiento.magnitude > 0.1f);
            animator.SetBool("IsGrounded", tocaSuelo);
        }
    }

    void salto()
    {
        //Hacer el salto
        if (Input.GetKeyDown(KeyCode.Space) && seMueve == true && tocaSuelo == true)
        {
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            tocaSuelo = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Comprobar si el juagdor toca el suelo
        if (collision.gameObject.CompareTag("Suelo") || collision.gameObject.CompareTag("Caja") || collision.gameObject.CompareTag("Cannon"))
        {
            tocaSuelo = true;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        //Comprobar si el juagdor toca el suelo
        if (collision.gameObject.CompareTag("Suelo") || collision.gameObject.CompareTag("Caja") || collision.gameObject.CompareTag("Cannon"))
        {
            tocaSuelo = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        //Comprobar si el juagdor toca el suelo
        if (collision.gameObject.CompareTag("Suelo") || collision.gameObject.CompareTag("Caja") || collision.gameObject.CompareTag("Cannon"))
        {
            tocaSuelo = false;
        }
    }
}
