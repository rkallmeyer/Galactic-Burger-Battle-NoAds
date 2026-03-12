using UnityEngine;
using System.Collections;

public class Flash : MonoBehaviour {

	private float clrTimer = 0;
	private float clrInterval = .01f;
	private int startClr;
	private int endClr;
	private Color[] arrClr = new Color[]{Color.red, Color.yellow, Color.green, Color.cyan, Color.blue, Color.magenta};

	// Use this for initialization
	void Start () {
		startClr = Random.Range (0, arrClr.Length);
		endClr = startClr + 1;
		if (endClr == arrClr.Length) {
			endClr = 0;
		}
	}
	
	// Update is called once per frame
	void Update () {
		GetComponent<Renderer>().material.color = Color.Lerp (arrClr [startClr], arrClr [endClr], clrTimer);
		if (clrTimer < 1) {
			clrTimer += Time.deltaTime / clrInterval;
		} else {
			clrTimer = 0;
			startClr++;
			if(startClr == arrClr.Length){
				startClr = 0;
			}
			endClr = startClr + 1;
			if(endClr == arrClr.Length){
				endClr = 0;
			}
		}
	}
}
