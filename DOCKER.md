# Docker Deployment Guide

## Prerequisites

- Docker Desktop atau Docker Engine
- Docker Compose

## Quick Start dengan Docker

### 1. Build dan Jalankan Semua Services

```bash
docker-compose up -d
```

Perintah ini akan:
- Membuat container PostgreSQL
- Membuat container API
- Membuat container pgAdmin (opsional)
- Setup network dan volumes

### 2. Verifikasi Services

```bash
# Cek status containers
docker-compose ps

# Cek logs API
docker-compose logs -f api

# Cek logs PostgreSQL
docker-compose logs -f postgres
```

### 3. Akses Aplikasi

- **API**: http://localhost:5000
- **Swagger**: http://localhost:5000/swagger
- **pgAdmin**: http://localhost:8080
  - Email: admin@library.com
  - Password: admin123

### 4. Stop Services

```bash
docker-compose down
```

### 5. Stop dan Hapus Volumes

```bash
docker-compose down -v
```

## Manual Docker Build

### Build Image API

```bash
docker build -t library-api:latest .
```

### Run Container API

```bash
docker run -d \
  --name library_api \
  -p 5000:80 \
  -e ASPNETCORE_ENVIRONMENT=Development \
  -e "ConnectionStrings__DefaultConnection=Host=host.docker.internal;Port=5432;Database=LibraryDB;Username=postgres;Password=your_password" \
  library-api:latest
```

## Konfigurasi pgAdmin

Jika menggunakan pgAdmin:

1. Buka http://localhost:8080
2. Login dengan:
   - Email: admin@library.com
   - Password: admin123
3. Add New Server:
   - Name: Library DB
   - Host: postgres
   - Port: 5432
   - Username: postgres
   - Password: librarypass123

## Environment Variables

Anda dapat mengubah environment variables di file `docker-compose.yml`:

```yaml
environment:
  POSTGRES_USER: your_user
  POSTGRES_PASSWORD: your_password
  POSTGRES_DB: your_database
```

## Troubleshooting

### Container tidak bisa start

```bash
# Cek logs
docker-compose logs

# Restart services
docker-compose restart
```

### Database connection error

Pastikan:
1. PostgreSQL container sudah running
2. Connection string sudah benar
3. Database sudah dibuat

```bash
# Masuk ke PostgreSQL container
docker exec -it library_postgres psql -U postgres

# List databases
\l

# Connect ke LibraryDB
\c LibraryDB

# List tables
\dt
```

### Reset Database

```bash
# Stop containers
docker-compose down

# Hapus volumes
docker volume rm libraryapi_postgres_data

# Start ulang
docker-compose up -d
```

## Production Deployment

Untuk production, edit `docker-compose.yml`:

1. Ubah environment ke Production
2. Gunakan password yang kuat
3. Tambahkan SSL certificates
4. Configure proper logging
5. Setup backup untuk database

```yaml
environment:
  - ASPNETCORE_ENVIRONMENT=Production
  - ASPNETCORE_URLS=https://+:443;http://+:80
```

## Health Checks

Cek health status:

```bash
# API health
curl http://localhost:5000/health

# PostgreSQL health
docker exec library_postgres pg_isready -U postgres
```

## Backup Database

```bash
# Backup
docker exec library_postgres pg_dump -U postgres LibraryDB > backup.sql

# Restore
docker exec -i library_postgres psql -U postgres LibraryDB < backup.sql
```

## Scaling

Untuk menjalankan multiple API instances:

```bash
docker-compose up -d --scale api=3
```

## Monitoring

View resource usage:

```bash
docker stats
```

## Update Image

```bash
# Pull latest changes
git pull

# Rebuild and restart
docker-compose up -d --build
```
