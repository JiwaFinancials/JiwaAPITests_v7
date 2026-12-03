using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Debtors;
using JiwaFinancials.Jiwa.JiwaServiceModel.Debtors.Group;
using JiwaFinancials.Jiwa.JiwaServiceModel.Tables;
using NUnit.Framework;
using ServiceStack;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Debtors
{
    public class GroupMemberships : JiwaAPITest_v7
    {
        [Test]
        public async Task Debtor_GroupMemberships_CRUD()
        {
            // Create a debtor to associate with group memberships
            DebtorPOSTRequest debtorCreateReq = new DebtorPOSTRequest()
            {
                AccountNo = RandomString(5),
                Name = "Debtor Group Membership Test",
                EmailAddress = "a@b.c"
            };

            Debtor debtorCreateRes = await Client.PostAsync(debtorCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            try
            {
                // Read the new debtor's group memberships
                DebtorGroupMembershipsGETManyRequest membershipsGetReq = new DebtorGroupMembershipsGETManyRequest()
                {
                    DebtorID = debtorCreateRes.DebtorID
                };
                List<DebtorGroupMembership> membershipsGetRes = await Client.GetAsync(membershipsGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(membershipsGetRes, Is.Empty);

                // Find an existing group ID without relying on the customer-only group catalog
                DB_MainQuery debtorsGetReq = new DB_MainQuery()
                {
                    Take = 50,
                    OrderBy = "AccountNo"
                };
                QueryResponse<DB_Main> debtorsGetRes = await Client.GetAsync(debtorsGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

                string? groupID = null;
                string? staffID = null;
                foreach (DB_Main existingDebtor in debtorsGetRes.Results)
                {
                    DebtorGroupMembershipsGETManyRequest existingMembershipsGetReq = new DebtorGroupMembershipsGETManyRequest()
                    {
                        DebtorID = existingDebtor.DebtorID
                    };
                    List<DebtorGroupMembership> existingMembershipsGetRes = await Client.GetAsync(existingMembershipsGetReq);
                    Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

                    if (existingMembershipsGetRes.Count > 0)
                    {
                        groupID = existingMembershipsGetRes[0].GroupRecID;
                        staffID = existingMembershipsGetRes[0].StaffID;
                        break;
                    }
                }

                if (groupID == null)
                {
                    Assert.Ignore("No existing debtor group membership is available to use as test data.");
                }

                // Add the group membership
                DebtorGroupMembershipPOSTRequest membershipCreateReq = new DebtorGroupMembershipPOSTRequest()
                {
                    DebtorID = debtorCreateRes.DebtorID,
                    GroupRecID = groupID,
                    StaffID = staffID
                };
                DebtorGroupMembership membershipCreateRes = await Client.PostAsync(membershipCreateReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
                Assert.That(membershipCreateRes.GroupMembershipID, !Is.Null);

                // Verify the membership appears in the debtor's group membership list
                membershipsGetRes = await Client.GetAsync(membershipsGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(membershipsGetRes.Exists(membership => membership.GroupMembershipID == membershipCreateRes.GroupMembershipID), Is.True);

                // Read the created group membership
                DebtorGroupMembershipGETRequest membershipGetReq = new DebtorGroupMembershipGETRequest()
                {
                    DebtorID = debtorCreateRes.DebtorID,
                    GroupMembershipID = membershipCreateRes.GroupMembershipID
                };
                DebtorGroupMembership membershipGetRes = await Client.GetAsync(membershipGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(membershipGetRes.GroupMembershipID, Is.EqualTo(membershipCreateRes.GroupMembershipID));

                // Update the created group membership
                DebtorGroupMembershipPATCHRequest membershipPatchReq = new DebtorGroupMembershipPATCHRequest()
                {
                    DebtorID = debtorCreateRes.DebtorID,
                    GroupMembershipID = membershipCreateRes.GroupMembershipID,
                    IsDefault = true
                };
                DebtorGroupMembership membershipPatchRes = await Client.PatchAsync(membershipPatchReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(membershipPatchRes.GroupMembershipID, Is.EqualTo(membershipPatchReq.GroupMembershipID));
                Assert.That(membershipPatchRes.IsDefault, Is.True);

                // Delete the created group membership
                DebtorGroupMembershipDELETERequest membershipDeleteReq = new DebtorGroupMembershipDELETERequest()
                {
                    DebtorID = debtorCreateRes.DebtorID,
                    GroupMembershipID = membershipCreateRes.GroupMembershipID
                };
                await Client.DeleteAsync(membershipDeleteReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

                // Verify the deleted membership cannot be read
                WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    await Client.GetAsync(membershipGetReq);
                });
                Assert.That(ex.StatusCode, Is.EqualTo(404));
            }
            finally
            {
                // Remove the test debtor
                await Client.DeleteAsync(new DebtorDELETERequest() { DebtorID = debtorCreateRes.DebtorID });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
            }
        }
    }
}
