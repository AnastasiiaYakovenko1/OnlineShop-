// OnlineShopReviews: MongoDB validators matching the Lab 01 document model.
db=db.getSiblingDB("OnlineShopReviews");
db.createCollection("reviews",{validator:{$jsonSchema:{bsonType:"object",required:["productId","customerId","rating","text","createdAt","productSnapshot","comments","helpfulVotes","isPublished"],properties:{
 productId:{bsonType:"string"},customerId:{bsonType:"string"},rating:{bsonType:"int",minimum:1,maximum:5},text:{bsonType:"string"},createdAt:{bsonType:"date"},
 productSnapshot:{bsonType:"object",required:["name","priceAtReview","category"],properties:{name:{bsonType:"string"},priceAtReview:{bsonType:["decimal","double","int","long"],minimum:0},category:{bsonType:"string"}}},
 comments:{bsonType:"array",items:{bsonType:"object",required:["authorId","text","createdAt"],properties:{authorId:{bsonType:"string"},text:{bsonType:"string"},createdAt:{bsonType:"date"}}}},
 helpfulVotes:{bsonType:"int",minimum:0},isPublished:{bsonType:"bool"}
}}},validationLevel:"strict",validationAction:"error"});
db.createCollection("discussions",{validator:{$jsonSchema:{bsonType:"object",required:["productId","title","authorId","reviewId","messages","createdAt","isClosed"],properties:{
 productId:{bsonType:"string"},title:{bsonType:"string"},authorId:{bsonType:"string"},reviewId:{bsonType:["objectId","null"]},
 messages:{bsonType:"array",items:{bsonType:"object",required:["authorId","text","createdAt","replies"],properties:{authorId:{bsonType:"string"},text:{bsonType:"string"},createdAt:{bsonType:"date"},replies:{bsonType:"array",items:{bsonType:"object",required:["authorId","text","createdAt"],properties:{authorId:{bsonType:"string"},text:{bsonType:"string"},createdAt:{bsonType:"date"}}}}}}},
 createdAt:{bsonType:"date"},isClosed:{bsonType:"bool"}
}}},validationLevel:"strict",validationAction:"error"});
db.createCollection("ratings",{validator:{$jsonSchema:{bsonType:"object",required:["productId","customerId","score","createdAt"],properties:{productId:{bsonType:"string"},customerId:{bsonType:"string"},score:{bsonType:"int",minimum:1,maximum:5},createdAt:{bsonType:"date"}}}},validationLevel:"strict",validationAction:"error"});
