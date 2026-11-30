
// =============================================
// OnlineShop - Project 3: Reviews
// Initial sample data
// =============================================

const database = db.getSiblingDB("OnlineShopReviews");

// Фіксовані ідентифікатори для тестових даних
const reviewId = ObjectId("650000000000000000000001");
const discussionId = ObjectId("650000000000000000000002");

// =============================================
// 1. Reviews
// Відгуки з вкладеними коментарями
// =============================================

database.reviews.updateOne(
    { _id: reviewId },
    {
        $setOnInsert: {
            productId: "PHONE-001",
            customerId: "CUSTOMER-001",
            rating: NumberInt(5),
            text: "Чудовий смартфон! Працює швидко.",
            createdAt: ISODate("2026-10-10T10:00:00Z"),

            // Денормалізована копія інформації про товар
            productSnapshot: {
                name: "Samsung Galaxy S24",
                priceAtReview: 28999.00,
                category: "Смартфони"
            },

            // Вкладені документи коментарів
            comments: [
                {
                    authorId: "CUSTOMER-002",
                    text: "Дякую за відгук!",
                    createdAt: ISODate("2026-10-11T12:00:00Z")
                },
                {
                    authorId: "CUSTOMER-003",
                    text: "Також користуюся цією моделлю.",
                    createdAt: ISODate("2026-10-12T14:00:00Z")
                }
            ],

            helpfulVotes: NumberInt(8),
            isPublished: true
        }
    },
    { upsert: true }
);

// =============================================
// 2. Discussions
// Обговорення з вкладеними повідомленнями
// =============================================

database.discussions.updateOne(
    { _id: discussionId },
    {
        $setOnInsert: {
            productId: "PHONE-001",
            title: "Чи варто купувати Samsung Galaxy S24?",
            authorId: "CUSTOMER-002",

            // Посилання на документ відгуку
            reviewId: reviewId,

            messages: [
                {
                    authorId: "CUSTOMER-002",
                    text: "Цікавить автономність смартфона.",
                    createdAt: ISODate("2026-10-13T09:00:00Z"),
                    replies: [
                        {
                            authorId: "CUSTOMER-001",
                            text: "Батареї вистачає на цілий день.",
                            createdAt: ISODate("2026-10-13T10:00:00Z")
                        }
                    ]
                }
            ],

            createdAt: ISODate("2026-10-13T09:00:00Z"),
            isClosed: false
        }
    },
    { upsert: true }
);

// =============================================
// 3. Ratings
// Оцінки товарів
// =============================================

database.ratings.updateOne(
    {
        productId: "PHONE-001",
        customerId: "CUSTOMER-001"
    },
    {
        $setOnInsert: {
            productId: "PHONE-001",
            customerId: "CUSTOMER-001",
            score: NumberInt(5),
            createdAt: ISODate("2026-10-10T10:00:00Z")
        }
    },
    { upsert: true }
);

database.ratings.updateOne(
    {
        productId: "LAPTOP-001",
        customerId: "CUSTOMER-002"
    },
    {
        $setOnInsert: {
            productId: "LAPTOP-001",
            customerId: "CUSTOMER-002",
            score: NumberInt(4),
            createdAt: ISODate("2026-10-14T11:00:00Z")
        }
    },
    { upsert: true }
);

// =============================================
// Перевірка результату
// =============================================

print("Reviews:");
printjson(database.reviews.find().toArray());

print("Discussions:");
printjson(database.discussions.find().toArray());

print("Ratings:");
printjson(database.ratings.find().toArray());

print("Sample data inserted successfully.");
