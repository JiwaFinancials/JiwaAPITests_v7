using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using JiwaFinancials.Jiwa.JiwaServiceModel.Debtors;
using NUnit.Framework;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Inventory
{
    public class DebtorSpecificPrice : InventoryTestBase
    {
        #region "Debtor Specific Prices"
        [Test]
        public async Task InventoryItem_DebtorSpecificPrices()
        {
            // Create an inventory item for the debtor specific price routes.
            InventoryItem item = await CreateInventoryItemAsync("Debtor Specific Price Item");

            // Read all debtor specific prices for the inventory item.
            await Client.GetAsync(new InventoryDebtorSpecificPricesGETManyRequest() { InventoryID = item.InventoryID });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            // Create a debtor for the specific price lifecycle.
            Debtor debtor = await Client.PostAsync(new DebtorPOSTRequest()
            {
                AccountNo = RandomString(5),
                Name = "Inventory Specific Price Debtor",
                EmailAddress = "specific.price@jiwa.test"
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            InventoryDebtorPrice price = await Client.PostAsync(new InventoryDebtorSpecificPricePOSTRequest()
            {
                InventoryID = item.InventoryID,
                DebtorID = debtor.DebtorID,
                Price = 11.25M,
                Note = "Debtor specific price"
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            await Client.GetAsync(new InventoryDebtorSpecificPriceGETRequest()
            {
                InventoryID = item.InventoryID,
                DebtorSpecificPriceID = price.DebtorSpecificPriceID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            await Client.PatchAsync(new InventoryDebtorSpecificPricePATCHRequest()
            {
                InventoryID = item.InventoryID,
                DebtorSpecificPriceID = price.DebtorSpecificPriceID,
                Price = 13.75M,
                Note = "Updated debtor specific price"
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            await Client.DeleteAsync(new InventoryDebtorSpecificPriceDELETERequest()
            {
                InventoryID = item.InventoryID,
                DebtorSpecificPriceID = price.DebtorSpecificPriceID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            await Client.DeleteAsync(new DebtorDELETERequest() { DebtorID = debtor.DebtorID });

            // Delete the temporary inventory item.
            await DeleteInventoryItemAsync(item.InventoryID);
        }
        #endregion
    }
}
