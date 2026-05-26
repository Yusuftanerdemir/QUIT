using System.Collections;
using UnityEngine;

public class GlitchPlatform : MonoBehaviour
{
    [Header("Zaman Ayarları (Saniye)")]
    public float gorunurKalmaSuresi = 2f;  // Platform ne kadar süre var olacak
    public float kaybolmaSuresi = 1.5f;    // Platform ne kadar süre görünmez olacak

    private BoxCollider2D platformCollider;
    private SpriteRenderer platformGorsel;
    
    // --- YENİ: Animasyon Beyni ---
    private Animator anim;

    void Start()
    {
        platformCollider = GetComponent<BoxCollider2D>();
        platformGorsel = GetComponent<SpriteRenderer>();
        
        // --- YENİ: Vücuttaki beyni koda tanıtıyoruz ---
        anim = GetComponent<Animator>();

        // Oyun başlar başlamaz platformun yanıp sönme döngüsünü başlat
        StartCoroutine(PlatformDongusu());
    }

    IEnumerator PlatformDongusu()
    {
        while (true) // Sonsuz döngü: Oyun bitene kadar tekrarla
        {
            // --- 1. AŞAMA: PLATFORM VAR ---
            platformCollider.enabled = true; // Üstüne basılabilir
            platformGorsel.enabled = true;   // Gözle görülebilir
            
            // Platform geri geldiğinde uslu haline dönsün
            if (anim != null)
            {
                anim.SetTrigger("NormaleDon");
            }

            // Toplam süreden 0.2 saniye çıkarıp bekliyoruz (Son anı glitch'e ayırmak için)
            float normalBekleme = Mathf.Max(0, gorunurKalmaSuresi - 0.2f);
            yield return new WaitForSeconds(normalBekleme); 

            // --- TAM KAYBOLMADAN ÖNCE GLITCH EFEKTİ! ---
            if (anim != null)
            {
                anim.SetTrigger("GlitchBasla");
            }
            yield return new WaitForSeconds(0.2f); // Glitch'in görünmesi için o ayırdığımız 0.2 saniye

            // --- 2. AŞAMA: PLATFORM KAYBOLDU ---
            platformCollider.enabled = false; // İçinden düşülür
            platformGorsel.enabled = false;   // Görünmez olur
            yield return new WaitForSeconds(kaybolmaSuresi); // Bekle
        }
    }
}