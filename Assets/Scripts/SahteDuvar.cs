using UnityEngine;

public class SahteDuvar : MonoBehaviour
{
    [Header("Açılacak Gizli Yol Grubu")]
    public GameObject gizliYolGrubu; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Duvara (yani bu koda sahip objeye) değen şey Karakter mi?
        if (collision.gameObject.name == "Player")
        {
            // 1. Arkadaki gizli yolu aktif et (Görünür yap)
            if (gizliYolGrubu != null)
            {
                gizliYolGrubu.SetActive(true);
            }

            // 2. Bu duvar parçasını (ortadaki duvarı) yok et!
            Destroy(gameObject); 
        }
    }
}