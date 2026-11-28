# Audit notes via JWT (Postman)

Collection: [`postman/JWT-Audit.postman_collection.json`](../../postman/JWT-Audit.postman_collection.json)

Every request is logged by `AuditMiddleware` into the `AuditLogs` table (user, method, path, status, time),
including denied 401/403 requests. `AuditController` exposes the notes:

| Route | Who |
|-------|-----|
| `GET /api/Audit?username=&method=&statusCode=&take=` | Admin |
| `GET /api/Audit/{id}` | Admin |
| `GET /api/Audit/me` | Admin, Manager, User (own notes only) |

Every request sends `Authorization: Bearer <JWT>` from `POST /api/auth/login`.

| # | Request | Role | Expected |
|---|---------|------|----------|
| 1 | `GET /api/Audit?take=20` | Admin | 200, latest notes |
| 2 | `GET /api/Audit?username=manager` | Admin | 200, only manager's notes |
| 3 | `GET /api/Audit?statusCode=403` | Admin | 200, denied requests |
| 4 | `GET /api/Audit/me` | User | 200, only own notes |
| 5 | `GET /api/Audit` | User | 403 Forbidden |

## Screenshots

### 1. Admin: all audit notes → 200
![1](01-admin-all-audit.png)

### 2. Admin: notes of user `manager` → 200
![2](02-admin-audit-by-user.png)

### 3. Admin: denied requests (403) → 200
![3](03-admin-audit-denied-403.png)

### 4. User: own notes (`/me`) → 200
![4](04-user-audit-me.png)

### 5. User: all notes → 403
![5](05-user-audit-forbidden.png)
