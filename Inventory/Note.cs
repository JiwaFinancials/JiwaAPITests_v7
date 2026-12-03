using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using NUnit.Framework;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Inventory
{
    public class Note : InventoryTestBase
    {
        #region "Notes"
        [Test]
        public async Task InventoryItem_Notes()
        {
            // Create an inventory item for the note routes.
            InventoryItem item = await CreateInventoryItemAsync("Note Item");

            // Read all notes for the inventory item.
            await Client.GetAsync(new InventoryNotesGETManyRequest() { InventoryID = item.InventoryID });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            // Create, read, update, verify and delete a note.
            JiwaFinancials.Jiwa.JiwaServiceModel.Notes.Note note = await Client.PostAsync(new InventoryNotePOSTRequest()
            {
                InventoryID = item.InventoryID,
                NoteText = "Inventory note " + RandomString(5)
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            await Client.GetAsync(new InventoryNoteGETRequest()
            {
                InventoryID = item.InventoryID,
                NoteID = note.NoteID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            JiwaFinancials.Jiwa.JiwaServiceModel.Notes.Note patched = await Client.PatchAsync(new InventoryNotePATCHRequest()
            {
                InventoryID = item.InventoryID,
                NoteID = note.NoteID,
                NoteText = "Updated " + RandomString(5)
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            // The generated DELETE DTO does not implement IReturnVoid, so it cannot be invoked through JsonApiClient.

            // Delete the temporary inventory item.
            await DeleteInventoryItemAsync(item.InventoryID);
        }
        #endregion
    }
}
