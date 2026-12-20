using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PingfengEvent : MonoBehaviour
{
    private bool isPlayerInRange;
    public Camera thisCamera;
    public GameObject DistortQuad1, DistortQuad2;
    private int range = 0;

    public Material DissolveMat;
    public GameObject Player;

    // Start is called before the first frame update
    void Start()
    {
       

    }

    // Update is called once per frame
    void Update()
    {
        if (isPlayerInRange)
        {
            Ray ray = thisCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0)); // 屏幕中心射线
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {

                if (hit.collider.gameObject.name == "pingfeng1" && range == 1)
                {
                    DistortQuad1.GetComponent<MeshRenderer>().materials[0].SetFloat("_Intensity", 0.15f);
                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        Debug.Log("移动屏风1");
                        //Player.GetComponent<Animator>().SetBool("IsPush", true);
                        //Invoke("PlayerStopAni", 1);
                        GameObject.Find("pingfeng1").GetComponent<MeshCollider>().enabled = false;
                        DistortQuad1.transform.parent.GetComponent<Animator>().enabled = true;
                        DistortQuad1.SetActive(false);
                        return;
                    }
                }
                else
                {
                    DistortQuad1.GetComponent<MeshRenderer>().materials[0].SetFloat("_Intensity", 0);
                }

                if (hit.collider.gameObject.name == "pingfeng2" && range == 2)
                {
                    DistortQuad2.GetComponent<MeshRenderer>().materials[0].SetFloat("_Intensity", 0.15f);
                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        Debug.Log("移动屏风2");
                        //Player.GetComponent<Animator>().SetBool("IsPush", true);
                        //Invoke("PlayerStopAni", 1);
                        DistortQuad2.transform.parent.GetComponent<Animator>().enabled = true;
                        GameObject.Find("pingfeng2").GetComponent<MeshCollider>().enabled = false;
                        DistortQuad2.SetActive(false);
                        return;
                    }
                }
                else
                {
                    DistortQuad2.GetComponent<MeshRenderer>().materials[0].SetFloat("_Intensity", 0);
                }
            }
        }
        else
        {
            DistortQuad1.GetComponent<MeshRenderer>().materials[0].SetFloat("_Intensity", 0);
            DistortQuad2.GetComponent<MeshRenderer>().materials[0].SetFloat("_Intensity", 0);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "pingfeng1")
        {
            isPlayerInRange = true;
            range = 1;
        }
        if (other.name == "pingfeng2")
        {
            isPlayerInRange = true;
            range = 2;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.name == "pingfeng1" || other.name == "pingfeng2")
        {
            isPlayerInRange = false;
        }
    }

    void PlayerStopAni()
    {
        Player.GetComponent<Animator>().SetBool("IsPush", false);
    }
}
