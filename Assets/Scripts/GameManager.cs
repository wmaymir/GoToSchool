using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != this && Instance != null)
        {

            Destroy(this.gameObject);

        }
        else
        {
            // Assign the instance to this object and put game manager in DDOL

            Instance = this;
            DontDestroyOnLoad(this.gameObject);

        }

        DontDestroyOnLoad(this.gameObject);
    }

    public void LoadNextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        SceneManager.LoadScene(nextSceneIndex); 
    }
}
