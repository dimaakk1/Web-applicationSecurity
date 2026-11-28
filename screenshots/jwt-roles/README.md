# JWT access to routes with different roles (Postman)

Collection: [`postman/JWT-Roles.postman_collection.json`](../../postman/JWT-Roles.postman_collection.json)

Users: `admin` / `Admin123!` (Admin), `manager` / `Manager123!` (Manager), `user` / `User123!` (User).
Every request below sends `Authorization: Bearer <JWT>` obtained from `POST /api/auth/login`.

| # | Request | Role | Expected |
|---|---------|------|----------|
| 1 | `POST /api/auth/login` | Admin | 200 + JWT |
| 2 | `GET /api/BankAccounts` (no token) | — | 401 Unauthorized |
| 3 | `GET /api/BankAccounts` | User | 200 OK |
| 4 | `GET /api/BankAccounts/admin-only` | User | 403 Forbidden |
| 5 | `GET /api/BankAccounts/admin-only` | Admin | 200 OK |
| 6 | `GET /api/BankAccounts/manager` | Manager | 200 OK |
| 7 | `GET /api/BankAccounts/manager` | User | 403 Forbidden |
| 8 | `POST /api/BankAccounts` | Manager | 201 Created |
| 9 | `POST /api/BankAccounts` | User | 403 Forbidden |
| 10 | `DELETE /api/BankAccounts/{id}` | Manager | 403 Forbidden |
| 11 | `DELETE /api/BankAccounts/{id}` | Admin | 204 No Content |
| 12 | `GET /api/BankAccounts` (tampered JWT) | — | 401 Unauthorized |

## Screenshots

### 1. Login Admin → 200 + JWT
![1](01-login-admin.png)

### 2. No token → 401
![2](02-no-token-401.png)

### 3. User GET accounts → 200
![3](03-user-get-accounts-200.png)

### 4. User → admin-only → 403
![4](04-user-admin-only-403.png)

### 5. Admin → admin-only → 200
![5](05-admin-admin-only-200.png)

### 6. Manager → manager route → 200
![6](06-manager-route-200.png)

### 7. User → manager route → 403
![7](07-user-manager-route-403.png)

### 8. Manager POST account → 201
![8](08-manager-post-201.png)

### 9. User POST account → 403
![9](09-user-post-403.png)

### 10. Manager DELETE account → 403
![10](10-manager-delete-403.png)

### 11. Admin DELETE account → 204
![11](11-admin-delete-204.png)

### 12. Tampered JWT → 401
![12](12-tampered-jwt-401.png)
