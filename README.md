# \# 🎮 QUIT - 2D Platformer Unity Project

# 

# \*\*QUIT\*\*, Unity motoru kullanılarak geliştirilmiş, zorlu engeller, yanıltıcı bulmacalar ve akıcı bir karakter kontrolü sunan 2D aksiyon-platform oyunudur. Proje, 10 farklı seviyeden oluşmakta olup hem klavye hem de tam Gamepad (konsol kolu) desteğine sahiptir.

# 

# \---

# 

# \## 🚀 Öne Çıkan Özellikler

# 

# Oyun, oyuncuyu sürekli tetikte tutacak birçok farklı mekanik barındırır:

# 

# \* \*\*🗺️ 10 Benzersiz Seviye:\*\* `AnaMenu`'den başlayarak `Level 1`'den `Level 10`'a kadar uzanan, giderek zorlaşan bölüm tasarımları ve finalde `SonMenu` ekranı.

# \* \*\*🕹️ Hibrit Kontrol Sistemi:\*\* Klavye ve oyun kollarıyla (Xbox, PlayStation vb.) menüler dahil %100 uyumlu kontrol (`GamepadOnay.cs`).

# \* \*\*🧠 Şaşırtıcı Engeller:\*\* \* İçinden geçilebilen sahte duvarlar ve kapılar (`FakeKapi.cs`, `SahteDuvar.cs`).

# &#x20;   \* Üzerine zıplandığında yok olan veya bozulan zeminler (`KirilanPlatform.cs`, `GlitchPlatform.cs`).

# &#x20;   \* Kayan ve ezici duvar mekanikleri (`KayanDuvar.cs`, `TersKayanDuvar.cs`).

# \* \*\*🌌 Yerçekimi ve Fizik Oyunları:\*\* Oyuncunun yerçekimi yönünü değiştiren özel butonlar (`YercekimiButonu.cs`) ve hareketli asansör platformlar (`AsansorBlok.cs`, `HareketliZemin.cs`).

# \* \*\*⚔️ Aksiyon ve Düşmanlar:\*\* Düşman kuleleri (`DusmanKulesi.cs`) ve mermi/atış mekanikleri (`Mermi.cs`).

# \* \*\*🚩 Checkpoint \& Ölüm Sistemi:\*\* Oyuncunun ilerlemesini kaydeden dinamik doğma noktaları (`CheckpointButonu.cs`).

# \* \*\*⚙️ Gelişmiş Arayüz (UI):\*\* Akıllı buton odaklamalı Ana Menü ve Duraklatma (Pause) Menüsü (`PauseMenuManager.cs`, `MenuKontrol.cs`).

# 

# \---

# 

# \## 🎮 Kontroller (Input Mapping)

# 

# Menü ve oyun içi kontroller aşağıdaki gibi yapılandırılmıştır:

# 

# | Aksiyon | ⌨️ Klavye | 🕹️ Gamepad (Xbox / PS) |

# | :--- | :--- | :--- |

# | \*\*Hareket\*\* | `A` - `D` / Yön Okları | Sol Analog / D-Pad |

# | \*\*Zıplama\*\* | `Space` | `A Butonu` / `Çarpı (X)` |

# | \*\*Menü Onay / Seçim\*\* | `Enter` | `A Butonu` / `Çarpı (X)` |

# | \*\*Duraklatma (Pause)\*\*| `ESC` | `Start` / `Options` |

# | \*\*Menüde Gezinme\*\* | Yön Okları | Sol Analog / D-Pad |

# 

# \---

# 

# \## 🛠️ Proje Yapısı ve Önemli Scriptler

# 

# Projedeki temel sistemler `Assets/Scripts` klasörü altında modüler olarak kodlanmıştır:

# 

# \* \*\*Karakter \& Aksiyon:\*\* `PlayerController.cs` (Temel hareket/zıplama), `Mermi.cs`, `DusmanKulesi.cs`

# \* \*\*Platform Mekanikleri:\*\* `HareketliZemin.cs`, `AsansorBlok.cs`, `KirilanPlatform.cs`, `GlitchPlatform.cs`

# \* \*\*Tuzaklar \& Yanılsamalar:\*\* `SahteDuvar.cs`, `FakeKapi.cs`, `KayanDuvar.cs`, `TersKayanDuvar.cs`, `Level10Diken.cs`

# \* \*\*Sistem \& UI:\*\* `MenuKontrol.cs`, `PauseMenuManager.cs`, `LevelGecis.cs`, `OyunSonuManager.cs`, `BilgiPaneli.cs`

# \* \*\*Girdi (Input):\*\* `GamepadOnay.cs` (Standart Input Manager'ı bypass edip gamepad butonlarını evrenselleştirir).

# 

# \---

# 

# \## 📂 Kullanılan Varlıklar (Assets)

# 

# Bu projede topluluk tarafından sağlanan yüksek kaliteli ücretsiz 2D varlık paketleri kullanılmıştır:

# \* \*\*Bayat Games:\*\* Free Platform Game Assets

# \* \*\*CrystalWorld:\*\* Çeşitli platform ve arka plan varlıkları

# \* \*\*Pixel Tiles Pack:\*\* Çevre ve zemin tasarımları

# 

# \---

# 

# \## 💻 Kurulum ve Çalıştırma

# 

# Projeyi Unity Editor'de açmak ve oynamak için:

# 

# 1\.  Repoyu bilgisayarınıza indirin (`Code -> Download ZIP` veya `git clone`).

# 2\.  \*\*Unity Hub\*\*'ı açın ve `Add` (Ekle) butonuna tıklayarak indirdiğiniz \*\*QUIT\*\* klasörünü seçin.

# 3\.  Proje açıldıktan sonra alt kısımdaki \*Project\* penceresinden `Assets/Scenes` klasörüne gidin.

# 4\.  `AnaMenu.unity` sahnesine çift tıklayın.

# 5\.  Üstteki ▶️ \*\*Play\*\* tuşuna basarak oyunu deneyimlemeye başlayın!

