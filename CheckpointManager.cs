using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static Vector3 LastCheckpoint { get; private set; }

    private void Awake() { LastCheckpoint = transform.position; }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponent<PlayerController2D>()) return;
        LastCheckpoint = transform.position;
    }
}
