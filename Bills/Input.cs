using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using ServiceStack;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Bills
{
    public class Input : BillTestBase
    {
        [Test]
        public async Task BillInputs_CustomFields_GET()
        {
            // Read all bill input custom fields.
            List<CustomField> customFields = await Client.GetAsync(new BillInputCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
            if (customFields.Count == 0)
            {
                // Verify a missing bill input custom field returns 404.
                WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new BillInputCustomFieldGETRequest()
                    {
                        SettingID = "TEST_SETTING_DOES_NOT_EXIST"
                    });
                });
                Assert.That(ex.StatusCode, Is.EqualTo(404));
                return;
            }

            // Read each bill input custom field.
            foreach (CustomField customField in customFields)
            {
                CustomField customFieldGetRes = await Client.GetAsync(new BillInputCustomFieldGETRequest()
                {
                    SettingID = customField.SettingID
                });

                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
            }
        }

        [Test]
        public async Task BillInputs_CustomFieldValues_GET_PATCH()
        {
            // Create a bill with an input for custom field value tests.
            JiwaFinancials.Jiwa.JiwaServiceModel.Bills.Bill bill = await CreateBillWithCustomFieldResourcesAsync();
            string stageId = bill.Stages[0].StageID;
            string inputId = bill.Stages[0].Inputs[0].InputID;

            // Read all custom field values for the input.
            BillInputCustomFieldValuesGETManyRequest valuesGetManyReq = new BillInputCustomFieldValuesGETManyRequest()
            {
                BillID = bill.BillID,
                StageID = stageId,
                InputID = inputId
            };

            List<CustomFieldValue> values = await Client.GetAsync(valuesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
            if (values.Count == 0)
            {
                string missingSettingId = "TEST_SETTING_DOES_NOT_EXIST";

                // Verify a missing input custom field value returns 404 for GET and PATCH.
                WebServiceException getEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new BillInputCustomFieldValueGETRequest()
                    {
                        BillID = bill.BillID,
                        StageID = stageId,
                        InputID = inputId,
                        SettingID = missingSettingId
                    });
                });
                Assert.That(getEx.StatusCode, Is.EqualTo(404));

                WebServiceException patchEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.PatchAsync(new BillInputCustomFieldValuePATCHRequest()
                    {
                        BillID = bill.BillID,
                        StageID = stageId,
                        InputID = inputId,
                        SettingID = missingSettingId,
                        Contents = "Test value"
                    });
                });
                Assert.That(patchEx.StatusCode, Is.EqualTo(404));
                await DeleteBillAsync(bill.BillID);
                return;
            }

            // Read, update, and verify each input custom field value.
            foreach (CustomFieldValue value in values)
            {
                BillInputCustomFieldValueGETRequest valueGetReq = new BillInputCustomFieldValueGETRequest()
                {
                    BillID = bill.BillID,
                    StageID = stageId,
                    InputID = inputId,
                    SettingID = value.SettingID
                };

                CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.SettingID, Is.EqualTo(value.SettingID));

                BillInputCustomFieldValuePATCHRequest valuePatchReq = new BillInputCustomFieldValuePATCHRequest()
                {
                    BillID = bill.BillID,
                    StageID = stageId,
                    InputID = inputId,
                    SettingID = value.SettingID,
                    Contents = value.Contents
                };

                CustomFieldValue valuePatchRes = await Client.PatchAsync(valuePatchReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valuePatchRes.SettingID, Is.EqualTo(valuePatchReq.SettingID));

                // Verify the input custom field value can be read after PATCH.
                valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.Contents, Is.EqualTo(valuePatchReq.Contents));
            }

            await DeleteBillAsync(bill.BillID);
        }
    }
}
