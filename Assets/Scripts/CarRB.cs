using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CarRB : MonoBehaviour
{
    public TMP_InputField SpeedInput;
    Rigidbody2D rb;
    float speed;

    // Start is called before the first frame update
    void Start()
    {
        speed = 0;
        rb = GetComponent<Rigidbody2D>(); // Mengambil komponen Rigidbody dari objek ini
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetSpeed()
    {
        speed = float.Parse(SpeedInput.text);

        // MENGGERAKKAN BENDA DENGAN FISIKA:
        // mengatur kecepatan (velocity) dari Rigidbody
        rb.velocity = Vector2.right * speed;
    }
}
