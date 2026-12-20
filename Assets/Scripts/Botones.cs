using UnityEngine;

public class Botones : MonoBehaviour
{
    private int botonesPulsados = 0;
    public GameObject carcel;

    public GameObject boton1;
    public GameObject boton2;
    public GameObject boton3;
    public GameObject boton4;

    private bool[] boolBotones = new bool[4];
    private Boton[] componentesBotones = new Boton[4];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        componentesBotones[0] = boton1.GetComponent<Boton>();
        componentesBotones[1] = boton2.GetComponent<Boton>();
        componentesBotones[2] = boton3.GetComponent<Boton>();
        componentesBotones[3] = boton4.GetComponent<Boton>();
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < 4; i++)
        {
            boolBotones[i] = componentesBotones[i].pulsado;
        }

        if (boolBotones[0] && boolBotones[1] && boolBotones[2] && boolBotones[3])
        {
            carcel.SetActive(false);
        }
    }
}
