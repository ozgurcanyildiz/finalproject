using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 10;
    [SerializeField] private GameObject coinEffect;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.AddScore(coinValue);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX("Coin");
            if (coinEffect != null)
            {
                Instantiate(coinEffect, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}