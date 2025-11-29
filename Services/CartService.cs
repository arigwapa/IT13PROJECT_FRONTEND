using crmproj.Models;

namespace crmproj.Services
{
    public class CartItem
    {
        // FIX 1: Add 'required' keyword. 
        // This tells C# "I promise I will set this value whenever I create a new CartItem"
        public required Shoe Product { get; set; } 
        
        public int Size { get; set; }
        public int Quantity { get; set; } = 1;
    }

    public class CartService
    {
        public List<CartItem> CartItems { get; private set; } = new();
        public string GuestEmail { get; private set; } = string.Empty;

        // FIX 2: Add '?' to make it nullable.
        // This is safe because you already use 'OnChange?.Invoke()' later.
        public event Action? OnChange; 

        public void AddToCart(Shoe shoe, int size)
        {
            var existingItem = CartItems.FirstOrDefault(i => i.Product.Id == shoe.Id && i.Size == size);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                // This works perfectly with 'required' because you are setting Product here
                CartItems.Add(new CartItem { Product = shoe, Size = size });
            }
            NotifyStateChanged();
        }

        public void RemoveFromCart(CartItem item)
        {
            CartItems.Remove(item);
            NotifyStateChanged();
        }

        public void SetGuestEmail(string email)
        {
            GuestEmail = email;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();

        public void ClearCart()
        {
            CartItems.Clear();
            GuestEmail = string.Empty;
            NotifyStateChanged();
        }
    }
}   