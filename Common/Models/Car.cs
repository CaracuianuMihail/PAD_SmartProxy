using System.Collections.Generic;

namespace Common.Models
{
    public class Car : MongoDocument
    {
        public string Make {  get; set; }
        public List<string> Model { get; set; }
        public decimal? Price { get; set; }
        public string Description { get; set; }
    }
}