using UnityEngine;

public class PlayerHealthWithArmor : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    public int armor = 20;  // アーマー値（ダメージ軽減値）

    void Start()
    {
        currentHealth = maxHealth;
    }

    // ダメージを受けるメソッド
    public void TakeDamage(int damage)
    {
        // アーマーでダメージを軽減
        int damageAfterArmor = damage - armor;
        if (damageAfterArmor < 0)
        {
            damageAfterArmor = 0;  // ダメージは0未満にならない
        }

        currentHealth -= damageAfterArmor;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log($"Damage: {damage}, Armor: {armor}, Damage After Armor: {damageAfterArmor}, Current Health: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player Died!");
        // 死亡時の処理をここに書く
    }

    // 回復メソッド（オプション）
    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    }

    // 現在のHPを取得
    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}
