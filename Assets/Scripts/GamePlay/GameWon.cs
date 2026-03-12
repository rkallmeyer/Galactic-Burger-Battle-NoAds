using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using TMPro;
using UnityEngine;

public class GameWon : MonoBehaviour
{
    /// <summary>
    /// attached to the fighter model and displayed when the game has been beaten
    /// </summary>
    /// 

    [SerializeField]
    private Material[] bottleMats;
    [SerializeField]
    private GameObject[] baddies;
    [SerializeField]
    private string[] baddyDescriptions;
    [SerializeField]
    private GameObject[] bosses;
    [SerializeField]
    private string[] bossDescriptions;
    [SerializeField]
    private GameObject panelRight;
    [SerializeField]
    private GameObject panelLeft;
    [SerializeField]
    private GameObject panelBoss;
    private bool doingRollCall = false; //are we doing rollcall yet?
    private Vector3 baddyPosRight;
    private Vector3 baddyPosLeft;
    private Vector3 bossPos;
    private int cntFrame = 0;
    private bool doingSetup = false;//are we currently figuring the left and right baddy positions?
    private GameObject rightPanelTmp; //used to locate the display baddy in reference to the panel
    private GameObject leftPanelTmp; //used to locate the display baddy in reference to the panel
    private GameObject bossPanelTmp; //used to locate the display boss in reference to the panel
    private GameWonPanel gameWonPanelRight;
    private GameWonPanel gameWonPanelLeft;
    private GameWonPanel gameWonPanelBoss;
    private float leftStaggerTime = -1; //the time to instantiate the gameWonPanelLeft so that the left and right panels are staggered
    private bool manageRightPanel = false; //do we run Manage() for the right panel?
    private bool manageLeftPanel = false; //do we run Manage() for the left panel?
    private bool manageBossPanel = false; //do we run Manage() for the boss panel?
    private const float leftStaggerDuration = 5;

    // Start is called before the first frame update
    void Start()
    {
        ShipCtrl ship = GameObject.Find("Ship(Clone)").gameObject.GetComponent<ShipCtrl>(); //the player's ship
        transform.Find("fighter/bottle1").GetComponent<Renderer>().material = bottleMats[ship.WeaponType];
        transform.Find("fighter/bottle002").GetComponent<Renderer>().material = bottleMats[ship.WeaponType];
        transform.Find("fighter/bottle003").GetComponent<Renderer>().material = bottleMats[ship.WeaponType];
        if(ship.WeaponNumber == 1)
        {
            transform.Find("fighter/bottle1").gameObject.SetActive(false);
            transform.Find("fighter/bottle003").gameObject.SetActive(false);
        }
        else if(ship.WeaponNumber == 2)
        {
            transform.Find("fighter/bottle002").gameObject.SetActive(false);
        }

        GameObject wonCanvas = GameObject.Find("CanvasGameWon").gameObject;

        rightPanelTmp = (GameObject)Instantiate(panelRight, wonCanvas.transform);
        leftPanelTmp = (GameObject)Instantiate(panelLeft, wonCanvas.transform);
        bossPanelTmp = (GameObject)Instantiate(panelBoss, wonCanvas.transform);
    }

    private void Update()
    {
        if (doingRollCall)
        {
            if (!manageRightPanel && gameWonPanelRight == null)
            {
                GameObject[] baddiesRight = new GameObject[4];
                string[] descRight = new string[4];
                for(int i = 0;i < baddiesRight.Length; i++)
                {
                    baddiesRight[i] = baddies[i * 2];
                    descRight[i] = baddyDescriptions[i * 2];
                }

                gameWonPanelRight = new GameWonPanel(baddiesRight, descRight, panelRight, baddyPosRight);
                manageRightPanel = true;
                leftStaggerTime = Time.time + leftStaggerDuration;
            }
            else if(!manageLeftPanel && gameWonPanelLeft == null && leftStaggerTime != -1 && Time.time > leftStaggerTime)
            {
                GameObject[] baddiesLeft = new GameObject[4];
                string[] descLeft = new string[4];
                int cnt = 1;
                for(int i = 0;i < baddiesLeft.Length; i++) 
                {
                    baddiesLeft[i] = baddies[cnt];
                    descLeft[i] = baddyDescriptions[cnt];
                    cnt += 2;
                }
                gameWonPanelLeft = new GameWonPanel(baddiesLeft, descLeft, panelLeft, baddyPosLeft);
                manageLeftPanel = true;
            }
            
            if(manageRightPanel)
            {
                int intTmp = gameWonPanelRight.Manage();
                if(intTmp == -1)
                {
                    manageRightPanel = false;
                }
            }
            if(manageLeftPanel)
            {
                int intTmp = gameWonPanelLeft.Manage();
                if(intTmp == -1)
                {
                    manageLeftPanel = false;
                    gameWonPanelBoss = new GameWonPanel(bosses, bossDescriptions, panelBoss, bossPos, true);
                    manageBossPanel = true;
                }
            }
            if (manageBossPanel)
            {
                int intTmp = gameWonPanelBoss.Manage();
                if(intTmp == 5)
                {
                    GameObject fighter = transform.Find("fighter").gameObject;
                    fighter.GetComponent<Animator>().SetTrigger("TriggerFlyOut");
                }
                if(intTmp == -1)
                {
                    manageBossPanel = false;
                    GamePlay gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
                    gamePlay.gameOverPanel.GetComponent<AnimateMenu>().Toggle(); //show gameOverPanel
                    TextMeshProUGUI text = gamePlay.gameOverPanel.transform.Find("Panel/TextMessage").gameObject.GetComponent<TextMeshProUGUI>();
                    text.text = "Your final score is " + gamePlay.Score.Value;
                }
            }
        }
        else if(doingSetup && cntFrame > 2) //has to run a couple of frames so the UI has a chance to set up
        {
            GetWorldCoords();
            cntFrame = -1;
            doingRollCall = true;
            doingSetup = false;
        }
        else if(doingSetup && cntFrame != -1)
        {
            cntFrame++;
        }
        
    }

    private void GetWorldCoords()
    {
        GamePlay gamePlay = GameObject.Find("GamePlay").gameObject.GetComponent<GamePlay>();

        //gets screen location of RectTransform in pixels
        Vector3[] worldCorners = new Vector3[4];
        rightPanelTmp.GetComponent<RectTransform>().GetWorldCorners(worldCorners);

        float horzLeft = Camera.main.ScreenToWorldPoint(new Vector3(worldCorners[0].x, 0, 0)).x;
        float vertCenter = Camera.main.ScreenToWorldPoint(rightPanelTmp.GetComponent<RectTransform>().position).y;
        baddyPosRight = new Vector3(gamePlay.Interface.PlayArea.xMin + ((horzLeft - gamePlay.Interface.PlayArea.xMin) / 2), vertCenter, 0);
        Destroy(rightPanelTmp);

        leftPanelTmp.GetComponent<RectTransform>().GetWorldCorners(worldCorners);
        float horzRight = Camera.main.ScreenToWorldPoint(new Vector3(worldCorners[3].x, 0, 0)).x;
        vertCenter = Camera.main.ScreenToWorldPoint(leftPanelTmp.GetComponent<RectTransform>().position).y;
        baddyPosLeft = new Vector3(gamePlay.Interface.PlayArea.xMax - ((gamePlay.Interface.PlayArea.xMax - horzRight) / 2), vertCenter, 0);
        Destroy(leftPanelTmp);

        bossPanelTmp.GetComponent<RectTransform>().GetWorldCorners(worldCorners);
        float top = Camera.main.ScreenToWorldPoint(new Vector3(0, worldCorners[1].y, 0)).y;
        bossPos = new Vector3(0, top, 0);
        Destroy(bossPanelTmp);
    }

    public void DoRollCall()
    {
        doingSetup = true;
    }
}
