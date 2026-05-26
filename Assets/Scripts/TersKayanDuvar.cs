using UnityEngine;

public class TersKayanDuvar : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float hiz = 4f;          // Duvarın AŞAĞI kayma hızı
    public float tepeNoktasi = -4f; // Bu Y (yukarı) noktasından TEKRAR DOĞACAK
    public float dipNoktasi = -30.25f; // Bu Y (aşağı) noktasına varınca SİLİNECEK

    void Update()
    {
        // Duvarı sürekli AŞAĞI (Vector3.down) doğru hareket ettir
        transform.Translate(Vector3.down * hiz * Time.deltaTime);

        // Eğer duvar belirlediğimiz dip noktasını (en altı) geçerse...
        if (transform.position.y <= dipNoktasi)
        {
            // Sağ/sol (X) pozisyonunu bozmadan, objeyi direkt tepe noktasına ışınla!
            transform.position = new Vector3(transform.position.x, tepeNoktasi, transform.position.z);
        }
    }

    // Karakter üstüne çıkarsa kayıp düşmesin diye
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Player")
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Player")
        {
            collision.transform.SetParent(null);
        }
    }
}