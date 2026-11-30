
// =============================================
// OnlineShop - Project 3: Reviews
// MongoDB collections and validators
// =============================================

const database = db.getSiblingDB("OnlineShopReviews");

// =============================================
// 1. Reviews
// Відгуки покупців
// =============================================

const reviewsValidator = {
    $jsonSchema: {
        bsonType: "object",
        required: [
            "productId",
            "customerId",
            "rating",
            "text",
            "createdAt"
        ],
        properties: {
            productId: {
                bsonType: "string",
                description: "Product identifier"
            },
            customerId: {
                bsonType: "string",
                description: "Customer identifier"
            },
            rating: {
                bsonType: "int",
                minimum: 1,
                maximum: 5
            },
            text: {
                bsonType: "string"
            },
            createdAt: {
                bsonType: "date"
            },
            productSnapshot: {
                bsonType: "object",
                required: ["name", "priceAtReview", "category"],
                properties: {
                    name: {
                        bsonType: "string"
                    },
                    priceAtReview: {
                        bsonType: ["double", "int", "long", "decimal"],
                        minimum: 0
                    },
                    category: {
                        bsonType: "string"
                    }
                }
            },
            comments: {
                bsonType: "array",
                items: {
                    bsonType: "object",
                    required: ["authorId", "text", "createdAt"],
                    properties: {
                        authorId: {
                            bsonType: "string"
                        },
                        text: {
                            bsonType: "string"
                        },
                        createdAt: {
                            bsonType: "date"
                        }
                    }
                }
            },
            helpfulVotes: {
                bsonType: "int",
                minimum: 0
            },
            isPublished: {
                bsonType: "bool"
            }
        }
    }
};

// =============================================
// 2. Discussions
// Обговорення товарів
// =============================================

const discussionsValidator = {
    $jsonSchema: {
        bsonType: "object",
        required: [
            "productId",
            "title",
            "authorId",
            "createdAt"
        ],
        properties: {
            productId: {
                bsonType: "string"
            },
            title: {
                bsonType: "string"
            },
            authorId: {
                bsonType: "string"
            },
            reviewId: {
                bsonType: ["objectId", "null"]
            },
            messages: {
                bsonType: "array",
                items: {
                    bsonType: "object",
                    required: [
                        "authorId",
                        "text",
                        "createdAt"
                    ],
                    properties: {
                        authorId: {
                            bsonType: "string"
                        },
                        text: {
                            bsonType: "string"
                        },
                        createdAt: {
                            bsonType: "date"
                        },
                        replies: {
                            bsonType: "array",
                            items: {
                                bsonType: "object",
                                required: [
                                    "authorId",
                                    "text",
                                    "createdAt"
                                ],
                                properties: {
                                    authorId: {
                                        bsonType: "string"
                                    },
                                    text: {
                                        bsonType: "string"
                                    },
                                    createdAt: {
                                        bsonType: "date"
                                    }
                                }
                            }
                        }
                    }
                }
            },
            createdAt: {
                bsonType: "date"
            },
            isClosed: {
                bsonType: "bool"
            }
        }
    }
};

// =============================================
// 3. Ratings
// Оцінки товарів
// =============================================

const ratingsValidator = {
    $jsonSchema: {
        bsonType: "object",
        required: [
            "productId",
            "customerId",
            "score",
            "createdAt"
        ],
        properties: {
            productId: {
                bsonType: "string"
            },
            customerId: {
                bsonType: "string"
            },
            score: {
                bsonType: "int",
                minimum: 1,
                maximum: 5
            },
            createdAt: {
                bsonType: "date"
            }
        }
    }
};

// =============================================
// Створення або оновлення колекцій
// =============================================

function createOrUpdateCollection(name, validator) {
    const collections = database.getCollectionNames();

    if (!collections.includes(name)) {
        database.createCollection(name, {
            validator: validator,
            validationLevel: "strict",
            validationAction: "error"
        });
    } else {
        database.runCommand({
            collMod: name,
            validator: validator,
            validationLevel: "strict",
            validationAction: "error"
        });
    }
}

createOrUpdateCollection("reviews", reviewsValidator);
createOrUpdateCollection("discussions", discussionsValidator);
createOrUpdateCollection("ratings", ratingsValidator);

// =============================================
// Індекси для швидкого пошуку
// =============================================

database.reviews.createIndex({
    productId: 1,
    createdAt: -1
});

database.reviews.createIndex({
    customerId: 1
});

database.discussions.createIndex({
    productId: 1,
    createdAt: -1
});

database.discussions.createIndex({
    reviewId: 1
});

database.ratings.createIndex(
    {
        productId: 1,
        customerId: 1
    },
    {
        unique: true
    }
);

print("Collections, validators and indexes created successfully.");
