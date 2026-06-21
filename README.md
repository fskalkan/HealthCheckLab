# HealthCheckLab

HealthCheckLab, ASP.NET Core Web API üzerinde Health Check mantýðýný pratik etmek için hazýrlanmýþ küçük bir backend projesidir.

Projede API'nin ayakta olup olmadýðý, MSSQL baðlantýsý ve Redis baðlantýsý ayrý ayrý kontrol edilmektedir. Ayrýca Docker Compose ile MSSQL ve Redis servisleri birlikte ayaða kaldýrýlabilir.

## Amaç

Bu projenin amacý, backend uygulamalarýnda monitoring sürecinin temel parçalarýndan biri olan Health Check kullanýmýný örnek bir senaryo üzerinden uygulamaktýr.

Proje kapsamýnda:

* API health check
* Liveness endpoint
* Readiness endpoint
* MSSQL health check
* Redis health check
* JSON health response
* Docker Compose ile MSSQL ve Redis kullanýmý

uygulanmýþtýr.

## Endpointler

### User Endpointleri

```http
GET /api/users
POST /api/users
```

Örnek kullanýcý oluþturma isteði:

```json
{
  "name": "Samet",
  "email": "samet@test.com"
}
```

### Health Check Endpointleri

```http
GET /health
GET /health/live
GET /health/ready
```

| Endpoint        | Açýklama                                                          |
| --------------- | ----------------------------------------------------------------- |
| `/health`       | API, MSSQL ve Redis saðlýk kontrollerini birlikte döner           |
| `/health/live`  | API'nin çalýþýp çalýþmadýðýný kontrol eder                        |
| `/health/ready` | MSSQL ve Redis baðlantýlarýnýn hazýr olup olmadýðýný kontrol eder |

## Docker Compose

MSSQL ve Redis servislerini ayaða kaldýrmak için:

```bash
docker compose up -d
```

Çalýþan containerlarý görmek için:

```bash
docker ps
```

Servisleri durdurmak için:

```bash
docker compose down
```

## Health Check Örnek Response

```json
{
  "status": "Healthy",
  "totalDuration": 229.709,
  "checks": [
    {
      "name": "api",
      "status": "Healthy",
      "description": "API is working.",
      "duration": 4.5619,
      "error": null
    },
    {
      "name": "Database",
      "status": "Healthy",
      "description": null,
      "duration": 56.0424,
      "error": null
    },
    {
      "name": "Redis",
      "status": "Healthy",
      "description": null,
      "duration": 224.7785,
      "error": null
    }
  ]
}
```