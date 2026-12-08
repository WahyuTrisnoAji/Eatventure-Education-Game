# Eatventure PC
Game simulasi edukasi 2D berbasis Unity untuk Windows PC dengan tema pemilihan makanan sehat. Repositori ini memuat kode sumber, aset game, konfigurasi proyek Unity, dan paket rilis versi 2.0.

# Ringkasan Proyek
Nama Produk         : Eatventure
Versi Rilis         : 2.0
Engine              : Unity
Bahasa Pemrograman  : C#
Peran Proyek        : Proyek Manager dan Developer dalam proyek tim
Paket Rilis         : FinalBuild.zip berisi executable Windows

# Masalah
- Media edukasi pola makan sehat umumnya berupa teks statis tanpa interaksi dan umpan balik langsung.
- Pengembangan game dalam tim berisiko menimbulkan ketergantungan antar pekerjaan jika aset konten makanan digabungkan langsung ke dalam kode logika.
- Tanpa batas ruang lingkup sejak awal, pengembangan fitur tambahan dapat menghambat penyelesaian rilis siap pakai.

## Tujuan
- Membangun aplikasi simulasi edukasi 2D Windows PC untuk melatih identifikasi makanan sehat dan tidak sehat beserta dampak konsumsinya.
- Menetapkan ruang lingkup rilis versi 2.0 yang terukur hingga tahap pengemasan build desktop.
- Memisahkan struktur data makanan dari kode program agar penambahan atau revisi konten tidak mengubah skrip inti.

# Peran dan Kontribusi
- Penetapan ruang lingkup fitur rilis versi 2.0 meliputi 10 tahap permainan, 7 panel UI, animasi karakter, sistem audio, dan menu pengaturan layar.
- Pemecahan modul kerja paralel antara aset visual, audio, 20 data konten makanan, logika permainan, dan antarmuka pengguna.
- Perancangan dan implementasi arsitektur berbasis event melalui `GameEvents.cs` serta data ScriptableObject melalui `FoodData.cs` agar terpisah dari `GameManager.cs` dan `UIManager.cs`.
- Integrasi seluruh modul pada scene tunggal `Assets/Scenes/MainScene.unity`, verifikasi alur menu hingga layar akhir, dan pengemasan build Windows x64.
- Audit pascarilis terhadap kualitas kode, ukuran paket rilis, dan penyusunan backlog perbaikan.

# Hasil
- Aplikasi desktop Windows x64 versi 2.0 siap dijalankan pada `FinalBuild.zip` dengan resolusi default 1920x1080.
- 20 aset data `FoodData` terstruktur terdiri dari 10 makanan sehat pada `Assets/Data/Sehat` dan 10 makanan tidak sehat pada `Assets/Data/Tidak Sehat`.
- 6 skrip inti terintegrasi dalam satu scene untuk alur pengacakan soal, animasi karakter Miko, perhitungan skor, jeda permainan, dan penyimpanan pengaturan `PlayerPrefs`.
- Penambahan konten makanan baru dapat dilakukan melalui editor Unity tanpa modifikasi kode C#.
- 5 item backlog prioritas terdokumentasi untuk iterasi lanjutan pada aspek rilis, stabilitas UI, fleksibilitas skor, persistensi resolusi, dan pengujian otomatis.

# Ruang Lingkup dan Deliverable
Modul           : Alur Permainan | Animasi Karakter | Audio dan Pengaturan | Distribusi Dekstop
Cakupan Fitur   : 10 tahap per sesi dengan pasangan acak 1 makanan sehat dan 1 makanan tidak sehat pada tombol kiri dan                       kanan | 20 aset FoodData terdiri dari 10 makanan sehat dan 10 makanan tidak sehat beserta teks umpan                         balik | Pergerakan karakter Miko menuju tombol pilihan, pembalikan arah sprite, dan transisi animasi diam                    ke lari | 7 panel UI meliputi menu utama, panduan, pengaturan, gameplay, jeda, umpan balik, dan hasil                        akhir | Musik latar berulang, efek suara benar dan salah, kontrol volume, mode layar penuh, dan daftar                       resolusi | Build Windows x64 terkompilasi dalam arsip FinalBuild.zip
Status          : Selesai | Selesai | Selesai | Selesai


# Alur dan Aturan Permainan
1. Sistem mengacak dua daftar berisi 10 makanan sehat dan 10 makanan tidak sehat pada awal sesi.
2. Setiap tahap menampilkan 1 makanan sehat dan 1 makanan tidak sehat dengan posisi kiri dan kanan secara acak.
3. Pemilihan tombol mengunci input sementara karakter Miko bergerak menuju opsi terpilih.
4. Setelah karakter mencapai target, panel umpan balik menampilkan penjelasan makanan dan memutar efek suara sesuai status sehat atau tidak sehat.
5. Setelah 10 tahap selesai, sistem menghitung skor kesehatan sebesar skor benar dikali 10 persen.
6. Kondisi menang tercapai dengan minimal 6 jawaban benar atau skor kesehatan minimal 60 persen.

# Arsitektur Teknis
Aplikasi menggunakan arsitektur scene tunggal pada `Assets/Scenes/MainScene.unity` dengan pemisahan data dan logika melalui `FoodData` dan `GameEvents`.

Skrip           : FoodData.cs | GameEvents.cs | GameManager.cs | UIManager.cs | MikoMovement.cs | SettingsManager.cs
Lokasi          : Assets/Script/FoodData.cs | Assets/Script/GameEvents.cs | Assets/Script/GameManager.cs |                                     Assets/Script/UIManager.cs | Assets/Script/UIManager.cs | Assets/Script/SettingsManager.cs
Tanggung Jawab  : Skema ScriptableObject untuk nama makanan, ikon, status sehat, dan teks umpan balik | Event bus statis                       untuk komunikasi antara logika game dan antarmuka | Manajemen sesi, pengacakan daftar makanan,                               penghitungan skor, dan evaluasi hasil akhir | Coroutine perpindahan posisi pada kanvas UI, arah sprite,                      dan parameter Animator | Pengaturan volume master, mode layar penuh, resolusi layar, dan penyimpanan 

# Struktur Direktori
```text
Eatventure_PC/
  Assets/
    Art/             Sprite karakter Miko, ikon makanan, latar, dan font Fredoka
    Audio/           Musik latar dan efek suara umpan balik
    Data/
      Sehat/         10 aset FoodData makanan sehat
      Tidak Sehat/   10 aset FoodData makanan tidak sehat
    Scenes/          MainScene.unity sebagai scene tunggal
    Script/          6 skrip C# inti
  Packages/          Daftar dependensi paket Unity
  ProjectSettings/   Konfigurasi versi, resolusi, dan build Unity
  FinalBuild.zip     Paket build Windows x64 versi 2.0
```

# Cara Menjalankan
## Build Siap Pakai
1. Unduh file `FinalBuild.zip` pada root repositori.
2. Ekstrak arsip pada sistem Windows x64.
3. Jalankan `Build/Eatventure.exe`.

## Unity Editor
1. Pasang Unity Editor `2021.3.45f1` melalui Unity Hub.
2. Buka folder repositori sebagai proyek Unity.
3. Buka `Assets/Scenes/MainScene.unity` lalu jalankan mode Play.


| Skrip | Lokasi | Tanggung Jawab |
| --- | --- | --- |
| FoodData.cs | Assets/Script/FoodData.cs | Skema ScriptableObject untuk nama makanan, ikon, status sehat, dan teks umpan balik |
| GameEvents.cs | Assets/Script/GameEvents.cs | Event bus statis untuk komunikasi antara logika game dan antarmuka |
| GameManager.cs | Assets/Script/GameManager.cs | Manajemen sesi, pengacakan daftar makanan, penghitungan skor, dan evaluasi hasil akhir |
| UIManager.cs | Assets/Script/UIManager.cs | Kontrol 7 panel UI, binding tombol, animasi panel umpan balik, efek suara, dan layar akhir |
| MikoMovement.cs | Assets/Script/MikoMovement.cs | Coroutine perpindahan posisi pada kanvas UI, arah sprite, dan parameter Animator |
| SettingsManager.cs | Assets/Script/SettingsManager.cs | Pengaturan volume master, mode layar penuh, resolusi layar, dan penyimpanan PlayerPrefs |
