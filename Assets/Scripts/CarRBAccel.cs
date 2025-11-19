using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CarRBAccel : MonoBehaviour
{
    public TMP_InputField SpeedInput;
    public TMP_InputField AccelInput;
    public TMP_Text CurrentVelocityText;
    Rigidbody2D rb;
    float speed;
    float acceleration;

    // Start is called before the first frame update
    void Start()
    {
        speed = 0;
        acceleration = 0;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        // Rumus GLBB: Kecepatan bertambah seiring waktu (a * t)
        speed += acceleration * Time.deltaTime;

        rb.velocity = Vector2.right * speed;

        CurrentVelocityText.text = speed.ToString();
    }

    public void SetSpeed()
    {
        speed = float.Parse(SpeedInput.text);
        acceleration = float.Parse(AccelInput.text);
    }
}
