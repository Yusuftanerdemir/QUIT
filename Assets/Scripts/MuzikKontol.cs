using UnityEngine;

public class MuzikKontrol : MonoBehaviour
{
    // Sahnede bu müzik çalardan sadece 1 tane olduğundan emin olmak için bir hafıza
    private static MuzikKontrol instance;

    void Awake()
    {
        // Eğer oyunda zaten çalışan bir müzik varsa ve bu yeni bir kopyaysa, kendini yok et!
        // (Bu sayede şarkı üst üste binmez ve kaldığı saniyeden çalmaya devam eder)
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        instance = this;
        
        // Asıl sihir burada: Sahne (Level) değiştiğinde bu objeyi SAKIN SİLME diyoruz!
        DontDestroyOnLoad(this.gameObject);
    }
}