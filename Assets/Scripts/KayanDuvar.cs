using UnityEngine;

public class KayanDuvar : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float hiz = 4f;          // Duvarın yukarı kayma hızı
    public float tepeNoktasi = 10f; // Bu Y (yukarı) noktasına varınca silinecek
    public float dipNoktasi = -10f; // Tepeye varan duvar bu Y (aşağı) noktasından tekrar doğacak

    void Update()
    {
        // Duvarı sürekli yukarı doğru hareket ettir
        transform.Translate(Vector3.up * hiz * Time.deltaTime);

        // Eğer duvar belirlediğimiz tepe noktasını geçtiyse...
        if (transform.position.y >= tepeNoktasi)
        {
            // Sağ/sol (X) pozisyonunu bozmadan, objeyi direkt dip noktasına ışınla!
            transform.position = new Vector3(transform.position.x, dipNoktasi, transform.position.z);
        }
    }

    // Olur da karakter duvarın ÜSTÜNE çıkarsa kayıp düşmesin diye (Asansör mantığı)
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