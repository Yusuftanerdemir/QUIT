using UnityEngine;

public class YercekimiButonu : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D temas)
    {
        if (temas.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = temas.GetComponent<Rigidbody2D>();
            
            if (rb != null)
            {
                // Yerçekimini tersine çevirir
                rb.gravityScale *= -1;
                
                // Karakteri görsel olarak ters çevirir
                Vector3 yeniScale = temas.transform.localScale;
                yeniScale.y *= -1;
                temas.transform.localScale = yeniScale;
                
                // BOM! Obje silinmez, sadece görünmez ve dokunulmaz olur (Uyku moduna geçer)
                gameObject.SetActive(false); 
            }
        }
    }

    // Karakter başa döndüğünde bu butonları tekrar uyandırmak için kullanacağımız kod
    public void ButonuSifirla()
    {
        gameObject.SetActive(true);
    }
}