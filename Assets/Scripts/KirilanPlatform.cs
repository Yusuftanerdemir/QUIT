using System.Collections;
using UnityEngine;

public class KirilanPlatform : MonoBehaviour
{
    [Header("Platform Ayarları")]
    public float kirilmaSuresi = 3f;    
    public float geriGelmeSuresi = 2f;  

    private SpriteRenderer gorunum;
    private Collider2D fizik;
    private bool dokunulduMu = false;
    private Animator anim;

    void Start()
    {
        gorunum = GetComponent<SpriteRenderer>();
        fizik = GetComponent<Collider2D>();
        anim = GetComponent<Animator>(); 
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Player" && !dokunulduMu)
        {
            dokunulduMu = true; 
            // Karaktere değdiğinde direkt sayacı başlatıyoruz, animasyon yok!
            StartCoroutine(KirilmaSistemi());
        }
    }

    IEnumerator KirilmaSistemi()
    {
        // 1. Karakter üstüne bastı, ayarladığın süre (örn 3 saniye) uslu uslu bekle
        yield return new WaitForSeconds(kirilmaSuresi);

        // 2. SÜRE BİTTİ! Tam kırılacağı an Glitch animasyonunu başlat!
        if (anim != null)
        {
            anim.SetTrigger("GlitchBasla");
        }

        // 3. O Glitch animasyonunu gözümüzün görebilmesi için çok kısa (0.2 saniye) bekle
        // Eğer beklemezsek görünmez olduğu için glitch'i fark edemeyiz.
        yield return new WaitForSeconds(0.2f);

        // 4. Platformu altından çek (Gizle)
        gorunum.enabled = false;
        fizik.enabled = false;

        // 5. Geri gelmesini bekle
        yield return new WaitForSeconds(geriGelmeSuresi);

        // 6. Platformu Onar ve Normal resmine döndür
        gorunum.enabled = true;
        fizik.enabled = true;
        dokunulduMu = false; 

        if (anim != null)
        {
            anim.SetTrigger("NormaleDon");
        }
    }
}