using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class bingo : MonoBehaviour
{

    //Create the variable for bingo
    private Rigidbody2D rb2d;
    public float upForce = 200f;
    private bool isDead = false;
    private Animator anim;
    public AudioClip flap;
    public AudioClip die;

    AudioSource audioSource;

    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        //check if the bird is dead, if so, return and do not allow any further movement
        if (isDead == false)
        {


            //Check if player presses the space bar or clicks the mouse button for movement
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                //Resset the velocity of the bird to zero
                rb2d.velocity = Vector2.zero;

                //Add an upward force to the bird
                rb2d.AddForce(new Vector2(0, upForce));
                //play the flap animation
                anim.SetTrigger("Flap");
                //Play the flap sound
                PlaySound(flap);
            }

        }
    }

    void OnCollisionEnter2D()
    {
        //im going to set velocity to zero when the bird collides with an object so it stops moving
        rb2d.velocity = Vector2.zero;
        //Set the bird to dead
        isDead = true;
        //Play the die animation
        anim.SetTrigger("Dead");
        //call the BirdDied function of the GameCorntrol script
        GameControl.instance.BirdDied();
        //play the die sound
        PlaySound(die);
    }


    public void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }


}