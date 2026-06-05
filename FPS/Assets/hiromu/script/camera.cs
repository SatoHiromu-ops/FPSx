using UnityEngine;

public class MouseLookOnly : MonoBehaviour
{
    public float sensitivity = 100f;
    float xRotation = 0f;
    float yRotation = 0f;

    void Start()
    {
        // カーソルを画面中央にロックして非表示に
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        // マウスYで上下視点（X軸回転）
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // 視点が裏返らないように制限

        // マウスXで左右視点（Y軸回転）
        yRotation += mouseX;

        // 回転の適用
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
}
