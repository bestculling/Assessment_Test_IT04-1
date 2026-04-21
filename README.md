# Assessment Test — IT 04-1 User Form (Microservices)

Monorepo สำหรับฟอร์มลงทะเบียนผู้ใช้แบบ single-page (ตาม mockup `IT 04-1`) พร้อม backend แบบ microservices หลายภาษา

## ภาพตัวอย่างการใช้งาน (Screenshots)

| ฟอร์มเปล่า | ฟอร์มเมื่อ validate ไม่ผ่าน |
|---|---|
| ![Empty form](images/empty_form.png) | ![Validation errors](images/validate_form.png) |

| Toast หลัง Save สำเร็จ | Swagger UI (user-service) |
|---|---|
| ![Success toast](images/toast.png) | ![Swagger UI](images/swagger.png) |

**ตัวอย่าง Payload ที่ส่งไปยัง `POST /api/users`**

![Request payload](images/payload.png)

## สถาปัตยกรรม (Architecture)

```
┌──────────────────────────────────────────────────┐
│          Frontend — Vue 3 + TypeScript           │
│                 (Port 5173)                      │
└──────────────────────┬───────────────────────────┘
                       │ HTTP
                       ▼
┌──────────────────────────────────────────────────┐
│   user-service — C# .NET 10 + EF Core 10         │
│   POST /api/users    (validate + orchestrate)    │
│   GET  /api/users/:id                            │
│                  (Port 5001)                     │
└────┬─────────────────────────────┬───────────────┘
     │ HTTP (internal)             │
     ▼                             ▼
┌───────────────────────┐   ┌──────────────────────┐
│ profile-service — Go  │   │  PostgreSQL 16       │
│ POST /api/profiles    │   │  schema: user_db     │
│ GET  /api/profiles/:id│◄──┤  schema: profile_db  │
│     (Port 5002)       │   │    (Port 5432)       │
└───────────────────────┘   └──────────────────────┘
```

ใช้รูปแบบ **Database-per-service** (ใช้ PostgreSQL instance เดียวกันแต่แยก schema — `user_db` และ `profile_db`) แต่ละ service จะเขียนลง schema ของตัวเองเท่านั้น

## Flow การบันทึกข้อมูล

1. Frontend ส่งฟอร์ม → `POST http://localhost:5001/api/users`
2. `user-service` ทำการ validate ด้วย FluentValidation — ถ้าไม่ผ่านจะคืน 400 พร้อม error รายฟิลด์
3. `user-service` เรียก `POST http://profile-service:5002/api/profiles` → ได้ `profileId` (UUID) กลับมา
4. `user-service` บันทึกข้อมูล user พร้อม `profile_id` → คืน `{ id, message: "save data success" }`
5. Frontend แสดง toast: `save data success\nId : {id}` แล้วล้างฟอร์ม

## Tech Stack

| Layer | Tech |
|---|---|
| Frontend | Vue 3 (Composition API), TypeScript, Vite 6, Tailwind CSS v4, Axios |
| user-service | C# .NET 10, ASP.NET Core, EF Core 10 (Npgsql), FluentValidation, Swagger |
| profile-service | Go 1.26.1, `net/http` (1.22+ pattern routing), pgx v5 |
| Database | PostgreSQL 16 |
| Orchestration | Docker Compose |

## โครงสร้างโปรเจค

```
Assessment_Test/
├── docker-compose.yml
├── .env.example
├── db/init/
│   └── 01-init.sql            # สร้าง schemas + tables
├── services/
│   ├── profile-service/       # Go microservice
│   └── user-service/          # C# .NET 10 microservice
└── frontend/                  # Vue 3 + TS + Vite
```

## ความต้องการของระบบ (Prerequisites)

- Docker Desktop (Compose v2)
- Port ที่ต้องเปิดบน host: **5173**, **5001**, **5002**, **5432**

## เริ่มต้นใช้งาน (Quick Start)

```bash
cp .env.example .env
docker compose up --build
```

หลัง build เสร็จ เปิด:
- Frontend:          http://localhost:5173
- user-service API:  http://localhost:5001/swagger
- profile-service:   http://localhost:5002/health
- PostgreSQL:        `localhost:5432` (user: `postgres`, db: `appdb`)

หยุดการทำงาน / ล้างข้อมูล:
```bash
docker compose down         # หยุด container
docker compose down -v      # หยุด + ลบ volume (ข้อมูลทั้งหมด)
```

## กฎการ Validate (IT 04-1)

| Field | กฎ |
|---|---|
| First Name / Last Name | จำเป็นต้องกรอก |
| Email | จำเป็นต้องกรอก + รูปแบบ email ตามมาตรฐาน RFC |
| Phone | จำเป็นต้องกรอก + เบอร์มือถือไทย: ขึ้นต้น `0` ตามด้วยตัวเลข 8–9 หลัก (`0XXXXXXXX(X)`) |
| Birth Day | จำเป็นต้องกรอก + รูปแบบ `dd/MM/yyyy` + ต้องเป็นวันที่ที่มีอยู่จริง |
| Occupation | จำเป็นต้องเลือก (รายการตาม mockup — ดู `frontend/src/data/occupations.ts`) |
| Sex | จำเป็นต้องเลือก — `Male` หรือ `Female` |
| Profile | จำเป็นต้องอัปโหลดรูป — แปลงเป็น Base64 ฝั่ง client |

ทุกฟิลด์ต้องผ่าน validation ก่อน Save (ทั้งฝั่ง client และฝั่ง server)

## API Reference

### user-service (Port 5001)

**POST `/api/users`**

Request:
```json
{
  "firstName": "Somchai",
  "lastName": "Jaidee",
  "email": "somchai@example.com",
  "phone": "0812345678",
  "birthDay": "15/03/1995",
  "occupation": "Software Engineer",
  "sex": "Male",
  "profileBase64": "iVBORw0KGgoAAAANSU...",
  "profileMimeType": "image/png",
  "profileFileName": "me.png"
}
```

สำเร็จ (201):
```json
{ "id": 1, "message": "save data success" }
```

**GET `/api/users/{id}`** → 200 UserDto / 404 ถ้าไม่พบ

### profile-service (Port 5002)

- **POST `/api/profiles`** — บันทึก Base64 payload คืน UUID
- **GET `/api/profiles/{id}`** — ดึง profile ที่บันทึกไว้
- **GET `/health`** — ตรวจสอบสถานะ service

## Database Schema

```sql
profile_db.profiles (
  id UUID PK default gen_random_uuid(),
  base64_data TEXT NOT NULL,
  mime_type VARCHAR(100),
  file_name VARCHAR(255),
  created_at TIMESTAMPTZ default NOW()
)

user_db.users (
  id BIGSERIAL PK,
  first_name, last_name VARCHAR(100) NOT NULL,
  email VARCHAR(255) NOT NULL,
  phone VARCHAR(50) NOT NULL,
  birth_day DATE NOT NULL,
  occupation VARCHAR(100) NOT NULL,
  sex VARCHAR(10) NOT NULL CHECK (sex IN ('Male','Female')),
  profile_id UUID NOT NULL,     -- logical ref ไปยัง profile_db.profiles
  created_at TIMESTAMPTZ default NOW()
)
```

ไม่มี foreign key ข้าม schema — แต่ละ service เป็นเจ้าของข้อมูลของตัวเอง (ขอบเขตของ microservice)

## การพัฒนาแบบ Local (ไม่ใช้ Docker)

### ต้องติดตั้งก่อน
- .NET 10 SDK
- Go 1.26.1+
- Node.js 20+
- PostgreSQL 16 (รัน schema จาก `db/init/01-init.sql`)

### รันแต่ละ service
```bash
# profile-service
cd services/profile-service
DB_HOST=localhost DB_USER=postgres DB_PASSWORD=postgres DB_NAME=appdb \
  go run .

# user-service
cd services/user-service
dotnet run

# frontend
cd frontend
npm install
npm run dev
```

## หมายเหตุ
- Profile (Base64) เก็บในคอลัมน์ `TEXT` ของ DB — ถ้ารูปใหญ่มากควรย้ายไป object storage (S3/MinIO) ในอนาคต
