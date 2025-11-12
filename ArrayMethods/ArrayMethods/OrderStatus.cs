namespace ArrayMethods
{
    public enum OrderStatus
    {
        Created, 
        Paid, 
        Shipped, 
        Delivered, 
        Cancelled
    }

    public  class OrderStatusHelper
    {
        public  OrderStatus? Deyisim(string input)
        {
            switch (input?.ToLower())
            {
                case "created": return OrderStatus.Created;
                case "paid": return OrderStatus.Paid;
                case "shipped": return OrderStatus.Shipped;
                case "delivered": return OrderStatus.Delivered;
                case "cancelled": return OrderStatus.Cancelled;
                default: return null;
            }
        }
    }
}
