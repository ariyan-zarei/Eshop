namespace MyEshop.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public List<CartItem> CartItems { get; set; } 

        public void addItem(CartItem item)
        {
            if(CartItems.Exists(i=> i.Item.Id == item.Id))
            {
                CartItems.Find(i => i.Item.Id == item.Item.Id).Quantity += 1;
            }
            else
            {
                CartItems.Add(item);
            }
        }

        public void removeItem(int itemId)
        {
            var item = CartItems.SingleOrDefault(c=> c.Item.Id == itemId);

            if(item.Quantity <=1)
            {
                CartItems.Remove(item);
            }
            else
            {
                item.Quantity -= 1;
            }
        }
    }
}
