using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CajaMovement : MonoBehaviour
{
    public float speed=-1;
public float aceleracion = 1.01f; 

    void Update()
    {
        transform.Translate(0, speed * Time.deltaTime, 0);
        speed *= aceleracion; 
    }
}
