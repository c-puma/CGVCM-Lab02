using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 8f;

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal"); // A/D 
        float moveY = Input.GetAxis("Vertical");   // W/S 

        transform.Translate(new Vector3(moveX, moveY, 0) * speed * Time.deltaTime);
    }
}