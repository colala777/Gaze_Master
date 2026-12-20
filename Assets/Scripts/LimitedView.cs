using UnityEngine;

public class LimitedView : MonoBehaviour
{
    public float sensitivity = 2f;      // 鼠标灵敏度
    public float limitX = 30f;          // 左右最大角度
    public float limitY = 15f;          // 上下最大角度
    public float returnSpeed = 2f;      // 自动回中速度

    private Vector2 currentRotation;
    private Quaternion defaultRotation;

    void Start()
    {
        defaultRotation = transform.localRotation; // 记录初始角度
        //Cursor.lockState = CursorLockMode.Locked;  // 锁定鼠标
    }

    void Update()
    {
        // 鼠标输入
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        currentRotation.x += mouseX;
        currentRotation.y -= mouseY;

        // 限制角度范围
        currentRotation.x = Mathf.Clamp(currentRotation.x, -limitX, limitX);
        currentRotation.y = Mathf.Clamp(currentRotation.y, -limitY, limitY);

        // 应用旋转
        Quaternion targetRotation = defaultRotation * Quaternion.Euler(currentRotation.y, currentRotation.x, 0);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, Time.deltaTime * 10f);

        // 如果鼠标不动 → 自动回中
        if (Mathf.Abs(mouseX) < 0.01f && Mathf.Abs(mouseY) < 0.01f)
        {
            currentRotation = Vector2.Lerp(currentRotation, Vector2.zero, Time.deltaTime * returnSpeed);
        }
    }
}
