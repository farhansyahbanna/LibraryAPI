# Library Management System API

API untuk sistem manajemen perpustakaan yang dibangun menggunakan ASP.NET Core 10 dan PostgreSQL.

## Fitur

- ✅ Manajemen Buku (CRUD)
- ✅ Manajemen Anggota (CRUD)
- ✅ Manajemen Kategori (CRUD)
- ✅ Sistem Peminjaman Buku
- ✅ Pengembalian Buku dengan Perhitungan Denda
- ✅ Pencarian Buku dan Anggota
- ✅ Tracking Peminjaman Aktif dan Terlambat
- ✅ Reservasi Buku
- ✅ Review dan Rating Buku

## Teknologi

- **Framework**: ASP.NET Core 10
- **Database**: PostgreSQL
- **ORM**: Entity Framework Core 10
- **Documentation**: Swagger/OpenAPI

## Prasyarat

- .NET 10 SDK
- PostgreSQL 15 atau lebih tinggi
- Visual Studio 2024 / VS Code / Rider (opsional)

## Instalasi

### 1. Clone Repository

```bash
git clone <repository-url>
cd LibraryAPI
```

### 2. Konfigurasi Database

Edit file `appsettings.json` dan sesuaikan connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=LibraryDB;Username=postgres;Password=your_password"
  }
}
```

### 3. Install Dependencies

```bash
dotnet restore
```

### 4. Jalankan Migrasi Database

```bash
# Buat migrasi
dotnet ef migrations add InitialCreate

# Apply migrasi ke database
dotnet ef database update
```

### 5. Jalankan Aplikasi

```bash
dotnet run
```

API akan berjalan di:
- HTTPS: `https://localhost:5001`
- HTTP: `http://localhost:5000`
- Swagger: `https://localhost:5001/swagger`


## Sistem Denda

Sistem otomatis menghitung denda keterlambatan:
- **Tarif Denda**: Rp 5.000 per hari
- Denda dihitung otomatis saat pengembalian buku
- Status peminjaman berubah menjadi "Overdue" jika melewati batas waktu

## Error Handling

API mengembalikan response error dalam format:

```json
{
  "message": "Error message description"
}
```

HTTP Status Codes:
- `200 OK`: Request berhasil
- `201 Created`: Resource berhasil dibuat
- `204 No Content`: Request berhasil tanpa response body
- `400 Bad Request`: Validasi error atau bad request
- `404 Not Found`: Resource tidak ditemukan
- `500 Internal Server Error`: Server error

## Development

### Menambah Migrasi Baru

```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

### Rollback Migrasi

```bash
dotnet ef database update PreviousMigrationName
```

### Drop Database

```bash
dotnet ef database drop
```

## Testing

Gunakan Swagger UI untuk testing API:
1. Jalankan aplikasi
2. Buka browser: `https://localhost:5001/swagger`
3. Test setiap endpoint melalui UI

Atau gunakan tools seperti:
- Postman
- Insomnia
- cURL
- Thunder Client (VS Code Extension)

## Deployment

### Production Configuration

1. Update `appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=production-host;Port=5432;Database=LibraryDB;Username=prod_user;Password=secure_password"
  }
}
```

2. Build untuk production:

```bash
dotnet publish -c Release -o ./publish
```

3. Jalankan:

```bash
cd publish
dotnet LibraryAPI.dll
```

## Kontribusi

1. Fork repository
2. Buat branch fitur (`git checkout -b feature/AmazingFeature`)
3. Commit perubahan (`git commit -m 'Add some AmazingFeature'`)
4. Push ke branch (`git push origin feature/AmazingFeature`)
5. Buat Pull Request

## License

Distributed under the MIT License.


