
# MongoDB Examples

## Призначення

MongoDB — документно-орієнтована база даних, яка зберігає інформацію у форматі BSON.

Нижче наведені приклади документів для предметної області інтернет-магазину.

## 1. Колекція products

```javascript
db.products.insertOne({
    productName: "Laptop",
    sku: "LAP-001",
    price: 25000.00,
    isAvailable: true,
    createdAt: new Date()
});
```

## 2. Колекція customers

```javascript
db.customers.insertOne({
    firstName: "Ivan",
    lastName: "Petrenko",
    email: "ivan@example.com",
    phone: "+380000000000",
    createdAt: new Date()
});
```

## 3. Колекція orders

```javascript
db.orders.insertOne({
    orderNumber: "ORD-001",
    customerId: 1,
    orderDate: new Date(),
    status: "New",
    totalAmount: 25000.00,
    items: [
        {
            productId: 1,
            quantity: 1,
            unitPrice: 25000.00
        }
    ]
});
```

## 4. Пошук товарів

```javascript
db.products.find({
    isAvailable: true
});
```

## 5. Сортування товарів за ціною

```javascript
db.products.find().sort({
    price: 1
});
```

## 6. Оновлення статусу замовлення

```javascript
db.orders.updateOne(
    { orderNumber: "ORD-001" },
    {
        $set: {
            status: "Processing"
        }
    }
);
```

## Висновок

MongoDB дозволяє зберігати дані у вигляді гнучких документів.
На відміну від реляційної моделі SQL Server, документи можуть містити вкладені масиви та об'єкти.
