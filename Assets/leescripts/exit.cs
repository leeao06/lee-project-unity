using UnityEngine;
using UnityEngine.SceneManagement;

public class exit : MonoBehaviour
{
    private AudioSource explosionSound;

    private void Start()
    {
        explosionSound = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "pigeon")
        {
            explosionSound.Play();
            CompleteLevel1();
        }
    }

    private void CompleteLevel1()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
