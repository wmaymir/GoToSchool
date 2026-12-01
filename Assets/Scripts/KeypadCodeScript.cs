using TMPro;
using UnityEngine;

public class KeypadCodeScript : MonoBehaviour
{
    private TMP_Text codeDisplay; // Reference to the TMP_Text component for displaying the entered code

    private void Start()
    {
        codeDisplay = GetComponent<TMP_Text>(); // Get the TMP_Text component attached to this GameObject
        UpdateCodeDisplay(""); // Initialize the display with an empty string
    }

    public void UpdateCodeDisplay(string code)
    {
        if (codeDisplay != null)
        {
            codeDisplay.text = code;
        }
    }
}
