# Tool Diagnosa PC

![GitHub last commit](https://img.shields.io/github/last-commit/soemboel/Tool-diagnosa-PC)
![GitHub repo size](https://img.shields.io/github/repo-size/soemboel/Tool-diagnosa-PC)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-blue)
![Platform](https://img.shields.io/badge/platform-Windows-lightgrey)

<img width="1219" height="762" alt="Screenshot 2026-12-04 134806" src="https://github.com/user-attachments/assets/c8dc9fe6-922b-4bcb-96f5-a8ed6e76c832" />

Aplikasi desktop berbasis **WPF (Windows Presentation Foundation)** yang dirancang untuk melakukan diagnosa komponen penting pada komputer Windows. Aplikasi ini menggabungkan informasi sistem, pemindaian perangkat keras, jaringan, penyimpanan, dan layanan (services) ke dalam satu antarmuka yang terintegrasi.

> **Catatan:** Antarmuka pengguna (UI) dan istilah di dalam aplikasi sebagian besar menggunakan **Bahasa Indonesia**.

---

## Daftar Isi
- [Fitur Utama](#-fitur-utama)
- [Teknologi yang Digunakan](#-teknologi-yang-digunakan)
- [Prasyarat](#-prasyarat)
- [Instalasi & Menjalankan](#-instalasi--menjalankan)
- [Cara Penggunaan](#-cara-penggunaan)
- [Struktur Proyek](#-struktur-proyek)
- [Kontribusi](#-kontribusi)
- [Lisensi](#-lisensi)

---

## Fitur Utama

Berdasarkan modul yang tersedia di dalam repositori, aplikasi ini memiliki fitur berikut:

| Fitur | Deskripsi |
|-------|-----------|
| **Overview (Ringkasan Sistem)** | Menampilkan informasi umum tentang sistem operasi, nama komputer, dan status dasar lainnya. |
| **Hardware Scanner** | Mengambil detail perangkat keras seperti CPU, RAM, motherboard, dan GPU menggunakan **WMI** (`HardwareScanner.cs`). |
| **Network Scanner** | Memindai adaptor jaringan, alamat IP, status koneksi, dan informasi jaringan lainnya (`NetworkScanner.cs`). |
| **Disk Scanner** | Memeriksa kapasitas penyimpanan, ruang kosong, sistem file, dan kesehatan disk (`DiskScanner.cs`). |
| **Service Scanner** | Menampilkan daftar layanan Windows (services) beserta status dan tipe startup-nya (`ServiceScanner.cs`). |
| **Report Builder** | Membangun laporan hasil diagnosa yang dapat digunakan untuk analisis lebih lanjut (`ReportBuilder.cs`). |
| **WMI Helper** | Kelas utilitas untuk query WMI yang digunakan oleh berbagai scanner (`Wmi.cs`). |
| **Antarmuka MVVM** | Menggunakan pola **Model-View-ViewModel** untuk pemisahan logika dan tampilan yang rapi (`ViewModels/`). |

---

## Teknologi yang Digunakan

- **Bahasa:** C#  
- **Framework:** .NET Framework 4.8  
- **UI Framework:** WPF (XAML)  
- **Arsitektur:** MVVM (Model-View-ViewModel)  
- **Pengambilan Data Sistem:** Windows Management Instrumentation (WMI) via `System.Management`  
- **Pola Command:** `RelayCommand` dan `AsyncRelayCommand` untuk interaksi UI.

---

## Prasyarat

- **Sistem Operasi:** Windows 7 / 8 / 10 / 11 (karena menggunakan WMI dan .NET Framework 4.8).  
- **IDE:** Visual Studio 2019 atau lebih baru (dengan beban kerja **.NET desktop development**).  
- **.NET Framework 4.8** sudah terpasang di sistem (biasanya sudah tersedia di Windows 10/11).  

---

## 🚀 Instalasi & Menjalankan
[Releases](https://github.com/soemboel/Tool-diagnosa-PC/releases/tag/Diagnosa-PC)
