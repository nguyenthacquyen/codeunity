using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int value = 10;
    [SerializeField] private AudioClip collectSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponent<PlayerController2D>()) return;
        if (GameManager.Instance) GameManager.Instance.AddScore(value);
        if (collectSound) AudioSource.PlayClipAtPoint(collectSound, transform.position);
        Destroy(gameObject);
    }
}
