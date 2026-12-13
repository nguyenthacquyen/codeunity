
using UnityEngine;

public class LevelExit : MonoBehaviour
{
    [SerializeField] private int requiredScore = 50;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponent<PlayerController2D>())
            return;

        if (!GameManager.Instance)
            return;

        if (GameManager.Instance.Score >= requiredScore)
        {
            GameManager.Instance.WinLevel();
        }
        else
        {
            Debug.Log("Chua thu thap du dong xu!");
        }
    }
}
