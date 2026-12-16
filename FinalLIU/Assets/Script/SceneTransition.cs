using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public string sceneName;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //in the editior you will be able to edit the sceneName to match the scene you want to go but it needs to be in public source first
            SceneManager.LoadScene(sceneName);
        }
    }
}