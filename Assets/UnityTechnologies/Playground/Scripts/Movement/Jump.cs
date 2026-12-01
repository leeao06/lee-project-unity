using Playground.BaseClasses;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Playground.Movement
{
    [AddComponentMenu("Playground/Movement/Jump")]
    [RequireComponent(typeof(Rigidbody2D))]
    public class Jump : Physics2DObject
    {
        [Header("Jump setup")]
        // the key used to activate the push
        public Key key = Key.Space;

        // strength of the push
        public float jumpStrength = 10f;

        [Header("Ground setup")]
        //if the object collides with another object tagged as this, it can jump again
        public string groundTag = "Ground";

        //this determines if the script has to check for when the player touches the ground to enable him to jump again
        //if not, the player can jump even while in the air
        public bool checkGround = true;

        public bool canJump = true;

        public bool isJumping = false;

        // Read the input from the player
        private void Update()
        {
            if (canJump
                && Keyboard.current[key].wasPressedThisFrame)
            {
                // Apply an instantaneous upwards force
                rigidbody2D.AddForce(Vector2.up * jumpStrength, ForceMode2D.Impulse);
                canJump = !checkGround;
                isJumping = true;
            }
        }

        private void OnCollisionEnter2D(Collision2D collisionData)
        {
            if (checkGround
                && collisionData.gameObject.CompareTag(groundTag))
                isJumping = false;
                canJump = true;
        }
    }
}