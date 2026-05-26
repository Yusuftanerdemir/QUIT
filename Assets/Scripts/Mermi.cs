using UnityEngine;

public class Mermi : MonoBehaviour
{
    public float hiz = 10f;
    public float yon = -1f; // -1 Sola, 1 Sağa
    
    [Header("Menzil Ayarı")]
    public float yokOlmaSuresi = 3f; // YENİ: Artık bu süreyi Unity'den değiştirebilirsin

    void Start()
    {
        // Mermi senin belirlediğin saniye kadar uçtuktan sonra silinsin
        Destroy(gameObject, yokOlmaSuresi);
    }

    void Update()
    {
        transform.Translate(new Vector3(yon * hiz * Time.deltaTime, 0, 0));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerController>().BasaDon();
            Destroy(gameObject);
        }
    }
}