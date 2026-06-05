using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float moveDistance = 3f; // 移動距離
    public float moveSpeed = 2f;    // 移動速度
    private Vector3 startPos;       // 初期位置
    private int direction = 1;      // 1 = 右, -1 = 左

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // 移動
        transform.Translate(Vector3.right * direction * moveSpeed * Time.deltaTime);

        // 移動距離をチェックして方向を反転
        if (Mathf.Abs(transform.position.x - startPos.x) >= moveDistance)
        {
            direction *= -1;

            // 向きを反転させたい場合（オプション）
            Vector3 localScale = transform.localScale;
            localScale.x *= -1;
            transform.localScale = localScale;
        }
    }
}
