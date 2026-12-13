
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 2f;

    private Transform target;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        target = pointB;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (!pointA || !pointB || !target)
            return;

        // Quay mat theo huong di chuyen
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX =
                target.position.x > transform.position.x;
        }

        // Di chuyen tuan tra
        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        // Doi huong khi den dich
        if (Vector2.Distance(
            transform.position, target.position) < 0.08f)
        {
            target = target == pointA ? pointB : pointA;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController2D player =
            collision.collider.GetComponent<PlayerController2D>();

        if (player)
            player.TakeDamage();
    }
}
