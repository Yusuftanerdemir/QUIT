using UnityEngine;

public class DusmanKulesi : MonoBehaviour
{
    public GameObject mermiPrefab; 
    public Transform atisNoktasi; 
    public float atisAraligi = 2f; 

    [Header("Atış Yönü (-1 Sola, 1 Sağa)")]
    public float atisYonu = -1f; // YENİ: Düşmanın nereye sıkacağını editörden seçeceğiz

    private float zamanlayici;

    void Update()
    {
        zamanlayici += Time.deltaTime;

        if (zamanlayici >= atisAraligi)
        {
            AtesEt();
            zamanlayici = 0f; 
        }
    }

    void AtesEt()
    {
        // 1. Mermiyi sahnede oluştur ve 'yeniMermi' adında geçici bir hafızaya al
        GameObject yeniMermi = Instantiate(mermiPrefab, atisNoktasi.position, Quaternion.identity);
        
        // 2. O merminin içindeki "Mermi" kodunu bul ve yönünü bu düşmanın yönüne eşitle!
        yeniMermi.GetComponent<Mermi>().yon = atisYonu;
    }
}