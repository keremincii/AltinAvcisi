using UnityEngine;

public class Coin : MonoBehaviour
{
    public GameObject collectEffect;   // PARTİKÜL: parıltı prefabı

    // TRIGGER: oyuncu altına değince çalışır
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Instantiate(collectEffect, transform.position, Quaternion.identity);
        FindAnyObjectByType<GameManager>().AddCoin();
        Destroy(gameObject);
    }
}
