# Görev 1 – Full Stack Ürün Uygulaması

Bu projeyi basit, anlaşılır ve hızlı kurulabilir olacak şekilde hazırladım. Amaç; bir ürün listesi ve ekleme akışını, üretime yakın bir mimariyle (Controller → Service → Repository) uçtan uca göstermek.

## İçindekiler
- Mimari Özeti
- Gereksinimler
- Hızlı Başlangıç (Backend & Frontend)
- API Uç Noktaları
- Veritabanı ve Konfigürasyon
- Frontend Sayfaları
- Geliştirme Notları
- Sorun Giderme
- Versiyonlama

## Mimari Özeti
- Backend: `.NET 8` Web API, katmanlı yapı (Controller–Service–Repository), `Swagger`, `CORS` açık.
- Data: `EF Core` ile geliştirmede `InMemory`; üretimde `MSSQL` (hazır) veya `PostgreSQL` (isteğe bağlı) kullanılabilir.
- Frontend: `Next.js (App Router)`, `TypeScript`, `TailwindCSS`.
- Çalışma adresleri: Backend `http://localhost:5000`, Frontend `http://localhost:3000`.

## Gereksinimler
- `.NET SDK 8` ve `Node.js 18+`
- (Opsiyonel) `Git` sürüm kontrolü

## Hızlı Başlangıç
- Backend (geliştirme):
  - `dotnet run --project backend`
  - Swagger: `http://localhost:5000/swagger`
- Frontend:
  - `cd frontend && npm run dev`
  - Uygulama: `http://localhost:3000`
- Ortam değişkeni:
  - `frontend/.env.local` içine: `NEXT_PUBLIC_API_BASE_URL=http://localhost:5000`

## API Uç Noktaları
- Base URL: `http://localhost:5000`
- `GET /products` → Tüm ürünler
- `GET /products/{id}` → Tekil ürün
- `POST /products` → Ürün oluşturma
  - Gövde örneği: `{ "name": "Kalem", "price": 19.9 }`
- `PUT /products/{id}` → Ürün güncelleme
- `DELETE /products/{id}` → Ürün silme

## Veritabanı ve Konfigürasyon
- Geliştirme (varsayılan): `InMemory` veritabanı. `backend/appsettings.Development.json` içinde `UseInMemory: true`.
- Üretime geçiş (MSSQL):
  - `UseInMemory: false` yapın ve `ConnectionStrings:DefaultConnection` değerini verin.
  - Migration’lar `backend/Migrations/` altında hazır. Gerekirse:
    - `cd backend`
    - `dotnet tool restore`
    - `dotnet ef database update`
- İsteğe bağlı PostgreSQL:
  - `Npgsql.EntityFrameworkCore.PostgreSQL` paketini ekleyip `UseNpgsql(...)` yapılandırılabilir.

## Frontend Sayfaları
- `GET /products` ile liste: `http://localhost:3000/products`
- `POST /products` ile ekleme formu: `http://localhost:3000/products/new`
- Backend adresi `.env.local` üzerinden yönetilir: `NEXT_PUBLIC_API_BASE_URL`.

## Geliştirme Notları
- HTTPS yönlendirmesi geliştirmede kapalı; backend `http` ile çalışıyor.
- CORS, frontend için açık (`http://localhost:3000`).
- Swagger arayüzü aktif; uç noktaları test etmek için ideal.
- DTO’lar ve katmanlı yapı ile sorumluluklar ayrıştırıldı.

## Sorun Giderme
- PowerShell’de `npm` çalışmıyorsa: `cmd /c npm run dev` veya `Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass`.
- `git` komutu tanınmıyorsa: Git’i kurun ve PATH’e `C:\Program Files\Git\cmd` ile `C:\Program Files\Git\bin` ekleyin.
- Port çakışması: Frontend’i `node node_modules/next/dist/bin/next dev -p 3001` ile başlatabilirsiniz.

## Versiyonlama
- Depoyu başlatma: `git init && git add . && git commit -m "chore: init"`
- Çalışma dalı: `git checkout -b dev/v1.0.0`
- Uzak depo ve ilk push: `git remote add origin <repo-url> && git push -u origin dev/v1.0.0`

Bu dokümanı, gerçek bir geliştirme akışına yakın ve günlük kullanımda hızlı referans olabilecek şekilde yazdım. Soruların veya önerilerin olursa memnuniyetle değerlendiririm.