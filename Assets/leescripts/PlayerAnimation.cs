using Playground.Movement;//importing playgrond for the script
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Move move;// declare a reference to Move component
    private Animator animator;//declare a reference to Animoator component
    private Jump jump;// declare a reference to Jump component


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        move = GetComponent<Move>();// get the Move component attached to the same GameObject
        animator = GetComponent<Animator>();// get the Animator component attached to the same GameObject
        jump = GetComponent<Jump>();// get the Jump component attached to the same GameObject
    }

    // Update is called once per frame
    void Update()
    {
        // If Move's movement in horizontal is non-zero, turn the isRunning parametr on
        // Otherwise, turn the isRunning parametr off
        if (move.moveHorizontal != 0f)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }

        // If Jump's canJump is true, turn the isJumping parametr on
        // Otherwise, turn the isJumping parametr off
        if (jump.canJump)
        {
            animator.SetBool("isJumping", false);
        }
        else
        {
            animator.SetBool("isJumping", true);
        }
    }
}