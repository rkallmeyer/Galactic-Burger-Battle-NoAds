using TMPro;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class GameStateWon : GameStateBase
{
    public override string Name { get; } = "Won";
    private const float scrollIncreaseDuration = 5; //how fast does the scroll speed increase
    private const float reScaleDuration = 3; //how fast does it take to model to the target scale
    private readonly Vector3 targetScale = new Vector3(3, 3, 3); //what is the full-size scale of the model
    private Vector3 origScale;
    private Vector3 origPos;
    private Vector3 targetPos = new Vector3(0, .69f, -0.2700406f);
    private float spaceBakTimer = 0;
    private float scaleTimer = -1;
    private Vector2[] scrollSpeeds = new Vector2[4]; //the original and target scroll speeds for each spaceBak
    private string gameWonMessage = "Congratulations!\r\n\r\nYou have saved the galaxy from the burger baddies and their evil cholesterol!\r\n\r\nYour final score is ";
    private const float printDelay = .1f; //the time between when letters are typed for the final message
    private float printTime = -1; //the time to print a new character for the final message
    private int printIndex = 1; //which character is currently being printed in the final message
    private GameObject fighter;
    private GameObject parent;
    private ScrollBak[] spaceBak = new ScrollBak[4];
    private float shipFadeTimer = 0;
    private const float shipFadeDuration = 1;
    private GameObject ship;
    private GameObject messagePanel;
    private GameObject messageText;
    private const float rollCallDelay = 10;
    private float rollCallTime = -1;
    private bool rollCallFired = false;
    private bool doneTypingMessage = false;

    public override void EnterState(GamePlay gamePlay)
    {
        GameObject goLight = GameObject.Find("GameWonLight").gameObject;
        goLight.GetComponent<Light>().enabled = true;
        
        ship = GameObject.Find("Ship(Clone)").gameObject; //the player's ship
        //GameObject shipModel = transform.Find("fighter").gameObject; //the end of game ship model
        parent = gamePlay.SpawnGameWon();
        fighter = parent.transform.Find("fighter").gameObject;

        //figure the size of the ship and match the model scale to its size
        float newScale = ship.GetComponent<BoxCollider2D>().bounds.size.x / fighter.transform.Find("fighter").GetComponent<MeshRenderer>().bounds.size.x;
        origScale = new Vector3(newScale, newScale, newScale);
        parent.transform.localScale = origScale;

        //match the models position to the ship's position. The maxY of the model and the ship should match
        float shipTop = ship.GetComponent<BoxCollider2D>().bounds.max.y;
        float shipModelYOffset = fighter.transform.Find("fighter").GetComponent<MeshRenderer>().bounds.max.y - fighter.transform.position.y;
        parent.transform.localPosition = new Vector3(ship.transform.position.x, ship.transform.position.y, parent.transform.position.z);
        origPos = parent.transform.localPosition;

        spaceBak[0] = GameObject.Find("spaceBakQuad").gameObject.GetComponent<ScrollBak>();
        spaceBak[1] = spaceBak[0].transform.Find("spaceBak2").gameObject.GetComponent<ScrollBak>();
        spaceBak[2] = spaceBak[0].transform.Find("spaceClouds").gameObject.GetComponent<ScrollBak>();
        for (int i = 0; i <= 2; i++)
        {
            scrollSpeeds[i] = new Vector2(spaceBak[i].scrollSpeed, spaceBak[i].scrollSpeed * 20);
        }

        gameWonMessage += gamePlay.Score.Value;

        gamePlay.Interface.TurnOffButtons();

        //get references to message panel and text
        GameObject goWonCanvas = GameObject.Find("CanvasGameWon").gameObject;
        UnityEngine.Transform[] trs = goWonCanvas.transform.GetComponentsInChildren<UnityEngine.Transform>(true);
        foreach (UnityEngine.Transform t in trs)
        {
            if(t.name == "Panel")
            {
                messagePanel = t.gameObject;
            }
            else if(t.name == "Text")
            {
                messageText = t.gameObject;
            }
        }
    }

    public override void UpdateState(GamePlay gamePlay)
    {
        if (!rollCallFired)
        {
            if (spaceBakTimer != -1)
            {
                spaceBakTimer += Time.deltaTime;
                for (int i = 0; i <= 2; i++)
                {
                    spaceBak[i].scrollSpeed = Mathf.Lerp(scrollSpeeds[i].x, scrollSpeeds[i].y, spaceBakTimer / scrollIncreaseDuration);
                }
                if (spaceBak[0].scrollSpeed == scrollSpeeds[0].y)
                {
                    //fighter.GetComponent<Animator>().SetTrigger("TriggerManeuver");
                    spaceBakTimer = -1;
                }
            }

            if (shipFadeTimer != -1)
            {
                shipFadeTimer += Time.deltaTime;
                ship.GetComponent<SpriteRenderer>().color = Color.Lerp(Color.white, Color.clear, shipFadeTimer / shipFadeDuration);
                if (ship.GetComponent<SpriteRenderer>().color == Color.clear)
                {
                    fighter.GetComponent<Animator>().SetTrigger("TriggerManeuver");
                    scaleTimer = 0;
                    shipFadeTimer = -1;
                    GameObject.Destroy(ship);
                }
            }

            if (scaleTimer != -1)
            {
                scaleTimer += Time.deltaTime;
                parent.transform.localScale = Vector3.Lerp(origScale, targetScale, scaleTimer / reScaleDuration);
                parent.transform.localPosition = Vector3.Lerp(origPos, targetPos, scaleTimer / reScaleDuration);
                if (parent.transform.localScale == targetScale)
                {
                    scaleTimer = -1;
                    printTime = Time.time + printDelay;
                    messagePanel.GetComponent<AnimateMenu>().Toggle();
                }
            }

            if (printTime != -1 && Time.time >= printTime && !doneTypingMessage)
            {
                printIndex++;
                messageText.GetComponent<TextMeshProUGUI>().text = gameWonMessage.Substring(0, printIndex);
                //play typing sound
                printTime = Time.time + printDelay;
                if (printIndex == gameWonMessage.Length)
                {
                    //printTime = -1;
                    //fighter.GetComponent<Animator>().SetTrigger("TriggerFlyOut");
                    //rollCallTime = Time.time + rollCallDelay;
                    doneTypingMessage = true;
                    printTime = Time.time + rollCallDelay;
                }
            }
            else if (printTime != -1 && Time.time >= printTime && doneTypingMessage)
            {
                //fighter.GetComponent<Animator>().SetTrigger("TriggerFlyOut");
                rollCallTime = Time.time;
                printTime = -1;
            }

            if (rollCallTime != -1 && Time.time > rollCallTime)
            {
                messagePanel.GetComponent<AnimateMenu>().Toggle();
                parent.GetComponent<GameWon>().DoRollCall();
                rollCallFired = true;
            }
        }
    }
}
