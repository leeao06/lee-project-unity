using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDestroy : MonoBehaviour
{
    //Variable that determines the height for destroy and restart
    public float DeathY = -10.0f;

    void Start()
    {
    }

    void Update()
    {
        // Check if player height is below death threshold
        if (transform.position.y <= DeathY)
        {

            Scene scene = SceneManager.GetActiveScene(); //Get current active scene reference
            Debug.Log("I fell!"); // Log fall message to debug console
            Destroy(gameObject); // Destroy the player game object
            SceneManager.LoadScene(scene.name); // Reload current active scene

        }
    }
}
