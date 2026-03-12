using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Motd
{
    private string text;

    public Motd()
    {
        string unParsed = Resources.Load("motd").ToString();
        string[] arrMotds = unParsed.Split(new string[] { "\n", "\r\n" }, System.StringSplitOptions.RemoveEmptyEntries);
        int rand = UnityEngine.Random.Range(0, arrMotds.Length - 1);
        text = arrMotds[rand];
    }

    public void Show(GameObject canvas)
    {
        TextMeshProUGUI motdText = canvas.transform.Find("TextMotd").gameObject.GetComponent<TextMeshProUGUI>();
        motdText.text = text;
    }

    
}
