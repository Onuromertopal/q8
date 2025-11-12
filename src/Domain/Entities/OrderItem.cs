using Domain.Common;
using System.Text.Json.Serialization;

namespace Domain.Entities
{
    public class OrderItem : BaseEntity
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public Product Product { get; set; }
        [JsonIgnore]
        public Order Order { get; set; }
    }
}
