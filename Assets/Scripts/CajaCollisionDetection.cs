using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CajaCollisionDetection : MonoBehaviour
{
    public float[] opcionesX = { -2f, 0f, 2f };
    public TextMeshProUGUI Txt_Perdiste;
    void Start()
    {
            Txt_Perdiste.gameObject.SetActive(false);
    }
    void OnCollisionEnter(Collision col)
    {

        if (col.gameObject.CompareTag("Player"))
        {
            Destroy(col.gameObject);
            Txt_Perdiste.gameObject.SetActive(true);

        }
        else if (col.gameObject.CompareTag("Piso"))
        {
            Respawn();
        }
    }

    void Respawn()
    {
        int indiceAleatorio = Random.Range(0, opcionesX.Length); 
        float nuevaX = opcionesX[indiceAleatorio];

        transform.position = new Vector3(nuevaX, 8f, transform.position.z);

        Rigidbody rb = GetComponent<Rigidbody>();
    }
}