using UnityEngine;

public class Level10Diken : MonoBehaviour
{
    // Diken "Is Trigger" olduğu için OnTriggerEnter2D kullanıyoruz
    private void OnTriggerEnter2D(Collider2D temas)
    {
        // Dikene çarpan şeyin Tag'i "Player" ise
        if (temas.gameObject.CompareTag("Player"))
        {
            // Çarpan objenin içindeki PlayerController kodunu bul
            PlayerController oyuncu = temas.GetComponent<PlayerController>();
            
            if (oyuncu != null)
            {
                // Karakterin kendi BasaDon fonksiyonunu tetikle!
                oyuncu.BasaDon();
            }
        }
    }
}