using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bingo : MonoBehaviour
{

    //Create the variable for bingo
    private  Rigidbody2D rb2d;
    public float upForce = 200f;

    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //Check if player presses the space bar or clicks the mouse button for movement
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            //Resset the velocity of the bird to zero
            rb2d.velocity = Vector2.zero;

            //Add an upward force to the bird
            rb2d.AddForce(new Vector2(0, upForce));
        }

    }
}
