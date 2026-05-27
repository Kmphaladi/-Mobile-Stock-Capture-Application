using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MobileStockCaptureApplicationInventory
{
    internal static class Inventory
    {
        // Using a Dictionary to store inventory items with Mobile Code as the key and a tuple of Make and Quantity as the value
        private static readonly System.Collections.Generic.Dictionary<int, (string Make, int Quantity)> _items
            = new System.Collections.Generic.Dictionary<int, (string Make, int Quantity)>();

        public static bool Add(int code, string make, int quantity)
        {
            // Check if the Mobile Code already exists in the inventory
            if (_items.ContainsKey(code))
                return false;
            // Add the new item to the inventory
            _items[code] = (make, quantity);
            return true;
        }

        public static bool Delete(int code)
        {
            // Remove the item with the specified Mobile Code from the inventory and return whether the operation was successful
            return _items.Remove(code);
        }

        public static bool Find(int code, out string make, out int quantity)
        {
            // Try to find the item with the specified Mobile Code in the inventory and return its Make and Quantity if found
            if (_items.TryGetValue(code, out var entry))
            {
                make = entry.Make;
                quantity = entry.Quantity;
                return true;
            }
            // If the item is not found, set the output parameters to default values and return false
            make = string.Empty;
            quantity = 0;
            return false;
        }
    }
}
