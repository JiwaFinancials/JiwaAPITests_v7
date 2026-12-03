using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using JiwaFinancials.Jiwa.JiwaServiceModel.Debtors;
using NUnit.Framework;
using ServiceStack;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Debtors
{
    public class CustomFieldValues : JiwaAPITest_v7
    {
        [Test]
        public async Task Debtor_CustomFieldValues_GETMany()
        {
            // Create a debtor to read custom field values for
            DebtorPOSTRequest debtorCreateReq = new DebtorPOSTRequest()
            {
                AccountNo = RandomString(5),
                Name = "Debtor Custom Fields Test",
                EmailAddress = "a@b.c"
            };

            Debtor debtorCreateRes = await Client.PostAsync(debtorCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            try
            {
                // Read the debtor's custom field values
                DebtorCustomFieldValuesGETManyRequest valuesGetReq = new DebtorCustomFieldValuesGETManyRequest()
                {
                    DebtorID = debtorCreateRes.DebtorID
                };

                List<CustomFieldValue> valuesGetRes = await Client.GetAsync(valuesGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valuesGetRes, Is.Not.Null);
            }
            finally
            {
                // Remove the test debtor
                DebtorDELETERequest debtorDeleteReq = new DebtorDELETERequest() { DebtorID = debtorCreateRes.DebtorID };
                await Client.DeleteAsync(debtorDeleteReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
            }
        }

        [Test]
        public async Task Debtor_CustomFieldValue_GET_PATCH()
        {
            // Find a configured custom field to read and update
            DebtorCustomFieldsGETManyRequest customFieldsGetReq = new DebtorCustomFieldsGETManyRequest();
            List<CustomField> customFieldsGetRes = await Client.GetAsync(customFieldsGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            if (customFieldsGetRes.Count == 0)
            {
                Assert.Ignore("No debtor custom fields are configured, so the item routes cannot be exercised.");
            }

            CustomField customField = customFieldsGetRes.First();

            // Create a debtor to read and update the custom field value for
            DebtorPOSTRequest debtorCreateReq = new DebtorPOSTRequest()
            {
                AccountNo = RandomString(5),
                Name = "Debtor Custom Field Value Test",
                EmailAddress = "a@b.c"
            };

            Debtor debtorCreateRes = await Client.PostAsync(debtorCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            try
            {
                // Read the custom field value
                DebtorCustomFieldValueGETRequest valueGetReq = new DebtorCustomFieldValueGETRequest()
                {
                    DebtorID = debtorCreateRes.DebtorID,
                    SettingID = customField.SettingID
                };

                CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.SettingID, Is.EqualTo(customField.SettingID));

                // Update the custom field value
                DebtorCustomFieldValuePATCHRequest valuePatchReq = new DebtorCustomFieldValuePATCHRequest()
                {
                    DebtorID = debtorCreateRes.DebtorID,
                    SettingID = customField.SettingID,
                    Contents = customField.CellType == CellTypes.Text ? RandomString(5) : valueGetRes.Contents ?? string.Empty
                };

                CustomFieldValue valuePatchRes = await Client.PatchAsync(valuePatchReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valuePatchRes.SettingID, Is.EqualTo(valuePatchReq.SettingID));
                Assert.That(valuePatchRes.Contents, Is.EqualTo(valuePatchReq.Contents));

                // Verify the updated custom field value
                valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.Contents, Is.EqualTo(valuePatchReq.Contents));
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
