using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PlayerController : MonoBehaviour
{
    public float jumpForce = 12f;
    private Rigidbody2D rb;
    private bool isGrounded = true;


    void Start() { rb = GetComponent<Rigidbody2D>(); }


    void Update()
    {
        bool jumped = Input.GetKeyDown(KeyCode.Space)
                   || Input.GetMouseButtonDown(0)
                   || (Input.touchCount > 0 &&
                       Input.GetTouch(0).phase == TouchPhase.Began);


        if (jumped && isGrounded && GameManager.Instance.isGameRunning)
        {
            rb.velocity = Vector2.up * jumpForce;
            isGrounded = false;
        }
    }


    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground"))
            isGrounded = true;
        if (col.gameObject.CompareTag("Obstacle"))
            GameManager.Instance.GameOver();
    }
}
