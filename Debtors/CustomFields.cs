using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Debtors
{
    public class CustomFields : JiwaAPITest_v7
    {
        [Test]
        public async Task Debtor_CustomFields_GETMany()
        {
            // Read the debtor custom field definitions
            DebtorCustomFieldsGETManyRequest customFieldsGetReq = new DebtorCustomFieldsGETManyRequest();
            List<CustomField> customFieldsGetRes = await Client.GetAsync(customFieldsGetReq);

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFieldsGetRes, Is.Not.Null);
        }
    }
}
