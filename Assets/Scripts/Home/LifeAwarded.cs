using UnityEngine;

public class LifeAwarded : MonoBehaviour
{
    public void Close()
    {
        Debug.Log("LifeAwarded.Close() - Destroy");
        //GameObject goTmp = GameObject.Find("empty");
        //Home home = goTmp.GetComponent<Home>();
        //home.CloseAdAwardedPanel();
        Destroy(gameObject);
    }
}
