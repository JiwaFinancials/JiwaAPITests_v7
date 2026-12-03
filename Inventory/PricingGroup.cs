using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory.PricingGroup;
using NUnit.Framework;
using ServiceStack;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Inventory
{
    public class PricingGroup : JiwaAPITest_v7
    {
        [Test]
        public async Task InventoryPricingGroup_CRUD()
        {
            InventoryPricingGroupPOSTRequest createReq = new InventoryPricingGroupPOSTRequest()
            {
                Description = "Inventory Pricing Group " + RandomString(5)
            };

            InventoryPricingGroup created = await Client.PostAsync(createReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(created.PricingGroupID, !Is.Null);

            bool deleted = false;
            try
            {
                List<InventoryPricingGroup> many = await Client.GetAsync(new InventoryPricingGroupsGETManyRequest());
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(many.Any(x => x.PricingGroupID == created.PricingGroupID), Is.True);

                InventoryPricingGroup got = await Client.GetAsync(new InventoryPricingGroupGETRequest()
                {
                    PricingGroupID = created.PricingGroupID
                });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

                InventoryPricingGroup patched = await Client.PatchAsync(new InventoryPricingGroupPATCHRequest()
                {
                    PricingGroupID = created.PricingGroupID,
                    Description = "Updated " + RandomString(5)
                });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

                got = await Client.GetAsync(new InventoryPricingGroupGETRequest() { PricingGroupID = created.PricingGroupID });
                Assert.That(got.Description, Is.EqualTo(patched.Description));

                await Client.DeleteAsync(new InventoryPricingGroupDELETERequest()
                {
                    PricingGroupID = created.PricingGroupID
                });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
                deleted = true;

                WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    await Client.GetAsync(new InventoryPricingGroupGETRequest()
                    {
                        PricingGroupID = created.PricingGroupID
                    });
                });
                Assert.That(ex.StatusCode, Is.EqualTo(404));
            }
            finally
            {
                if (!deleted)
                {
                    await Client.DeleteAsync(new InventoryPricingGroupDELETERequest()
                    {
                        PricingGroupID = created.PricingGroupID
                    });
                }
            }
        }
    }
}
