using UnityEngine;

public class Bullet2 : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        // ‰½‚©‚É“–‚½‚Á‚½‚ç’e‚ğÁ‚·
        Destroy(gameObject);
    }
}
