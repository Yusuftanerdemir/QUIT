using UnityEngine;
using UnityEngine.SceneManagement; 
using UnityEngine.EventSystems; // BÜYÜK SIR BURADA! Klavye/Gamepad kontrolü için şart.

public class PauseMenuManager : MonoBehaviour
{
    [Header("Menü Paneli")]
    public GameObject pauseMenuPanel; 

    [Header("İlk Seçilecek Buton (Klavye/Gamepad)")]
    public GameObject ilkPauseButonu; // YENİ: Menü açılınca direkt seçilecek buton (Örn: Devam Et)

    private bool oyunDurduMu = false;

   void Update()
    {
        // Bütün popüler gamepad Start/Options tuşlarını kapsar (Xbox: 7, PS: 9, Yan Sanayi: 6)
        if (Input.GetKeyDown(KeyCode.Escape) || 
            Input.GetKeyDown(KeyCode.JoystickButton7) || 
            Input.GetKeyDown(KeyCode.JoystickButton9) || 
            Input.GetKeyDown(KeyCode.JoystickButton6))
        {
            if (oyunDurduMu)
            {
                DevamEt(); 
            }
            else
            {
                Durdur(); 
            }
        }
    }

    // --- BUTONLARA BAĞLAYACAĞIMIZ FONKSİYONLAR ---

    public void DevamEt()
    {
        pauseMenuPanel.SetActive(false); // Menüyü gizle
        Time.timeScale = 1f; // Zamanı normal akışına döndür
        oyunDurduMu = false;

        // Oyuna dönünce imleç hafızasını temizle ki arkada görünmez bir buton seçili kalmasın
        EventSystem.current.SetSelectedGameObject(null); 
    }

    public void Durdur()
    {
        pauseMenuPanel.SetActive(true); // Menüyü göster
        Time.timeScale = 0f; // Zamanı durdur
        oyunDurduMu = true;

        // SİHİRLİ DOKUNUŞ: Menü açıldığı an imleci ilk butona (Devam Et) fırlat!
        EventSystem.current.SetSelectedGameObject(null);
        if (ilkPauseButonu != null)
        {
            EventSystem.current.SetSelectedGameObject(ilkPauseButonu);
        }
    }

    public void AnaMenuyeDon()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("AnaMenu"); 
    }

    public void OyundanCik()
    {
        Application.Quit();
        Debug.Log("Oyundan Çıkıldı!"); 
    }
}