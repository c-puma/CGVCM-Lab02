using UnityEngine;

public class MecanicaPuzzle : MonoBehaviour
{
    void Update()
    {
        // 1. ROTACIÓN: R, el objeto rota
        if (Input.GetKey(KeyCode.R))
        {
            transform.Rotate(0, 0, 100f * Time.deltaTime);
        }

        // 2. ESCALADO: E, el objeto crece
        if (Input.GetKey(KeyCode.E))
        {
           
            transform.localScale += new Vector3(0.01f, 0.01f, 0);
        }

        // Reseto
        if (Input.GetKey(KeyCode.Q))
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }
}