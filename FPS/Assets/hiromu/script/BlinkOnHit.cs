using UnityEngine;
using System.Collections;

public class BlinkOnHit : MonoBehaviour
{
    private Renderer rend;
    private Color originalColor;
    private bool isBlinking = false;

    [Header("Blink Settings")]
    public Color blinkColor = Color.red;
    public float blinkDuration = 1.0f;
    public float blinkInterval = 0.1f;

    [Header("Target Settings")]
    public string targetTag = "Enemy"; // プレハブに付けるタグ

    void Start()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
    }

    void OnCollisionEnter(Collision collision)
    {
        // 指定したタグのプレハブに当たった時だけ
        if (collision.gameObject.CompareTag(targetTag))
        {
            if (!isBlinking)
            {
                StartCoroutine(Blink());
            }
        }
    }

    private IEnumerator Blink()
    {
        isBlinking = true;

        float timer = 0f;
        bool toggle = false;

        while (timer < blinkDuration)
        {
            rend.material.color = toggle ? blinkColor : originalColor;
            toggle = !toggle;

            yield return new WaitForSeconds(blinkInterval);
            timer += blinkInterval;
        }

        // 元の色に戻す
        rend.material.color = originalColor;
        isBlinking = false;
    }
}