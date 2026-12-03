using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Inventory
{
    public class Budget : InventoryTestBase
    {
        [Test]
        public async Task InventoryItem_Budgets()
        {
            // Create an inventory item for the budget routes.
            InventoryItem item = await CreateInventoryItemAsync("Budget Item");

            try
            {
                // Read all budgets for the inventory item.
                List<InventoryBudget> budgets = await Client.GetAsync(new InventoryBudgetsGETManyRequest()
                {
                    InventoryID = item.InventoryID
                });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

                // Read the budgets for the first logical warehouse when one is returned.
                if (budgets.Count > 0)
                {
                    string logicalWarehouseId = ReadString(budgets[0], "LogicalWarehouseID");
                    if (!string.IsNullOrWhiteSpace(logicalWarehouseId))
                    {
                        await Client.GetAsync(new InventoryBudgetsGETManyRequest()
                        {
                            InventoryID = item.InventoryID,
                            LogicalWarehouseID = logicalWarehouseId
                        });
                        Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                    }
                }
            }
            finally
            {
                await DeleteInventoryItemAsync(item.InventoryID);
            }
        }
    }
}
