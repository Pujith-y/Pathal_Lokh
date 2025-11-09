using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float turnSpeed = 100f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float moveDirection = Input.GetAxis("Vertical");
        float turnDirection = Input.GetAxis("Horizontal");


        transform.Translate(Vector3.forward * moveDirection * moveSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up, turnDirection * turnSpeed * Time.deltaTime);
        
    }
}
