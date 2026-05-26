using UnityEngine;

public class CheckpointButonu : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D temas)
    {
        // Değen şey karakter ise
        if (temas.gameObject.CompareTag("Player"))
        {
            PlayerController oyuncu = temas.GetComponent<PlayerController>();
            
            if (oyuncu != null)
            {
                // BOM! Karakterin "başa dön" noktasını bu butonun olduğu yer yapıyoruz.
                oyuncu.CheckpointGuncelle(transform.position);
                
                // Karakter ölünce bir daha geri GELMEMESİ için Destroy ile kalıcı olarak yok ediyoruz.
                Destroy(gameObject);
            }
        }
    }
}