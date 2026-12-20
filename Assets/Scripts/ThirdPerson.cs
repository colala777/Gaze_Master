using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPerson: MonoBehaviour
{
    public GameObject targetEvent;
    private bool isPlayerInRange;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;

    private float Gravity = -20f;
    private Vector3 velocity = Vector3.zero;

    private CharacterController controller;
    private Animator PlayerAni;
    private bool isGrounded;

    // Use this for initialization
    void Start()
    {
        controller = GetComponent<CharacterController>();
        //Cursor.lockState = CursorLockMode.Locked;
        PlayerAni = this.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // 地面检测
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // 获取输入
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        var move = transform.forward * moveSpeed * vertical * Time.deltaTime;

        // 应用移动
        controller.Move(move);

        // 应用重力
        velocity.y += Gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        transform.Rotate(Vector3.up, horizontal * rotationSpeed);

        // 跳跃
        /*if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }*/

        if (horizontal != 0 || vertical != 0)
        {
            PlayerAni.SetBool("isWalk", true);
        }
        else
        {
            PlayerAni.SetBool("isWalk", false);  //人物待机动画
        }

        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            targetEvent.gameObject.SetActive(true);
            this.GetComponent<ThirdPerson>().enabled = false;
            GameObject.Find("Table_TriggerScale").GetComponent<BoxCollider>().enabled = false;
        }
    }
         

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Table_TriggerScale") 
        {
            isPlayerInRange = true;
            // 显示UI提示（可选）
            Debug.Log("按E切换至镜子视角");
        }
    }

    void OnTriggerExit(Collider other)
    {
       if (other.name == "Table_TriggerScale")
       {
           isPlayerInRange = false;
        }
    }
}
