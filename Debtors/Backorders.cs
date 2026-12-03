using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Debtors;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Debtors
{
    public class Backorders : JiwaAPITest_v7
    {
        [Test]
        public async Task Debtor_Backorders_GETMany()
        {
            // Create a debtor to read backorders for
            DebtorPOSTRequest debtorCreateReq = new DebtorPOSTRequest()
            {
                AccountNo = RandomString(5),
                Name = "Debtor Backorders Test",
                EmailAddress = "a@b.c"
            };

            Debtor debtorCreateRes = await Client.PostAsync(debtorCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(debtorCreateRes.DebtorID, !Is.Null);

            try
            {
                // Read the debtor's backorders
                DebtorBackordersGETRequest backordersGetReq = new DebtorBackordersGETRequest()
                {
                    DebtorID = debtorCreateRes.DebtorID
                };

                List<DebtorBackOrder> backordersGetRes = await Client.GetAsync(backordersGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(backordersGetRes, Is.Not.Null);
            }
            finally
            {
                // Remove the test debtor
                DebtorDELETERequest debtorDeleteReq = new DebtorDELETERequest() { DebtorID = debtorCreateRes.DebtorID };
                await Client.DeleteAsync(debtorDeleteReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
            }
        }
    }
}
