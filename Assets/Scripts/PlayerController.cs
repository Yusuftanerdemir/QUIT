using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float hareketHizi = 8f;
    public float ziplamaGucu = 12f;
    [Range(0f, 1f)] public float ziplamaKesmeCarpani = 0.5f; // YENİ: Tuşu bırakınca zıplamayı frenleme oranı

    public float duvarKaymaHizi = 2f;

    [Header("Zemin ve Duvar Algılama")]
    public Transform ayakPozisyonu;
    public float sensorYaricapi = 0.2f;
    public LayerMask zeminLayeri;

    [Header("Duvar Zıplaması")]
    public float duvarZiplamaGucuX = 8f;
    public float duvarZiplamaGucuY = 12f;
    public int maksimumDuvarZiplamasi = 1;

    [Header("Ölüm Ayarları")]
    public float dusmeSiniri = -15f; 
    public float yukselmeSiniri = 20f; 

    private Rigidbody2D rb;
    private Animator anim;
    
    private float yatayHareket;
    private bool yerdeMi;
    private bool duvardaMi;
    private bool sagaBakiyor = true; 
    private int kalanDuvarZiplamasi;

    // Başlangıç noktasını hafızada tutacak değişken
    private Vector3 baslangicNoktasi; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        
        // Oyun başladığında karakterin olduğu yeri "Başlangıç" olarak kaydet
        baslangicNoktasi = transform.position; 
    }

    void Update()
    {
        // AŞAĞI DÜŞEREK ÖLME KONTROLÜ - Artık sahneyi yenilemiyor, direkt başa ışınlıyor
        if (transform.position.y < dusmeSiniri || transform.position.y > yukselmeSiniri)
        {
            BasaDon();
        }

        yatayHareket = Input.GetAxisRaw("Horizontal");

        if (ayakPozisyonu != null)
        {
            yerdeMi = Physics2D.OverlapCircle(ayakPozisyonu.position, sensorYaricapi, zeminLayeri);
        }
        duvardaMi = GetComponent<Collider2D>().IsTouchingLayers(zeminLayeri) && !yerdeMi;

        // Yerçekimi yönünü buraya aldık ki hem zıplarken hem frenlerken kullanabilelim
        float yercekimiYonu = Mathf.Sign(rb.gravityScale);

        // ZIPLAMA BAŞLANGICI
        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (yerdeMi)
            {
                // Zıplama gücünü yerçekimi yönüyle çarpıyoruz
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, ziplamaGucu * yercekimiYonu);
            }
            else if (duvardaMi && kalanDuvarZiplamasi > 0)
            {
                float ziplamaYonu = sagaBakiyor ? -1f : 1f; 
                // Duvar zıplamasının Y eksenini de yerçekimi yönüyle çarpıyoruz ki tavanda da çalışsın
                rb.linearVelocity = new Vector2(ziplamaYonu * duvarZiplamaGucuX, duvarZiplamaGucuY * yercekimiYonu);
                kalanDuvarZiplamasi--;
                KarakteriDondur(); 
            }
        }

        // --- YENİ: ZIPLAMAYI KESME (Az basarsan az, çok basarsan çok zıplama) ---
        // Eğer tuşlardan birinden elini çekersen
        if (Input.GetButtonUp("Jump") || Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.UpArrow))
        {
            // Eğer karakter hala yerçekimine ters bir şekilde (yukarı) uçuyorsa
            if (rb.linearVelocity.y * yercekimiYonu > 0)
            {
                // Hızını 0.5 ile çarpıp havada fren yapmasını sağlıyoruz
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * ziplamaKesmeCarpani);
            }
        }

        if (yerdeMi)
        {
            kalanDuvarZiplamasi = maksimumDuvarZiplamasi;
        }

        YonuKontrolEt();

        anim.SetFloat("Speed", Mathf.Abs(yatayHareket));
        anim.SetBool("IsJumping", !yerdeMi); 
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(yatayHareket * hareketHizi, rb.linearVelocity.y);

        if (duvardaMi && rb.linearVelocity.y < 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, -duvarKaymaHizi, float.MaxValue));
        }
    }

    private void YonuKontrolEt()
    {
        if (yatayHareket > 0 && !sagaBakiyor) 
        {
            KarakteriDondur();
        }
        else if (yatayHareket < 0 && sagaBakiyor) 
        {
            KarakteriDondur();
        }
    }

    private void KarakteriDondur()
    {
        sagaBakiyor = !sagaBakiyor;
        Vector3 boyut = transform.localScale;
        boyut.x *= -1; 
        transform.localScale = boyut;
    }

    // --- YENİ EKLENEN CHECKPOINT FONKSİYONU ---
    // Başka bir obje (Örn: CheckpointButonu) buna ulaşıp yeni doğma yerini belirleyecek
    public void CheckpointGuncelle(Vector3 yeniNokta)
    {
        baslangicNoktasi = yeniNokta;
    }

    // DIŞARIDAN ÇAĞRILABİLEN BAŞA IŞINLAMA FONKSİYONU
    public void BasaDon()
    {
        transform.position = baslangicNoktasi; 
        rb.linearVelocity = Vector2.zero; 

        // TAVANDAYKEN ÖLÜRSE YERÇEKİMİNİ VE GÖRÜNTÜYÜ NORMALE ÇEVİRİR
        rb.gravityScale = Mathf.Abs(rb.gravityScale); 
        
        Vector3 boyut = transform.localScale;
        boyut.y = Mathf.Abs(boyut.y); 
        transform.localScale = boyut;

        // 1. Varsa Fake Kapıları sıfırla (YENİ UNITY SİSTEMİ)
        FakeKapi[] fakeKapilar = FindObjectsByType<FakeKapi>(FindObjectsInactive.Include, FindObjectsSortMode.None); 
        foreach (FakeKapi kapi in fakeKapilar)
        {
            kapi.TrolluSifirla();
        }

        // 2. Normal Butonları Sıfırla (YENİ UNITY SİSTEMİ)
        ButonMekanigi[] butonlar = FindObjectsByType<ButonMekanigi>(FindObjectsInactive.Include, FindObjectsSortMode.None); 
        foreach (ButonMekanigi buton in butonlar)
        {
            buton.SistemiSifirla();
        }

        // 3. Yerçekimi Butonlarını Uyandır (YENİ UNITY SİSTEMİ)
        YercekimiButonu[] yercekimiButonlari = FindObjectsByType<YercekimiButonu>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (YercekimiButonu yButon in yercekimiButonlari)
        {
            yButon.ButonuSifirla();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (ayakPozisyonu != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(ayakPozisyonu.position, sensorYaricapi);
        }
    }
}