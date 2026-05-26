using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems; // BÜYÜK SIR BURADA! Klavye/Gamepad kontrolü için şart.

public class MenuKontrol : MonoBehaviour
{
    [Header("Paneller")]
    public GameObject anaMenuPanel;     
    public GameObject levelSecimPanel;  

    [Header("İlk Seçilecek Butonlar (Klavye/Gamepad İçin)")]
    public GameObject ilkAnaMenuButonu;    // Menü açılınca seçilecek buton (Örn: Oyuna Başla)
    public GameObject ilkLevelSecimButonu; // Level paneline girince seçilecek buton (Örn: Level 1)

    void Start()
    {
        // Oyun ilk başladığında Ana Menüdeki ilk butonu zorla seçili hale getir
        EventSystem.current.SetSelectedGameObject(null); // Önce hafızayı temizle
        EventSystem.current.SetSelectedGameObject(ilkAnaMenuButonu);
    }

    public void OyunaBasla()
    {
        SceneManager.LoadScene("Level1");
    }

    public void OyundanCik()
    {
        Application.Quit();
    }

    // Bölüm Seç butonuna basınca çalışır
    public void LevelSecimEkraniniAc()
    {
        anaMenuPanel.SetActive(false); 
        levelSecimPanel.SetActive(true); 

        // SİHİRLİ DOKUNUŞ: Level paneli açılınca imleci Level 1 butonuna fırlat!
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(ilkLevelSecimButonu);
    }

    // Geri Dön butonuna basınca çalışır
    public void AnaMenuyeGeriDon()
    {
        levelSecimPanel.SetActive(false); 
        anaMenuPanel.SetActive(true); 

        // Geri dönünce imleci tekrar Ana Menüdeki (Örn: Bölüm Seç) butonuna fırlat!
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(ilkAnaMenuButonu);
    }

    // Level butonlarına basınca çalışır
    public void LevelYukle(string levelAdi)
    {
        SceneManager.LoadScene(levelAdi);
    }
}