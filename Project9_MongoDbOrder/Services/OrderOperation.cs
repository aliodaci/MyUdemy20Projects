using MongoDB.Bson;
using MongoDB.Driver;
using Project9_MongoDbOrder.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Project9_MongoDbOrder.Services
{
    public class OrderOperation
    {
        public void AddOrder(Order order)
        {
            // MongoDB bağlantısı ve ekleme işlemleri burada yapılacak.
            // Örnek olarak, MongoDbConnection sınıfını kullanarak veritabanına bağlanabiliriz.
            var mongoDbConnection = new MongoDbConnection();
            var ordersCollection = mongoDbConnection.GetOrdersCollection();
            // Yeni sipariş belgesi oluşturma
            var orderDocument = new BsonDocument
            {
                //{ "OrderId", order.OrderId },
                { "CustomerName", order.CustomerName },
                { "District", order.District },
                { "City", order.City },
                { "TotalPrice", order.TotalPrice }
            };
            // Siparişi koleksiyona ekleme
            ordersCollection.InsertOne(orderDocument);
        }

        public List<Order> GetAllOrders()
        {
            // MongoDB bağlantısı ve tüm siparişleri alma işlemleri burada yapılacak.
            var mongoDbConnection = new MongoDbConnection();
            var ordersCollection = mongoDbConnection.GetOrdersCollection();
            // Tüm siparişleri listeleme
            var orderDocuments = ordersCollection.Find(new BsonDocument()).ToList();
            // Sipariş belgelerini Order nesnelerine dönüştürme
            var orders = new List<Order>();
            foreach (var doc in orderDocuments)
            {
                orders.Add(new Order
                {
                    OrderId = doc["_id"].ToString(), // Eğer OrderId'yi kullanmak isterseniz
                    CustomerName = doc["CustomerName"].AsString,
                    District = doc["District"].AsString,
                    City = doc["City"].AsString,
                    TotalPrice = doc["TotalPrice"].AsDecimal
                });

            }
            return orders;
        }   

        public void DeleteOrder(string orderId)
        {
            // MongoDB bağlantısı ve silme işlemleri burada yapılacak.
            var mongoDbConnection = new MongoDbConnection();
            var ordersCollection = mongoDbConnection.GetOrdersCollection();
            // Siparişi silme
            var filter = Builders<BsonDocument>.Filter.Eq("_id", new ObjectId(orderId));
            ordersCollection.DeleteOne(filter);
        }

        public void UpdateOrder(Order order)
        {
            // MongoDB bağlantısı ve güncelleme işlemleri burada yapılacak.
            var mongoDbConnection = new MongoDbConnection();
            var ordersCollection = mongoDbConnection.GetOrdersCollection();
            // Siparişi güncelleme
            var filter = Builders<BsonDocument>.Filter.Eq("_id", new ObjectId(order.OrderId));
            var update = Builders<BsonDocument>.Update
                .Set("CustomerName", order.CustomerName)
                .Set("District", order.District)
                .Set("City", order.City)
                .Set("TotalPrice", order.TotalPrice);
            ordersCollection.UpdateOne(filter, update);
        }

        public Order GetOrderById(string orderId)
        {
            // MongoDB bağlantısı ve ID'ye göre sipariş alma işlemleri burada yapılacak.
            var mongoDbConnection = new MongoDbConnection();
            var ordersCollection = mongoDbConnection.GetOrdersCollection();
            // Siparişi ID'ye göre bulma
            var filter = Builders<BsonDocument>.Filter.Eq("_id", new ObjectId(orderId));
            var orderDocument = ordersCollection.Find(filter).FirstOrDefault();
            if (orderDocument != null)
            {
                return new Order
                {
                    OrderId = orderDocument["_id"].ToString(),
                    CustomerName = orderDocument["CustomerName"].AsString,
                    District = orderDocument["District"].AsString,
                    City = orderDocument["City"].AsString,
                    TotalPrice = orderDocument["TotalPrice"].AsDecimal
                };
            }
            return null; // Sipariş bulunamazsa null döner
        }
        public Order GetById(string orderId)
        {
            //MongoDB bağlantısı ile ID sipariş numarasını ekleyip ve datagridViewde listeleme işlemleri burada yapılacak.
            var mongoDbConnection = new MongoDbConnection();
            var ordersCollection = mongoDbConnection.GetOrdersCollection();
            // Siparişi ID'ye göre bulma
            var filter = Builders<BsonDocument>.Filter.Eq("_id", new ObjectId(orderId));
            var orderDocument = ordersCollection.Find(filter).FirstOrDefault();
            if (orderDocument != null)
            {
                return new Order
                {
                    OrderId = orderDocument["_id"].ToString(),
                    CustomerName = orderDocument["CustomerName"].AsString,
                    District = orderDocument["District"].AsString,
                    City = orderDocument["City"].AsString,
                    TotalPrice = orderDocument["TotalPrice"].AsDecimal
                };
            }
            return null; // Sipariş bulunamazsa null döner

        }

    }
}
