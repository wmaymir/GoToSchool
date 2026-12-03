using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private int totalSchoolSupplies = 5;
    private int collectedSchoolSupplies = 0;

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

    }

    public void LoadNextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        SceneManager.LoadScene(nextSceneIndex); 
    }

    public void CollectSchoolSupply(int collectibleNumber)
    {
        collectedSchoolSupplies++;
        //Store what collectibles the player has collected using the collectibleNumber parameter
        Debug.Log("Collected School Supplies: " + collectedSchoolSupplies);
    }

    public int GetCollectedSchoolSupplies()
    {
        return collectedSchoolSupplies;
    }

    public int GetTotalSchoolSupplies()
    {
        return totalSchoolSupplies;
    }
}
