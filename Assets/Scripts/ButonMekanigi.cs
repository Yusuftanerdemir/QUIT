using UnityEngine;

public class ButonMekanigi : MonoBehaviour
{
    [Header("Yok Edilecek Engel")]
    public GameObject kapidakiEngel; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player")
        {
            // 1. Kapının önündeki engeli GİZLE (Destroy kullanmıyoruz!)
            if (kapidakiEngel != null)
            {
                kapidakiEngel.SetActive(false);
            }

            // 2. Butonu GİZLE 
            gameObject.SetActive(false); 
        }
    }

    // --- YENİ EKLENEN SIFIRLAMA FONKSİYONU ---
    public void SistemiSifirla()
    {
        // Engeli geri getir (Duvar kapansın)
        if (kapidakiEngel != null)
        {
            kapidakiEngel.SetActive(true);
        }

        // Butonu (Kendisini) geri getir
        gameObject.SetActive(true);
    }
}