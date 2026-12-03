using TMPro;
using UnityEngine;

public class CollectibleText : MonoBehaviour
{
    private TMP_Text collectibleText;
    private int collectedSchoolSupplies = 0;

    private void Start()
    {
        collectibleText = GetComponent<TMP_Text>();
        UpdateCollectibleText();
    }

    private void Update()
    {
        if (collectedSchoolSupplies != GameManager.Instance.GetCollectedSchoolSupplies())
        {
            UpdateCollectibleText();
        }
    }

    private void UpdateCollectibleText()
    {
        collectibleText.text = "Collected: " + GameManager.Instance.GetCollectedSchoolSupplies() + "/" + GameManager.Instance.GetTotalSchoolSupplies();
        collectedSchoolSupplies = GameManager.Instance.GetCollectedSchoolSupplies();
    }
}
