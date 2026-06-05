using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Move Settings")]
    public float moveSpeed = 5f;       // WASD移動速度
    public float mouseSensitivity = 2f; // マウス感度

    [Header("Camera")]
    public Camera playerCamera;

    float xRotation = 0f;

    void Start()
    {
        // マウスカーソルを画面中央に固定＆非表示
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Look();
        Move();
    }

    // ---- 視点（マウス）操作 ----
    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // 上下回転（カメラ）
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 左右回転（プレイヤー本体）
        transform.Rotate(Vector3.up * mouseX);
    }

    // ---- WASD移動 ----
    void Move()
    {
        float x = Input.GetAxis("Horizontal"); // A,D
        float z = Input.GetAxis("Vertical");   // W,S

        Vector3 move = transform.right * x + transform.forward * z;
        transform.position += move * moveSpeed * Time.deltaTime;
    }
}
