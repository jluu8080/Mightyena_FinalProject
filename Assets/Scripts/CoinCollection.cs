using UnityEngine;
using TMPro;

public class CoinCollector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    /*
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    */

    public int coinsCollected = 0;
    public TextMeshProUGUI coinText;

    public AudioClip coinSound;
    private AudioSource audioSource;

    void Start()
    {
        // Try to grab an AudioSource if one exists
        audioSource = GetComponent<AudioSource>();
        // If none found, add one
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }


    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Collectible"))
        {

            coinsCollected++;
            Destroy(other.gameObject);
            coinText.text = "Coins: " + coinsCollected;

            if (coinSound != null)
            {
                audioSource.PlayOneShot(coinSound);
            }
        }

    }
}

