using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using NUnit.Framework;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Inventory
{
    public class Document : InventoryTestBase
    {
        #region "Documents"
        [Test]
        public async Task InventoryItem_Documents()
        {
            // Create an inventory item for the document routes.
            InventoryItem item = await CreateInventoryItemAsync("Document Item");

            // Read all documents for the inventory item.
            await Client.GetAsync(new InventoryDocumentsGETManyRequest() { InventoryID = item.InventoryID });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            // Create, read, update, verify and delete a document.
            JiwaFinancials.Jiwa.JiwaServiceModel.Documents.Document document = await Client.PostAsync(new InventoryDocumentPOSTRequest()
            {
                InventoryID = item.InventoryID,
                Description = "Inventory document " + RandomString(5)
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            await Client.GetAsync(new InventoryDocumentGETRequest()
            {
                InventoryID = item.InventoryID,
                DocumentID = document.DocumentID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            JiwaFinancials.Jiwa.JiwaServiceModel.Documents.Document patched = await Client.PatchAsync(new InventoryDocumentPATCHRequest()
            {
                InventoryID = item.InventoryID,
                DocumentID = document.DocumentID,
                Description = "Updated " + RandomString(5)
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            await Client.DeleteAsync(new InventoryDocumentDELETERequest()
            {
                InventoryID = item.InventoryID,
                DocumentID = document.DocumentID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Delete the temporary inventory item.
            await DeleteInventoryItemAsync(item.InventoryID);
        }
        #endregion
    }
}
