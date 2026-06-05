using UnityEngine;
using TMPro;

public class HitCounter : MonoBehaviour
{
    public TextMeshProUGUI hitText; // UI‚ÌText(TMP)
    private int hitCount = 0;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            hitCount++;
            UpdateText();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            hitCount++;
            UpdateText();
        }
    }

    void UpdateText()
    {
        if (hitText != null)
            hitText.text = "Hits: " + hitCount;
    }
}
