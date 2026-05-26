using UnityEngine;

public class BilgiPaneli : MonoBehaviour
{
    void Start()
    {
        // Bölüm başlar başlamaz zamanı tamamen durdur (Karakter, düşmanlar, her şey donar)
        Time.timeScale = 0f; 
    }

    public void OyunuBaslat()
    {
        // Butona basıldığında zamanı normal akışına (1) geri döndür
        Time.timeScale = 1f;
        
        // Bu paneli ekrandan tamamen gizle
        gameObject.SetActive(false); 
    }
}