using UnityEngine;

public class FakeKapi : MonoBehaviour
{
    [Header("Açılacak Gerçek Kapı")]
    public GameObject gercekKapi;

    void Start()
    {
        TrolluSifirla(); // Oyun başladığında da aynı sıfırlamayı yapsın
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player")
        {
            if (gercekKapi != null)
            {
                gercekKapi.SetActive(true);
            }
            gameObject.SetActive(false); 
        }
    }

    // YENİ: Dışarıdan tetiklendiğinde her şeyi eski haline getiren fonksiyon
    public void TrolluSifirla()
    {
        // Gerçek kapıyı tekrar gizle
        if (gercekKapi != null)
        {
            gercekKapi.SetActive(false);
        }
        
        // Bu sahte kapıyı (kendisini) tekrar görünür yap
        gameObject.SetActive(true); 
    }
}