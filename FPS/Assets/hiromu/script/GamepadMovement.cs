using UnityEngine;
using UnityEngine.InputSystem;

public class GamepadMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Gamepad gamepad;

    void Update()
    {
        // 現在接続されているGamepadを取得
        gamepad = Gamepad.current;
        if (gamepad == null) return;

        // 左スティックの入力値を取得
        Vector2 stickInput = gamepad.leftStick.ReadValue();

        Vector3 movement = new Vector3(stickInput.x, 0, stickInput.y);
        transform.Translate(movement * moveSpeed * Time.deltaTime, Space.World);
    }
}
