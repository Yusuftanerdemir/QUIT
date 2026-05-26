using UnityEngine;

public class AsansorBlok : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float hiz = 2f;      // Ne kadar hızlı inip çıkacak?
    public float mesafe = 3f;   // Ne kadar uzağa (yukarı/aşağı) gidecek?

    private float baslangicY;

    void Start()
    {
        // Oyun başladığında bloğun ilk durduğu yeri aklında tutar
        baslangicY = transform.position.y;
    }

    void Update()
    {
        // Sinüs dalgası (Mathf.Sin) kullanarak yumuşak bir yukarı/aşağı hareket sağlarız
        float yeniY = baslangicY + Mathf.Sin(Time.time * hiz) * mesafe;
        
        // Bloğun yeni pozisyonunu uygula (X ve Z aynı kalıyor, sadece Y değişiyor)
        transform.position = new Vector3(transform.position.x, yeniY, transform.position.z);
    }
}