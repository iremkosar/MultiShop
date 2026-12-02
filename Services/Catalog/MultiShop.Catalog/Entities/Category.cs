using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MultiShop.Catalog.Entities
{
    public class Category
    {
        [BsonId] //Id olduğunu göstermek için
        [BsonRepresentation(BsonType.ObjectId)]  //benzersiz olduğunu göstermek için
        public string CategoryID { get; set; }
        public string CategoryName { get; set; }
       
    }
}
