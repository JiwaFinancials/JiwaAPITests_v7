using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory.Category;
using NUnit.Framework;
using ServiceStack;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Inventory
{
    public class Category : JiwaAPITest_v7
    {
        [Test]
        public async Task InventoryCategory_CRUD()
        {
            InventoryCategoryPOSTRequest createReq = new InventoryCategoryPOSTRequest()
            {
                CategoryNo = 1,
                Description = "Inventory Category " + RandomString(5)
            };

            InventoryCategory created = await Client.PostAsync(createReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(created.CategoryID, !Is.Null);

            bool deleted = false;
            try
            {
                InventoryCategory got = await Client.GetAsync(new InventoryCategoryGETRequest()
                {
                    CategoryID = created.CategoryID
                });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

                InventoryCategory patched = await Client.PatchAsync(new InventoryCategoryPATCHRequest()
                {
                    CategoryID = created.CategoryID,
                    Description = "Updated " + RandomString(5)
                });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

                got = await Client.GetAsync(new InventoryCategoryGETRequest() { CategoryID = created.CategoryID });
                Assert.That(got.Description, Is.EqualTo(patched.Description));

                await Client.DeleteAsync(new InventoryCategoryDELETERequest() { CategoryID = created.CategoryID });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
                deleted = true;

                WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    await Client.GetAsync(new InventoryCategoryGETRequest() { CategoryID = created.CategoryID });
                });
                Assert.That(ex.StatusCode, Is.EqualTo(404));
            }
            finally
            {
                if (!deleted)
                {
                    await Client.DeleteAsync(new InventoryCategoryDELETERequest() { CategoryID = created.CategoryID });
                }
            }
        }
    }
}
