using UnityEngine;
using UnityEngine.UI;

public class GazeTrigger : MonoBehaviour
{
    public float gazeTime = 3f; // 需要凝视的时间
    private float timer = 0f;
    private bool triggered = false;
    private GameObject DistortQuad;

    public Camera thisCamera;
    private GameObject MyPlayer;
    public Image fadeImage;
    private void Start()
    {
        DistortQuad = GameObject.Find("扭曲效果");
        MyPlayer = GameObject.Find("MyPlayer");
    }


    void Update()
    {
        if (triggered)
        {
            
            // Fade Out
            fadeImage.GetComponent<Animator>().enabled = true;

            Invoke("TriggerEnd", 0.5f);
            /*this.gameObject.SetActive(false);
            MyPlayer.GetComponent<ThirdPerson>().enabled = true;
            MyPlayer.GetComponent<Animator>().SetBool("Stand", true);*/

            // Fade In
            fadeImage.GetComponent<Animator>().SetBool("IsPlay", true);
            return;
        }

        Ray ray = thisCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0)); // 屏幕中心射线
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            
            if (hit.collider.gameObject.name == "01Y_字画2")
            {
                Debug.Log("注视");
                timer += Time.deltaTime;

                if (timer >= gazeTime)
                {
                    float intensity = 0.1f * timer;
                    if (intensity <= 0.5f)
                    {                       
                        Debug.Log(intensity);
                        DistortQuad.GetComponent<MeshRenderer>().materials[0].SetFloat("_Intensity", intensity);
                        
                    }
                    else
                    {
                        triggered = true;
                    }
                }
            }
            else
            {
                timer = 0f; // 视线移开重置
                DistortQuad.GetComponent<MeshRenderer>().materials[0].SetFloat("_Intensity", 0);
            }
        }
    }

    void TriggerEnd()
    {
        this.gameObject.SetActive(false);
        MyPlayer.GetComponent<ThirdPerson>().enabled = true;
        MyPlayer.GetComponent<Animator>().SetBool("Stand", true);
    }
}
