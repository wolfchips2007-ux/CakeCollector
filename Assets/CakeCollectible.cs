
using UnityEngine;

public class CakeCollectible : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Something touched the cake!");

        if (collected) return;

        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player collected a cake!");

            collected = true;

            if (GameManager.Instance == null)
            {
                Debug.LogError("GameManager Instance is NULL!");
                return;
            }

            GameManager.Instance.CollectCake();

            Destroy(gameObject);
        }
    }
}
