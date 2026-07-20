using Microsoft.CodeAnalysis.Editing;
using SimpleShopApi.Common.Base;
using SimpleShopApi.Modules.Catalog.ProductAgg.Models;

namespace SimpleShopApi.Models.InventoryAgg
{
    public class Inventory:EntityBase<long>
    {
        public long ProductId { get; set; }
        public Product Product { get; set; }

        public int Quantity { get; set; }
        public List<InventoryOperation> InventoryOperations { get; set; }
        private Inventory() { }

        public void AddPurchaseOperation(long orderItemId,int quantity)
        {
            ValidateQuantity(quantity);
            if (quantity < Quantity)
            {

            }

            if (InventoryOperations.Any(x => x.OrderItemId == orderItemId))
                throw new ArgumentException("Purchase operation for this item is already registered");
            var op = new InventoryOperation()
            {
                Message = "User Purchase",
                Quantity = -quantity,
                OperatorId = 0,
                OperatorName = "System",
                OrderItemId = orderItemId,
                IsPurchaseOperation = true
            };
            InventoryOperations.Add(op);
            Quantity -= op.Quantity;
        }



        public void AddReduceOperation(int quantity, long operatorId, string operatorName, string message)
        {
            ValidateQuantity(quantity);
            var op = new InventoryOperation()
            {
                Message = message,
                Quantity = -quantity,
                OperatorId = operatorId,
                OperatorName = operatorName,
                IsPurchaseOperation = false
            };
            InventoryOperations.Add(op);
            Quantity -= op.Quantity;
        }
        public void AddIncreaseOperation(int quantity,long operatorId,string operatorName,string message="") 
        {
            ValidateQuantity(quantity);
            var op = new InventoryOperation()
            {
                Message = message,
                Quantity = quantity,
                OperatorId = operatorId,
                OperatorName = operatorName,
                IsPurchaseOperation = false
            };
            InventoryOperations.Add(op);
            Quantity += op.Quantity;
        }

        private static void ValidateQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be bigger than 0");
        }
    }
}
