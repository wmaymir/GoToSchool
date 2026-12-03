using System;
using UnityEngine;

public class CollectibleScript : MonoBehaviour
{
    [SerializeField] private int collectibleNumber = -1;

    private void Start()
    {
        if (collectibleNumber == -1)
        {
            Debug.LogError("Collectible number not set for " + name);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.CollectSchoolSupply(collectibleNumber);
            Destroy(gameObject);
        }
    }
}
