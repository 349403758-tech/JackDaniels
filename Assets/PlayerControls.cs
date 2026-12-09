using UnityEngine;

public class PlayerControls : MonoBehaviour
{
    public float speed;

    //i am going insane 
 
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(speed*Input.GetAxisRaw("Horizontal"), speed*Input.GetAxisRaw("Vertical"));
    }
}
