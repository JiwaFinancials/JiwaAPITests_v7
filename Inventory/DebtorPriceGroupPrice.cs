using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using JiwaFinancials.Jiwa.JiwaServiceModel.Debtors.PricingGroup;
using NUnit.Framework;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Inventory
{
    public class DebtorPriceGroupPrice : InventoryTestBase
    {
        #region "Debtor Price Group Prices"
        [Test]
        public async Task InventoryItem_DebtorPriceGroupPrices()
        {
            // Create an inventory item for the debtor price group routes.
            InventoryItem item = await CreateInventoryItemAsync("Debtor Price Group Item");

            // Read all debtor price group prices for the inventory item.
            await Client.GetAsync(new InventoryDebtorPriceGroupPricesGETManyRequest() { InventoryID = item.InventoryID });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            // Create a debtor pricing group for the price lifecycle.
            DebtorPricingGroup pricingGroup = await Client.PostAsync(new DebtorPricingGroupPOSTRequest()
            {
                Description = "Inventory Price Group " + RandomString(5)
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            InventoryDebtorPriceGroupInventorySpecific price = await Client.PostAsync(new InventoryDebtorPriceGroupPricePOSTRequest()
            {
                InventoryID = item.InventoryID,
                DebtorPriceGroupID = pricingGroup.PricingGroupID,
                Price = 14.25M,
                Note = "Price group price"
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            await Client.GetAsync(new InventoryDebtorPriceGroupPriceGETRequest()
            {
                InventoryID = item.InventoryID,
                DebtorPriceGroupInventorySpecificID = price.DebtorPriceGroupInventorySpecificID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            await Client.PatchAsync(new InventoryDebtorPriceGroupPricePATCHRequest()
            {
                InventoryID = item.InventoryID,
                DebtorPriceGroupInventorySpecificID = price.DebtorPriceGroupInventorySpecificID,
                Price = 16.75M,
                Note = "Updated price group price"
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            await Client.DeleteAsync(new InventoryDebtorPriceGroupPriceDELETERequest()
            {
                InventoryID = item.InventoryID,
                DebtorPriceGroupInventorySpecificID = price.DebtorPriceGroupInventorySpecificID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            await Client.DeleteAsync(new DebtorPricingGroupDELETERequest()
            {
                PricingGroupID = pricingGroup.PricingGroupID
            });

            // Delete the temporary inventory item.
            await DeleteInventoryItemAsync(item.InventoryID);
        }
        #endregion
    }
}
