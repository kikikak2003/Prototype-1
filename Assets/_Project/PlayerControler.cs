using UnityEngine;

public class PlayerControler: MonoBehaviour
{ 
    [SerializeField] private float speed = 5f;
    [SerializeField] private float turnspeed = 5f;
    void Update()
{
        float horizontalInput = Input.GetAxis("Horizontal");
        float forwardInput = Input.GetAxis("Vertical");
        // move vehicle forward
        transform.Translate(Vector3.forward * forwardInput * speed * Time.deltaTime);
transform.Rotate(Vector3.up * horizontalInput * turnspeed * Time.deltaTime);
    }
}
