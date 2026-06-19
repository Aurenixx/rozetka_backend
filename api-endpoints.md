# 🌐 REST API — Эндпоинты интернет-магазина

> Base URL: `https://localhost:5001/api`
> Формат: JSON
> Авторизация: Bearer JWT (передаётся в заголовке `Authorization: Bearer <token>`)
> 🔓 — публичный доступ | 🔐 — требует JWT | 👑 — только Admin

---

## Легенда статус-кодов

| Код | Значение |
|-----|----------|
| 200 | Успешно |
| 201 | Создано |
| 400 | Ошибка валидации |
| 401 | Не авторизован |
| 403 | Нет прав |
| 404 | Не найдено |
| 409 | Конфликт (напр., email уже занят) |

---

## 🔑 AUTH — Авторизация

### POST `/auth/register` 🔓
Регистрация нового пользователя.

**Request:**
```json
{
  "firstName": "Иван",
  "lastName":  "Петров",
  "email":     "ivan@example.com",
  "password":  "StrongPass123!",
  "phoneNumber": "+380501234567"
}
```

**Response `201`:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "customer": {
    "id": 1,
    "firstName": "Иван",
    "lastName":  "Петров",
    "email":     "ivan@example.com",
    "role":      "Customer"
  }
}
```

---

### POST `/auth/login` 🔓
Вход в систему, получение токена.

**Request:**
```json
{
  "email":    "ivan@example.com",
  "password": "StrongPass123!"
}
```

**Response `200`:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "customer": {
    "id": 1,
    "firstName": "Иван",
    "lastName":  "Петров",
    "email":     "ivan@example.com",
    "role":      "Customer"
  }
}
```

> **Как использовать токен:**
> Все защищённые запросы должны содержать заголовок:
> `Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...`

---

## 👤 CUSTOMERS — Пользователи

### GET `/customers/me` 🔐
Получить профиль текущего пользователя.

**Response `200`:**
```json
{
  "id": 1,
  "firstName":   "Иван",
  "lastName":    "Петров",
  "email":       "ivan@example.com",
  "phoneNumber": "+380501234567",
  "address":     "Харків, вул. Сумська, 1",
  "createdAt":   "2024-01-15T10:30:00Z"
}
```

---

### PUT `/customers/me` 🔐
Обновить профиль текущего пользователя.

**Request:**
```json
{
  "firstName":   "Иван",
  "lastName":    "Петров",
  "phoneNumber": "+380501234567",
  "address":     "Харків, вул. Сумська, 1"
}
```

**Response `200`:** _(обновлённый профиль, тот же формат что GET /customers/me)_

---

### GET `/customers` 👑
Список всех пользователей (только для Admin).

**Response `200`:**
```json
[
  {
    "id": 1,
    "firstName": "Иван",
    "lastName":  "Петров",
    "email":     "ivan@example.com",
    "role":      "Customer",
    "createdAt": "2024-01-15T10:30:00Z"
  }
]
```

---

## 📂 CATEGORIES — Категории

### GET `/categories` 🔓
Список всех категорий.

**Response `200`:**
```json
[
  {
    "id":          1,
    "name":        "Смартфони",
    "description": "Мобільні телефони та аксесуари",
    "imageUrl":    "https://cdn.example.com/cats/phones.jpg",
    "parentCategoryId": null
  },
  {
    "id":          5,
    "name":        "Android-смартфони",
    "description": null,
    "imageUrl":    null,
    "parentCategoryId": 1
  }
]
```

---

### GET `/categories/{id}` 🔓
Одна категория по ID.

**Response `200`:**
```json
{
  "id":          1,
  "name":        "Смартфони",
  "description": "Мобільні телефони та аксесуари",
  "imageUrl":    "https://cdn.example.com/cats/phones.jpg",
  "parentCategoryId": null,
  "subCategories": [
    { "id": 5, "name": "Android-смартфони" }
  ]
}
```

---

### POST `/categories` 👑
Создать категорию.

**Request:**
```json
{
  "name":             "Ноутбуки",
  "description":      "Портативні комп'ютери",
  "imageUrl":         "https://cdn.example.com/cats/laptops.jpg",
  "parentCategoryId": null
}
```

**Response `201`:** _(созданная категория)_

---

### PUT `/categories/{id}` 👑
Обновить категорию.

**Request:** _(те же поля что в POST)_

**Response `200`:** _(обновлённая категория)_

---

### DELETE `/categories/{id}` 👑
Удалить категорию.

**Response `204`** _(No Content)_

---

## 🛍️ PRODUCTS — Товары

### GET `/products` 🔓
Список товаров с фильтрацией и пагинацией.

**Query параметры:**

| Параметр | Тип | Описание | Пример |
|----------|-----|----------|--------|
| `categoryId` | int | Фильтр по категории | `?categoryId=1` |
| `search` | string | Поиск по названию | `?search=iphone` |
| `minPrice` | decimal | Цена от | `?minPrice=1000` |
| `maxPrice` | decimal | Цена до | `?maxPrice=50000` |
| `page` | int | Страница (с 1) | `?page=2` |
| `pageSize` | int | Кол-во на странице | `?pageSize=20` |
| `sortBy` | string | Сортировка | `?sortBy=price_asc` |

**Response `200`:**
```json
{
  "items": [
    {
      "id":          1,
      "name":        "iPhone 15 Pro 256GB",
      "price":       42999.00,
      "stock":       15,
      "brand":       "Apple",
      "categoryId":  1,
      "categoryName":"Смартфони",
      "mainImageUrl":"https://cdn.example.com/products/1/main.jpg",
      "avgRating":   4.7,
      "reviewCount": 128
    }
  ],
  "totalCount": 243,
  "page":       1,
  "pageSize":   20,
  "totalPages": 13
}
```

---

### GET `/products/{id}` 🔓
Детальная страница товара.

**Response `200`:**
```json
{
  "id":          1,
  "name":        "iPhone 15 Pro 256GB",
  "description": "Флагманський смартфон Apple з чіпом A17 Pro...",
  "price":       42999.00,
  "stock":       15,
  "brand":       "Apple",
  "isActive":    true,
  "categoryId":  1,
  "categoryName":"Смартфони",
  "images": [
    { "id": 1, "imageUrl": "https://cdn.example.com/products/1/main.jpg",  "isMain": true },
    { "id": 2, "imageUrl": "https://cdn.example.com/products/1/front.jpg", "isMain": false }
  ],
  "avgRating":   4.7,
  "reviewCount": 128
}
```

---

### POST `/products` 👑
Создать товар.

**Request:**
```json
{
  "name":        "Samsung Galaxy S24",
  "description": "Флагман Samsung 2024 року",
  "price":       36999.00,
  "stock":       30,
  "brand":       "Samsung",
  "categoryId":  1
}
```

**Response `201`:** _(созданный товар)_

---

### PUT `/products/{id}` 👑
Обновить товар.

**Request:** _(те же поля что в POST, все необязательны)_

**Response `200`:** _(обновлённый товар)_

---

### DELETE `/products/{id}` 👑
Удалить товар (или поставить `isActive = false`).

**Response `204`**

---

## ⭐ REVIEWS — Отзывы

### GET `/products/{productId}/reviews` 🔓
Отзывы о конкретном товаре.

**Response `200`:**
```json
[
  {
    "id":           1,
    "rating":       5,
    "comment":      "Відмінний телефон, дуже задоволений!",
    "createdAt":    "2024-02-10T14:22:00Z",
    "customerName": "Іван П."
  }
]
```

---

### POST `/products/{productId}/reviews` 🔐
Оставить отзыв (только авторизованный покупатель).

**Request:**
```json
{
  "rating":  5,
  "comment": "Відмінна якість, швидка доставка!"
}
```

**Response `201`:** _(созданный отзыв)_

---

## 🛒 ORDERS — Заказы

### GET `/orders` 🔐
Список заказов текущего покупателя.

**Response `200`:**
```json
[
  {
    "id":              10,
    "status":          "Shipped",
    "totalAmount":     42999.00,
    "deliveryAddress": "Харків, вул. Сумська, 1",
    "createdAt":       "2024-03-01T09:00:00Z",
    "itemCount":       2
  }
]
```

---

### GET `/orders/{id}` 🔐
Детали заказа (только свой заказ или Admin).

**Response `200`:**
```json
{
  "id":              10,
  "status":          "Shipped",
  "totalAmount":     42999.00,
  "deliveryAddress": "Харків, вул. Сумська, 1",
  "comment":         "Подзвоніть за 30 хвилин",
  "createdAt":       "2024-03-01T09:00:00Z",
  "items": [
    {
      "productId":   1,
      "productName": "iPhone 15 Pro 256GB",
      "imageUrl":    "https://cdn.example.com/products/1/main.jpg",
      "quantity":    1,
      "unitPrice":   42999.00
    }
  ]
}
```

---

### POST `/orders` 🔐
Создать новый заказ (оформить покупку).

**Request:**
```json
{
  "deliveryAddress": "Харків, вул. Сумська, 1",
  "comment":         "Подзвоніть за 30 хвилин",
  "items": [
    { "productId": 1, "quantity": 1 },
    { "productId": 7, "quantity": 2 }
  ]
}
```

**Response `201`:** _(полная информация о созданном заказе)_

> ⚠️ Бекенд должен сам проверить наличие товара на складе и зафиксировать цену из БД, не доверяя цене от фронтенда!

---

### PATCH `/orders/{id}/status` 👑
Изменить статус заказа (только Admin).

**Request:**
```json
{
  "status": "Shipped"
}
```

**Допустимые значения status:** `Pending`, `Confirmed`, `Shipped`, `Delivered`, `Cancelled`

**Response `200`:** _(обновлённый заказ)_

---

### GET `/orders/all` 👑
Все заказы (только Admin).

**Query параметры:** `?status=Pending&page=1&pageSize=20`

**Response `200`:** _(список заказов с полями покупателя)_

---

## 🔐 JWT — Как это работает

```
1. Пользователь → POST /auth/login { email, password }
2. Сервер проверяет пароль, создаёт токен с claims:
      { sub: "1", email: "ivan@...", role: "Customer", exp: <unix timestamp> }
3. Сервер → { token: "eyJ..." }
4. Фронтенд сохраняет токен (localStorage / cookie)
5. Каждый запрос к защищённым эндпоинтам:
      Headers: { Authorization: "Bearer eyJ..." }
6. Сервер проверяет подпись токена и role
```

**Настройка в `appsettings.json`:**
```json
"JwtSettings": {
  "SecretKey": "super-secret-key-min-32-chars!!",
  "Issuer":    "ShopApi",
  "Audience":  "ShopClient",
  "ExpiresInDays": 7
}
```

**Минимальный код выдачи токена:**
```csharp
var claims = new[]
{
    new Claim(JwtRegisteredClaimNames.Sub, customer.Id.ToString()),
    new Claim(JwtRegisteredClaimNames.Email, customer.Email),
    new Claim(ClaimTypes.Role, customer.Role)
};

var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

var token = new JwtSecurityToken(
    issuer:   issuer,
    audience: audience,
    claims:   claims,
    expires:  DateTime.UtcNow.AddDays(7),
    signingCredentials: creds
);

return new JwtSecurityTokenHandler().WriteToken(token);
```

---

## Сводная таблица эндпоинтов

| Метод | URL | Доступ | Описание |
|-------|-----|--------|----------|
| POST | `/auth/register` | 🔓 | Регистрация |
| POST | `/auth/login` | 🔓 | Вход |
| GET | `/customers/me` | 🔐 | Свой профиль |
| PUT | `/customers/me` | 🔐 | Редактировать профиль |
| GET | `/customers` | 👑 | Все пользователи |
| GET | `/categories` | 🔓 | Все категории |
| GET | `/categories/{id}` | 🔓 | Категория |
| POST | `/categories` | 👑 | Создать категорию |
| PUT | `/categories/{id}` | 👑 | Обновить категорию |
| DELETE | `/categories/{id}` | 👑 | Удалить категорию |
| GET | `/products` | 🔓 | Список товаров (фильтры) |
| GET | `/products/{id}` | 🔓 | Детали товара |
| POST | `/products` | 👑 | Создать товар |
| PUT | `/products/{id}` | 👑 | Обновить товар |
| DELETE | `/products/{id}` | 👑 | Удалить товар |
| GET | `/products/{id}/reviews` | 🔓 | Отзывы товара |
| POST | `/products/{id}/reviews` | 🔐 | Оставить отзыв |
| GET | `/orders` | 🔐 | Мои заказы |
| GET | `/orders/{id}` | 🔐 | Детали заказа |
| POST | `/orders` | 🔐 | Создать заказ |
| PATCH | `/orders/{id}/status` | 👑 | Изменить статус |
| GET | `/orders/all` | 👑 | Все заказы |
