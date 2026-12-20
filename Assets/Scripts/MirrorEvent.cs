using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MirrorEvent : MonoBehaviour
{
    public Camera MirrorCamera;
    public GameObject MirrorPlane;
    public GameObject Canvas;

    public int click;

    public GameObject Player_Sit_Mirror;
    private Animator PlayerAni;

    public GameObject FirstPlayer;

    public GameObject[] exit;
    // Start is called before the first frame update
    void Start()
    {
        PlayerAni = Player_Sit_Mirror.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (MirrorCamera != null)
            {
                Ray ray = MirrorCamera.ScreenPointToRay(Input.mousePosition);

                if (Physics.Raycast(ray, out var hit))
                {
                    //Debug.Log(hit.transform.name);

                    if (hit.transform.name == "SM_Mirror_Brass" && click == 0)
                    {

                        click = 1;
                        this.GetComponent<Animator>().enabled = true;
                        MirrorPlane.transform.localPosition = new Vector3(0.21f, 0.212f, 0.992f);
                        MirrorPlane.transform.localRotation = Quaternion.Euler(-90f, 0f, -7.548f);
                        Canvas.SetActive(true);
                        GameObject.Find("00B_桌1").layer = LayerMask.NameToLayer("Player");
                        GameObject.Find("00C_桌2").layer = LayerMask.NameToLayer("Player");
                    }
                    else if (hit.transform.name == "SM_Mirror_Brass" && click == 1) //Pose: 低头到抬头
                    {
                        exit[0].SetActive(false);
                        exit[1].SetActive(true);
                        click = 2;
                        PlayerAni.SetBool("State", true);
                    }
                    else if (hit.transform.name == "SM_Mirror_Brass" && click == 2) //抬头到举手
                    {
                        exit[1].SetActive(false);
                        exit[2].SetActive(true);
                        click = 3;
                        Player_Sit_Mirror.SetActive(false);
                        GameObject.Find("00D_桌3").layer = LayerMask.NameToLayer("Player");
                        this.transform.GetChild(0).gameObject.SetActive(true);

                    }
                    else if (hit.transform.name == "SM_Mirror_Brass" && click == 3) //举手到低头
                    {
                        exit[2].SetActive(false);
                        exit[0].SetActive(true);
                        click = 1;
                        Player_Sit_Mirror.SetActive(true);
                        GameObject.Find("00D_桌3").layer = LayerMask.NameToLayer("Default");
                        this.transform.GetChild(0).gameObject.SetActive(false);
                    }

                    if (hit.transform.CompareTag("ExitButton"))
                    {
                        GameObject.Find("EventMirror").SetActive(false);

                        GameObject.Find("00B_桌1").layer = LayerMask.NameToLayer("Default");
                        GameObject.Find("00C_桌2").layer = LayerMask.NameToLayer("Default");
                        GameObject.Find("00D_桌3").layer = LayerMask.NameToLayer("Default");

                        GameObject.Find("MyPlayer").SetActive(false);
                        FirstPlayer.SetActive(true);
                    }
                }
            }
        }
    }
}
