using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI; // Butonları kodla tetiklemek için şart

public class GamepadOnay : MonoBehaviour
{
    void Update()
    {
        // Gamepad'deki A (Xbox), X (PlayStation) veya zıplama tuşuna basılırsa
        // (Bütün gamepad ihtimallerini kapsamak için birkaç tuş ekledim)
        if (Input.GetKeyDown(KeyCode.JoystickButton0) || Input.GetButtonDown("Jump"))
        {
            // O an arayüzde hangi objenin üzerinde (seçili) olduğumuzu bul
            GameObject seciliObje = EventSystem.current.currentSelectedGameObject;

            if (seciliObje != null)
            {
                // Seçili obje gerçekten bir "Buton" mu diye kontrol et
                Button seciliButon = seciliObje.GetComponent<Button>();
                
                if (seciliButon != null)
                {
                    // Tıpkı Enter'a veya fareyle sol tıkla basılmış gibi butonu çalıştır!
                    seciliButon.onClick.Invoke(); 
                }
            }
        }
    }
}