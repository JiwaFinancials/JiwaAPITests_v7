using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using JiwaFinancials.Jiwa.JiwaServiceModel.Debtors.Classification;
using NUnit.Framework;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Inventory
{
    public class DebtorClassificationPrice : InventoryTestBase
    {
        #region "Debtor Classification Prices"
        [Test]
        public async Task InventoryItem_DebtorClassificationPrices()
        {
            // Create an inventory item for the debtor classification price routes.
            InventoryItem item = await CreateInventoryItemAsync("Debtor Classification Price Item");

            // Read all debtor classification prices for the inventory item.
            await Client.GetAsync(new InventoryDebtorClassificationPricesGETManyRequest() { InventoryID = item.InventoryID });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            // Create a debtor classification for the price lifecycle.
            DebtorClassification classification = await Client.PostAsync(new DebtorClassificationPOSTRequest()
            {
                Description = "Price Classification " + RandomString(5)
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            InventoryDebtorClassificationPrice price = await Client.PostAsync(new InventoryDebtorClassificationPricePOSTRequest()
            {
                InventoryID = item.InventoryID,
                DebtorClassificationID = classification.ClassificationID,
                Price = 12.5M,
                Note = "Classification price"
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            await Client.GetAsync(new InventoryDebtorClassificationPriceGETRequest()
            {
                InventoryID = item.InventoryID,
                DebtorClassificationPriceID = price.DebtorClassificationPriceID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            await Client.PatchAsync(new InventoryDebtorClassificationPricePATCHRequest()
            {
                InventoryID = item.InventoryID,
                DebtorClassificationPriceID = price.DebtorClassificationPriceID,
                Price = 15.5M,
                Note = "Updated classification price"
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            await Client.DeleteAsync(new InventoryDebtorClassificationPriceDELETERequest()
            {
                InventoryID = item.InventoryID,
                DebtorClassificationPriceID = price.DebtorClassificationPriceID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            await Client.DeleteAsync(new DebtorClassificationDELETERequest()
            {
                ClassificationID = classification.ClassificationID
            });

            // Delete the temporary inventory item.
            await DeleteInventoryItemAsync(item.InventoryID);
        }
        #endregion
    }
}
