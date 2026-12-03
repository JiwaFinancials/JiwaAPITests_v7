using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using NUnit.Framework;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Inventory
{
    public class OtherDescription : InventoryTestBase
    {
        #region "Other Descriptions"
        [Test]
        public async Task InventoryItem_OtherDescriptions()
        {
            // Create an inventory item for the other description routes.
            InventoryItem item = await CreateInventoryItemAsync("Other Description Item");

            // Read all other descriptions for the inventory item.
            await Client.GetAsync(new InventoryOtherDescriptionsGETManyRequest() { InventoryID = item.InventoryID });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            // Create another description for the inventory item.
            InventoryOtherDescription description = await Client.PostAsync(new InventoryOtherDescriptionPOSTRequest()
            {
                InventoryID = item.InventoryID,
                Description = "Other " + RandomString(4)
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            // Read, update, verify and delete the other description.
            InventoryOtherDescription got = await Client.GetAsync(new InventoryOtherDescriptionGETRequest()
            {
                InventoryID = item.InventoryID,
                OtherDescriptionID = description.OtherDescriptionID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            InventoryOtherDescription patched = await Client.PatchAsync(new InventoryOtherDescriptionPATCHRequest()
            {
                InventoryID = item.InventoryID,
                OtherDescriptionID = description.OtherDescriptionID,
                Description = "Updated " + RandomString(4)
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            got = await Client.GetAsync(new InventoryOtherDescriptionGETRequest()
            {
                InventoryID = item.InventoryID,
                OtherDescriptionID = description.OtherDescriptionID
            });
            Assert.That(got.Description, Is.EqualTo(patched.Description));

            await Client.DeleteAsync(new InventoryOtherDescriptionDELETERequest()
            {
                InventoryID = item.InventoryID,
                OtherDescriptionID = description.OtherDescriptionID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Delete the temporary inventory item.
            await DeleteInventoryItemAsync(item.InventoryID);
        }
        #endregion
    }
}

