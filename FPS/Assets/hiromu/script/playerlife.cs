using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;  // 最大ライフ
    private int currentHealth;   // 現在のライフ
    public float invincibleTime = 1f;  // 無敵時間（ダメージ後）

    private bool isInvincible = false;  // 無敵状態かどうか
    private float invincibleTimer = 0f;  // 無敵時間のカウントダウン

    void Start()
    {
        currentHealth = maxHealth;  // 初期ライフを最大ライフに設定
    }

    void Update()
    {
        // 無敵時間を管理
        if (isInvincible)
        {
            invincibleTimer -= Time.deltaTime;
            if (invincibleTimer <= 0)
            {
                isInvincible = false;
            }
        }
    }

    // ダメージを受けたときの処理
    public void TakeDamage(int damage)
    {
        if (isInvincible) return;  // 無敵状態の場合はダメージを受けない

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);  // ライフは0未満にならないように

        // 無敵時間を設定
        isInvincible = true;
        invincibleTimer = invincibleTime;

        if (currentHealth <= 0)
        {
            Die();  // ライフが0になったら死亡処理を実行
        }
    }

    // 回復処理
    public void Heal(int healAmount)
    {
        currentHealth += healAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);  // 最大ライフを超えないように
    }

    // 死亡時の処理
    void Die()
    {
        // ここで死亡時の処理を追加（例: ゲームオーバー画面を表示するなど）
        Debug.Log("Player Died!");
    }

    // 現在のライフを取得
    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}
