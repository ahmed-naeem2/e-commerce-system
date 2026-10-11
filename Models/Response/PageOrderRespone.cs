namespace e_commerce_system.Models.Response
{
    public class PageOrderResposnse<T>
    {
        public IReadOnlyList<T> Data { get; set; } = [];

        public bool HasMore { get; set; }

        public OrderCursor ? Cursor { get; set; } 

        
    }

    public class OrderCursor
    {
        public Guid LastOrderId { get; set; }
        public DateTime LastOrderDate { get; set; }



    }
}