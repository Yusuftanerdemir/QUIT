using UnityEngine;
using UnityEngine.SceneManagement; // Sahneler arası geçiş için şart

public class OyunSonuManager : MonoBehaviour
{
    // Tekrar Oyna butonuna basılınca Level 1'i yükler
    public void TekrarOyna()
    {
        // 1. Level'in sahne adının tam olarak "Level1" olduğundan emin ol
        // Veya sahne index numarası 1 ise SceneManager.LoadScene(1); yazabilirsin
        SceneManager.LoadScene("Level1");
    }

    // Ana Menü butonuna basılınca Menü sahnesini yükler
    public void AnaMenuyeDon()
    {
        // Ana menü sahnesinin adının "AnaMenu" olduğunu varsayıyorum
        SceneManager.LoadScene("AnaMenu");
    }
}