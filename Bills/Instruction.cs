using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using ServiceStack;
using System.Collections.Generic;
using System.Threading.Tasks;
using BillInstructionDto = JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillInstruction;

namespace JiwaAPITests_v7.Bills
{
    public class Instruction : BillTestBase
    {
        [Test]
        public async Task BillInstructions_CustomFields_GET()
        {
            // Read all bill instruction custom fields.
            List<CustomField> customFields = await Client.GetAsync(new BillInstructionCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
            if (customFields.Count == 0)
            {
                // Verify a missing bill instruction custom field returns 404.
                WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new BillInstructionCustomFieldGETRequest()
                    {
                        SettingID = "TEST_SETTING_DOES_NOT_EXIST"
                    });
                });
                Assert.That(ex.StatusCode, Is.EqualTo(404));
                return;
            }

            // Read each bill instruction custom field.
            foreach (CustomField customField in customFields)
            {
                CustomField customFieldGetRes = await Client.GetAsync(new BillInstructionCustomFieldGETRequest()
                {
                    SettingID = customField.SettingID
                });

                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
            }
        }

        [Test]
        public async Task BillInstructions_CustomFieldValues_GET_PATCH()
        {
            // Create a bill and instruction for custom field value tests.
            JiwaFinancials.Jiwa.JiwaServiceModel.Bills.Bill bill = await CreateBillWithCustomFieldResourcesAsync();
            BillInstructionDto instruction = await Client.PostAsync(new BillInstructionPOSTRequest()
            {
                BillID = bill.BillID,
                StageID = bill.Stages[0].StageID,
                InstructionText = "Bill custom field instruction " + RandomString(6)
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(instruction.InstructionID, Is.Not.Null);

            // Read all custom field values for the instruction.
            BillInstructionCustomFieldValuesGETManyRequest valuesGetManyReq = new BillInstructionCustomFieldValuesGETManyRequest()
            {
                BillID = bill.BillID,
                StageID = bill.Stages[0].StageID,
                InstructionID = instruction.InstructionID
            };

            List<CustomFieldValue> values = await Client.GetAsync(valuesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
            if (values.Count == 0)
            {
                string missingSettingId = "TEST_SETTING_DOES_NOT_EXIST";

                // Verify a missing instruction custom field value returns 404 for GET and PATCH.
                WebServiceException getEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new BillInstructionCustomFieldValueGETRequest()
                    {
                        BillID = bill.BillID,
                        StageID = bill.Stages[0].StageID,
                        InstructionID = instruction.InstructionID,
                        SettingID = missingSettingId
                    });
                });
                Assert.That(getEx.StatusCode, Is.EqualTo(404));

                WebServiceException patchEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.PatchAsync(new BillInstructionCustomFieldValuePATCHRequest()
                    {
                        BillID = bill.BillID,
                        StageID = bill.Stages[0].StageID,
                        InstructionID = instruction.InstructionID,
                        SettingID = missingSettingId,
                        Contents = "Test value"
                    });
                });
                Assert.That(patchEx.StatusCode, Is.EqualTo(404));
                await DeleteBillAsync(bill.BillID);
                return;
            }

            // Read, update, and verify each instruction custom field value.
            foreach (CustomFieldValue value in values)
            {
                BillInstructionCustomFieldValueGETRequest valueGetReq = new BillInstructionCustomFieldValueGETRequest()
                {
                    BillID = bill.BillID,
                    StageID = bill.Stages[0].StageID,
                    InstructionID = instruction.InstructionID,
                    SettingID = value.SettingID
                };

                CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.SettingID, Is.EqualTo(value.SettingID));

                BillInstructionCustomFieldValuePATCHRequest valuePatchReq = new BillInstructionCustomFieldValuePATCHRequest()
                {
                    BillID = bill.BillID,
                    StageID = bill.Stages[0].StageID,
                    InstructionID = instruction.InstructionID,
                    SettingID = value.SettingID,
                    Contents = value.Contents
                };

                CustomFieldValue valuePatchRes = await Client.PatchAsync(valuePatchReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valuePatchRes.SettingID, Is.EqualTo(valuePatchReq.SettingID));

                // Verify the instruction custom field value can be read after PATCH.
                valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.Contents, Is.EqualTo(valuePatchReq.Contents));
            }

            await DeleteBillAsync(bill.BillID);
        }
    }
}
