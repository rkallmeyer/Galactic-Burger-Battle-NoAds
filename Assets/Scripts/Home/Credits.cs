using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Credits : MonoBehaviour
{
    private const string landscapeText = "Programming: Rob Kallmeyer\r\n\r\nArt & Graphics: Rob Kallmeyer\r\n\r\nSound Effects: Rob Kallmeyer\r\n\r\nMusic: Chris Cox & Motorjunkie";
    private const string portraitText = "Programming\r\nRob Kallmeyer\r\n\r\nArt & Graphics\r\nRob Kallmeyer\r\n\r\nSound Effects\r\nRob Kallmeyer\r\n\r\nMusic\r\nChris Cox\r\n&\r\nMotorjunkie";

    private void OnEnable()
    {
        TextMeshProUGUI text = GetComponent<TextMeshProUGUI>();
        if(Screen.width > Screen.height)
        {
            text.text = landscapeText;
        }
        else
        {
            text.text = portraitText;
        }
    }
}
