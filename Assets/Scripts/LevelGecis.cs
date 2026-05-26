using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video; 

public class LevelGecis : MonoBehaviour
{
    [Header("Video Ayarları")]
    public VideoPlayer videoOynatici;
    public float beklemeSuresi = 1.2f; 

    [Header("Geçiş Ayarları")]
    // YENİ: Artık Unity editöründen gidilecek bölümün adını sen yazacaksın
    public string gidilecekSahneAdi; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player")
        {
            GetComponent<Collider2D>().enabled = false;
            StartCoroutine(VideoOynatVeGec());
        }
    }

    IEnumerator VideoOynatVeGec()
    {
        if (videoOynatici != null)
        {
            videoOynatici.Play();
        }

        yield return new WaitForSeconds(beklemeSuresi);

        // YENİ: Otomatik geçmek yerine, senin yazdığın sahneyi arayıp bulacak ve açacak
        SceneManager.LoadScene(gidilecekSahneAdi);
    }
}