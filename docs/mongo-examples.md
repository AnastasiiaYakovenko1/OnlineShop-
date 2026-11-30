
# Приклади документів MongoDB — Reviews

## 1. Колекція reviews

Приклад відгуку з вкладеними коментарями:

```json
{
  "_id": "ObjectId('650000000000000000000001')",
  "productId": "PHONE-001",
  "customerId": "CUSTOMER-001",
  "rating": 5,
  "text": "Чудовий смартфон! Працює швидко.",
  "createdAt": "2026-10-10T10:00:00Z",
  "productSnapshot": {
    "name": "Samsung Galaxy S24",
    "priceAtReview": 28999.00,
    "category": "Смартфони"
  },
  "comments": [
    {
      "authorId": "CUSTOMER-002",
      "text": "Дякую за відгук!",
      "createdAt": "2026-10-11T10:00:00Z"
    }
  ],
  "helpfulVotes": 8,
  "isPublished": true
}
```

## 2. Колекція discussions

Приклад обговорення з посиланням на відгук:

```json
{
  "productId": "PHONE-001",
  "title": "Чи варто купувати Samsung Galaxy S24?",
  "authorId": "CUSTOMER-002",
  "reviewId": "ObjectId('650000000000000000000001')",
  "messages": [
    {
      "authorId": "CUSTOMER-002",
      "text": "Цікавить автономність смартфона.",
      "createdAt": "2026-10-13T10:00:00Z",
      "replies": [
        {
          "authorId": "CUSTOMER-001",
          "text": "Батареї вистачає на цілий день.",
          "createdAt": "2026-10-13T11:00:00Z"
        }
      ]
    }
  ],
  "createdAt": "2026-10-13T10:00:00Z",
  "isClosed": false
}
```

## 3. Колекція ratings

Приклад оцінки товару:

```json
{
  "productId": "PHONE-001",
  "customerId": "CUSTOMER-001",
  "score": 5,
  "createdAt": "2026-10-10T10:00:00Z"
}
```

## Використані підходи

### Embedding

Коментарі зберігаються всередині документа відгуку.
Відповіді зберігаються всередині повідомлень обговорення.
Це дозволяє отримувати пов'язані дані разом з основним документом.

### Referencing

Обговорення містить reviewId — посилання на відгук
за його ObjectId.

### Hybrid

Відгук містить productId та productSnapshot.
Це дозволяє зберігати посилання на товар і його копію
на момент створення відгуку.

### Денормалізація

Інформація про назву, категорію та ціну товару
копіюється в productSnapshot для збереження контексту
на момент написання відгуку.

### Типи даних

- `_id` та `reviewId` використовують тип ObjectId.
- `createdAt` зберігається як дата BSON Date.
- `rating`, `score` та `helpfulVotes` зберігаються як цілі числа.
- `isPublished` та `isClosed` зберігаються як булеві значення.
