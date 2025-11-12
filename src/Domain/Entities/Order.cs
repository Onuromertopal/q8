using Domain.Common;

namespace Domain.Entities
{
    public class Order : BaseEntity
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
