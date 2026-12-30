using Unity.VisualScripting;
using UnityEngine;

public class Corazones : MonoBehaviour
{
    public GameObject corazones;
    public float cantidadDeCorazones = 10;
    private float x;
    private float y = 1.579077f;
    private float z;

    void Start()
    {
        for (int i = 0; i < cantidadDeCorazones; i++)
        {
            x = Random.Range(-14, 23);
            z = Random.Range(-23, 195);

            Vector3 posicion = new Vector3(x, y, z);

            int num = Random.Range(0, 4);
            GameObject objetoSpawn;
            if (num < 3)
                objetoSpawn = corazones;
            else
                objetoSpawn = corazones;

            Instantiate(objetoSpawn, posicion, Quaternion.identity);
        }
    }
}
