using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project9_MongoDbOrder.Services
{
    public class MongoDbConnection
    {
        private static readonly string connectionString = "mongodb://localhost:27017"; // MongoDB bağlantı dizesi
        private static readonly string databaseName = "Db9ProjectOrder"; // Veritabanı adı
        public static string GetConnectionString()
        {
            return connectionString;
        }
        public static string GetDatabaseName()
        {
            return databaseName;
        }
        private IMongoDatabase _database;
        public MongoDbConnection()
        {
            var client = new MongoClient(GetConnectionString());
            _database = client.GetDatabase(GetDatabaseName());
        }
        public IMongoCollection<BsonDocument> GetOrdersCollection()
        {
            return _database.GetCollection<BsonDocument>("Orders");
        }
        
    }
}
