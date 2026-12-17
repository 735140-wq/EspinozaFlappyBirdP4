using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;

public class RepeatingBackground : MonoBehaviour
{
    //create two variables to hold the width of the background and the starting position of the background
    private BoxCollider2D groundCollider;
    private float groundHorizontalLength;


    // Start is called before the first frame update
    void Start()
    {
        groundCollider = GetComponent<BoxCollider2D>();
        groundHorizontalLength = groundCollider.size.x;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < -groundHorizontalLength) 
        {
            RepositionBackground();
        }
    }

    private void RepositionBackground() 
    {
        Vector2 groundOffset = new Vector2(groundHorizontalLength * 2f, 0);
        transform.position = (Vector2)transform.position + groundOffset;
    }



}
