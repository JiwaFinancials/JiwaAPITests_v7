using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using NUnit.Framework;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Inventory
{
    public class UpSell : InventoryTestBase
    {
        #region "Up Sells"
        [Test]
        public async Task InventoryItem_UpSells()
        {
            // Create inventory items for the up-sell routes.
            InventoryItem item = await CreateInventoryItemAsync("Up Sell Parent");
            InventoryItem linkedItem = await CreateInventoryItemAsync("Up Sell Linked");

            // Read all up sells for the inventory item.
            await Client.GetAsync(new InventoryUpSellsGETManyRequest() { InventoryID = item.InventoryID });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            // Create an up sell for the inventory item.
            InventoryUpSell upSell = await Client.PostAsync(new InventoryUpSellPOSTRequest()
            {
                InventoryID = item.InventoryID,
                UpSellInventoryID = linkedItem.InventoryID,
                UpSellQuantity = 1
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            // Read, update, verify and delete the up sell.
            InventoryUpSell got = await Client.GetAsync(new InventoryUpSellGETRequest()
            {
                InventoryID = item.InventoryID,
                UpSellID = upSell.UpSellID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            InventoryUpSell patched = await Client.PatchAsync(new InventoryUpSellPATCHRequest()
            {
                InventoryID = item.InventoryID,
                UpSellID = upSell.UpSellID,
                UpSellQuantity = 2
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            got = await Client.GetAsync(new InventoryUpSellGETRequest()
            {
                InventoryID = item.InventoryID,
                UpSellID = upSell.UpSellID
            });
            Assert.That(got.UpSellQuantity, Is.EqualTo(patched.UpSellQuantity));

            await Client.DeleteAsync(new InventoryUpSellDELETERequest()
            {
                InventoryID = item.InventoryID,
                UpSellID = upSell.UpSellID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Delete the temporary inventory items.
            await DeleteInventoryItemAsync(item.InventoryID);
            await DeleteInventoryItemAsync(linkedItem.InventoryID);
        }
        #endregion
    }
}

