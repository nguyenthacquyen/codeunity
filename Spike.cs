
using UnityEngine;

public class Spike : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController2D player =
            other.GetComponent<PlayerController2D>();

        if (player)
        {
            player.TakeDamage();
        }
    }
}
