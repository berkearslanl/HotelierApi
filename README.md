# Hotelier - Modern Otel Yönetim ve Rezervasyon Sistemi 🏨

Hotelier, misafirlerin kolayca rezervasyon yapabilmesini sağlayan modern bir web arayüzü ile otel yöneticilerinin tüm süreçleri kontrol edebildiği kapsamlı bir admin panelinden oluşan tam yığın (full-stack) bir web projesidir. 
<br/><br/>
**N-Katmanlı Mimari (N-Tier Architecture)** prensiplerine sadık kalınarak geliştirilen bu projede, dış API entegrasyonları için **RapidAPI** kullanılmış olup, kullanıcı deneyimini artırmak amacıyla **Yapay Zeka Destekli Asistan** projeye dahil edilmiştir.

## 🌟 Proje Özellikleri

### 👨‍💻 Misafir (Son Kullanıcı) Arayüzü
- **Modern ve Duyarlı Tasarım:** Her cihaza uyumlu, şık ve kullanıcı dostu arayüz (UI).
- **Dinamik Oda Kataloğu:** Standart, Deluxe, Junior Süit gibi oda tiplerinin özellikleri ve fiyatlandırmalarıyla listelenmesi.
- **Rezervasyon Sistemi:** Giriş/Çıkış tarihleri ve kişi sayısına göre müsaitlik kontrolü ve rezervasyon oluşturma.
- **Yapay Zeka Destekli Asistan:** Misafirlerin sorularını anlık olarak yanıtlayan, rezervasyon ve otel hizmetleri hakkında bilgi veren entegre sohbet botu.
- **Misafir Yorumları:** Konaklama deneyimlerini paylaşma ve görüntüleme alanı.

### 🛡️ Admin Paneli (Quixlab Entegrasyonu)
- **Gelişmiş Dashboard:** Personel sayısı, rezervasyon istatistikleri, oda doluluk oranları ve misafir şehir dağılımı (Harita entegrasyonu) gibi verilerin anlık takibi.
- **Rezervasyon Yönetimi:** Gelen rezervasyonları onaylama, beklemeye alma, güncelleme veya iptal etme.
- **İletişim ve Mesajlaşma Merkezi:** Gelen kutusu, gönderilenler, önemli mesajlar ve kategorize edilmiş (İş, Özel, Destek) iletişim paneli.
- **Rol ve Yetkilendirme:** Personeller arası rol atamaları (Admin, Member vb.) ve erişim kontrolleri.
- **Hesap Ayarları:** Profil bilgileri ve güvenli şifre güncellemeleri.

## 🛠️ Kullanılan Teknolojiler ve Mimari

* **Mimari:** N-Katmanlı Mimari (N-Tier Architecture)
* **Backend:** C#, ASP.NET Core / MVC 
* **Veri Transferi ve Eşleme:** DTO (Data Transfer Object) deseni ve nesne eşlemeleri için **AutoMapper**
* **Veritabanı:** Entity Framework Core, SQL Server  
* **API Entegrasyonları:** RapidAPI (Döviz kurları, imdb film listesi ve otel servisleri için)
* **Yapay Zeka:** AI Destekli Chatbot Entegrasyonu (OpenAI)
* **Frontend:** HTML5, CSS3, Bootstrap, JavaScript, SweetAlert2

## 📸 Ekran Görüntüleri

| Anasayfa | Rezervasyon Yap |
| :---: | :---: |
| <img width="1919" height="7585" alt="anasayfa" src="https://github.com/user-attachments/assets/9b8b6c8c-aa00-4839-8811-37b18a1c4ae8" /> |<img width="1919" height="2661" alt="rezervasyonyap" src="https://github.com/user-attachments/assets/8d1eaa90-2853-4e5d-8fd8-db494de625f3" /> |

| Destek | İletişim |
| :---: | :---: |
| <img width="1919" height="4368" alt="destek" src="https://github.com/user-attachments/assets/f5dfa472-b13f-4993-b6e9-969ff5cc5623" /> | <img width="1919" height="2606" alt="iletisim" src="https://github.com/user-attachments/assets/77b405ea-f9e5-4bc2-90f6-a6e9e08aee00" /> |

| Yorumlar | Giriş |
| :---: | :---: |
| <img width="1919" height="3045" alt="yorumlar" src="https://github.com/user-attachments/assets/d25cb636-ebcd-4712-8865-17d20912accb" /> | <img width="1920" height="998" alt="giris" src="https://github.com/user-attachments/assets/23d8a5c6-f28a-4ecb-b39a-6d1c2bc972cb" /> |

| Dashboard | Dashboard |
| :---: | :---: |
| <img width="1894" height="910" alt="dashboard1" src="https://github.com/user-attachments/assets/2d258b35-7a8d-4581-872f-a79248e87e62" /> | <img width="1550" height="877" alt="dashboard2" src="https://github.com/user-attachments/assets/0c323414-d5e0-4732-8aa6-b76afc105e55" /> |

| Rezervasyonlar | Mesajlar |
| :---: | :---: |
| <img width="1894" height="910" alt="rezervasyonlar" src="https://github.com/user-attachments/assets/ebd0d6e8-4467-45b7-8d68-ba7d19dfc9fc" /> | <img width="1889" height="907" alt="mesajlar" src="https://github.com/user-attachments/assets/6b4b521e-aa40-423c-86d2-e92ed26b0013" /> |

| Rol İşlemleri | Ayarlar |
| :---: | :---: |
| <img width="1553" height="388" alt="rolata" src="https://github.com/user-attachments/assets/15e6e717-72d7-4604-b261-cc2fc554beee" /> | <img width="1555" height="727" alt="ayarlar" src="https://github.com/user-attachments/assets/41cd74ed-ea0e-4a3a-b0e5-a8dae146ebe5" /> |

| Döviz Kurları | IMDB Filmler |
| :---: | :---: |
| <img width="1910" height="908" alt="Ekran görüntüsü 2026-04-07 213724" src="https://github.com/user-attachments/assets/105118bb-bb36-40f7-9f79-3cc62b7e78c6" /> | <img width="1907" height="911" alt="Ekran görüntüsü 2026-04-07 213733" src="https://github.com/user-attachments/assets/bb0a2883-1f26-4f67-a6c3-80705c049426" /> |

| Lokasyon Bulma | Lokasyona Göre Otel Arama |
| :---: | :---: |
| <img width="1903" height="907" alt="Ekran görüntüsü 2026-04-07 213702" src="https://github.com/user-attachments/assets/7bd83157-da4f-47e4-ae83-57947df67774" /> | <img width="1911" height="906" alt="Ekran görüntüsü 2026-04-07 213711" src="https://github.com/user-attachments/assets/226b7987-d5bc-44c2-ab05-848c7b7ef969" /> |


## 🙏 Teşekkürler

Bu projenin hayata geçirilmesinde ve yazılım serüvenimde, kaliteli eğitimleri ve rehberliğiyle bana yol gösteren değerli hocam **Murat Yücedağ**'a çok teşekkür ederim.

