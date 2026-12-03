using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Debtors.PricingGroup;
using NUnit.Framework;
using ServiceStack;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Debtors
{
    public class PricingGroups : JiwaAPITest_v7
    {
        [Test]
        public async Task Debtor_PricingGroups_CRUD()
        {
            // Create a pricing group
            DebtorPricingGroupPOSTRequest pricingGroupCreateReq = new DebtorPricingGroupPOSTRequest()
            {
                Description = "Test Pricing Group " + RandomString(5)
            };

            DebtorPricingGroup pricingGroupCreateRes = await Client.PostAsync(pricingGroupCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(pricingGroupCreateRes.PricingGroupID, !Is.Null);
            Assert.That(pricingGroupCreateRes.Description, Is.EqualTo(pricingGroupCreateReq.Description));
            bool pricingGroupDeleted = false;

            try
            {
                // Read the created pricing group
                DebtorPricingGroupGETRequest pricingGroupGetReq = new DebtorPricingGroupGETRequest()
                {
                    PricingGroupID = pricingGroupCreateRes.PricingGroupID
                };
                DebtorPricingGroup pricingGroupGetRes = await Client.GetAsync(pricingGroupGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(pricingGroupGetRes.PricingGroupID, Is.EqualTo(pricingGroupCreateRes.PricingGroupID));

                // Update the pricing group
                DebtorPricingGroupPATCHRequest pricingGroupPatchReq = new DebtorPricingGroupPATCHRequest()
                {
                    PricingGroupID = pricingGroupCreateRes.PricingGroupID,
                    Description = "Updated Pricing Group " + RandomString(5)
                };
                DebtorPricingGroup pricingGroupPatchRes = await Client.PatchAsync(pricingGroupPatchReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(pricingGroupPatchRes.PricingGroupID, Is.EqualTo(pricingGroupPatchReq.PricingGroupID));
                Assert.That(pricingGroupPatchRes.Description, Is.EqualTo(pricingGroupPatchReq.Description));

                // Verify the updated pricing group
                pricingGroupGetRes = await Client.GetAsync(pricingGroupGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(pricingGroupGetRes.Description, Is.EqualTo(pricingGroupPatchReq.Description));

                // Delete the created pricing group
                await Client.DeleteAsync(new DebtorPricingGroupDELETERequest()
                {
                    PricingGroupID = pricingGroupCreateRes.PricingGroupID
                });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
                pricingGroupDeleted = true;

                // Verify the deleted pricing group cannot be read
                WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    await Client.GetAsync(pricingGroupGetReq);
                });
                Assert.That(ex.StatusCode, Is.EqualTo(404));
            }
            finally
            {
                // Ensure the pricing group is removed if an earlier assertion fails
                if (!pricingGroupDeleted)
                {
                    await Client.DeleteAsync(new DebtorPricingGroupDELETERequest()
                    {
                        PricingGroupID = pricingGroupCreateRes.PricingGroupID
                    });
                }
            }
        }
    }
}
