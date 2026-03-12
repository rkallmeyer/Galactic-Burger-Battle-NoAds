using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class KeyboardInput : MonoBehaviour
{
    [SerializeField]
    private GameObject fireButton;
    [SerializeField]
    private GameObject leftButton;
    [SerializeField] 
    private GameObject rightButton;
    private GamePlay gamePlay;

    private void Awake()
    {
        gamePlay = GetComponent<GamePlay>();
    }
    private void OnGUI()
    {
        if(Event.current.type == EventType.KeyDown)
        {
            switch (Event.current.keyCode)
            {
                case KeyCode.LeftArrow:
                    gamePlay.ButtonDown(leftButton);
                    break;
                case KeyCode.RightArrow:
                    gamePlay.ButtonDown(rightButton);
                    break;
                case KeyCode.Space:
                    gamePlay.ButtonDown(fireButton);
                    break;
            }
        }
        else if(Event.current.type == EventType.KeyUp)
        {
            switch (Event.current.keyCode)
            {
                case KeyCode.LeftArrow:
                    gamePlay.ButtonUp(leftButton);
                    break;
                case KeyCode.RightArrow:
                    gamePlay.ButtonUp(rightButton);
                    break;
                case KeyCode.Space:
                    gamePlay.ButtonUp(fireButton);
                    break;
            }
        }
    }
}
