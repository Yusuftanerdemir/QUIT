using UnityEngine;

public class HareketliZemin : MonoBehaviour
{
    [Header("Ayarlar")]
    public float hiz = 3f;
    public Transform solNokta; // Platformun gideceği en sol yer
    public Transform sagNokta; // Platformun gideceği en sağ yer

    private Vector3 hedefNokta;

    void Start()
    {
        // Başlangıçta sağa doğru gitmeye başlasın
        hedefNokta = sagNokta.position; 
    }

    void Update()
    {
        // Platformu hedefe doğru hareket ettir
        transform.position = Vector3.MoveTowards(transform.position, hedefNokta, hiz * Time.deltaTime);

        // Hedefe vardıysa, yönü tersine çevir
        if (Vector3.Distance(transform.position, sagNokta.position) < 0.1f)
        {
            hedefNokta = solNokta.position;
        }
        else if (Vector3.Distance(transform.position, solNokta.position) < 0.1f)
        {
            hedefNokta = sagNokta.position;
        }
    }

    // Karakter üstüne atladığında kayıp düşmemesi için platforma yapıştırıyoruz
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    // Karakter zıplayıp ayrıldığında yapışkanlığı bırakıyoruz
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}