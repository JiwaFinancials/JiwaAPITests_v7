using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using JiwaFinancials.Jiwa.JiwaServiceModel.Bills;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using ServiceStack;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Bills
{
    public class Output : BillTestBase
    {
        #region "Outputs"
        [Test]
        public async Task BillOutput_CRUD()
        {
            // Create bill items
            InventoryPOSTRequest initialOutputItemCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Initial Output Item Test",
                DefaultPrice = 99.99M
            };

            InventoryItem initialOutputItemCreateRes = await Client.PostAsync(initialOutputItemCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(initialOutputItemCreateRes.InventoryID, Is.Not.Null);

            InventoryPOSTRequest appendedOutputItemCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Appended Output Item Test",
                DefaultPrice = 149.99M
            };

            InventoryItem appendedOutputItemCreateRes = await Client.PostAsync(appendedOutputItemCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(appendedOutputItemCreateRes.InventoryID, Is.Not.Null);

            InventoryPOSTRequest inputItemCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Input Item Test",
                DefaultPrice = 12.75M
            };

            InventoryItem inputItemCreateRes = await Client.PostAsync(inputItemCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(inputItemCreateRes.InventoryID, Is.Not.Null);

            // Create a bill
            BillPOSTRequest billCreateReq = new BillPOSTRequest()
            {
                Stages = new List<BillStage>()
                {
                    new BillStage()
                    {
                        Name = "Stage 1",
                        Inputs = new List<BillInput>()
                        {
                            new BillInput()
                            {
                                PartNo = inputItemCreateRes.PartNo,
                                Quantity = 1,
                                IsRatio = true
                            }
                        }
                    }
                },
                Outputs = new List<BillOutput>()
                {
                    new BillOutput()
                    {
                        PartNo = initialOutputItemCreateRes.PartNo,
                        Quantity = 1,
                        IsRatio = true
                    }
                }
            };

            JiwaFinancials.Jiwa.JiwaServiceModel.Bills.Bill billCreateRes = await Client.PostAsync(billCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(billCreateRes.BillID, Is.Not.Null);
            Assert.That(billCreateRes.Outputs.Count, Is.EqualTo(1));

            // Read all bill outputs and ensure the original output is returned
            BillOutputsGETManyRequest outputsGetManyReq = new BillOutputsGETManyRequest()
            {
                BillID = billCreateRes.BillID
            };

            List<BillOutput> outputsGetManyRes = await Client.GetAsync(outputsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(outputsGetManyRes.Count, Is.EqualTo(1));
            Assert.That(outputsGetManyRes.Any(x => x.OutputID == billCreateRes.Outputs[0].OutputID), Is.True);

            // Append a bill output
            BillOutputPOSTRequest outputCreateReq = new BillOutputPOSTRequest()
            {
                BillID = billCreateRes.BillID,
                PartNo = appendedOutputItemCreateRes.PartNo,
                Quantity = 2,
                IsRatio = true,
                Note = "Bill output note " + RandomString(6)
            };

            BillOutput outputCreateRes = await Client.PostAsync(outputCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(outputCreateRes.OutputID, Is.Not.Null);
            Assert.That(outputCreateRes.PartNo, Is.EqualTo(outputCreateReq.PartNo));
            Assert.That(outputCreateRes.Quantity, Is.EqualTo(outputCreateReq.Quantity));
            Assert.That(outputCreateRes.Note, Is.EqualTo(outputCreateReq.Note));

            // Read all bill outputs again and ensure the appended output is returned
            outputsGetManyRes = await Client.GetAsync(outputsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(outputsGetManyRes.Count, Is.EqualTo(2));
            Assert.That(outputsGetManyRes.Any(x => x.OutputID == outputCreateRes.OutputID), Is.True);

            // Read the appended bill output using the OutputID
            BillOutputGETRequest outputGetReq = new BillOutputGETRequest()
            {
                BillID = billCreateRes.BillID,
                OutputID = outputCreateRes.OutputID
            };

            BillOutput outputGetRes = await Client.GetAsync(outputGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(outputGetRes.OutputID, Is.EqualTo(outputCreateRes.OutputID));
            Assert.That(outputGetRes.PartNo, Is.EqualTo(outputCreateReq.PartNo));
            Assert.That(outputGetRes.Quantity, Is.EqualTo(outputCreateReq.Quantity));
            Assert.That(outputGetRes.Note, Is.EqualTo(outputCreateReq.Note));

            // Update the appended bill output
            BillOutputPATCHRequest outputPatchReq = new BillOutputPATCHRequest()
            {
                BillID = billCreateRes.BillID,
                OutputID = outputCreateRes.OutputID,
                Quantity = 5,
                IsRatio = false,
                Note = "Updated bill output note " + RandomString(6)
            };

            BillOutput outputPatchRes = await Client.PatchAsync(outputPatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(outputPatchRes.OutputID, Is.EqualTo(outputPatchReq.OutputID));
            Assert.That(outputPatchRes.OutputID, Is.EqualTo(outputCreateRes.OutputID));
            Assert.That(outputPatchRes.Quantity, Is.EqualTo(outputPatchReq.Quantity));
            Assert.That(outputPatchRes.IsRatio, Is.EqualTo(outputPatchReq.IsRatio));
            Assert.That(outputPatchRes.Note, Is.EqualTo(outputPatchReq.Note));

            // Read the updated bill output using the OutputID
            outputGetRes = await Client.GetAsync(outputGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(outputGetRes.Quantity, Is.EqualTo(outputPatchReq.Quantity));
            Assert.That(outputGetRes.IsRatio, Is.EqualTo(outputPatchReq.IsRatio));
            Assert.That(outputGetRes.Note, Is.EqualTo(outputPatchReq.Note));

            // Remove the appended bill output
            BillOutputDELETERequest outputDeleteReq = new BillOutputDELETERequest()
            {
                BillID = billCreateRes.BillID,
                OutputID = outputCreateRes.OutputID
            };

            await Client.DeleteAsync(outputDeleteReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Ensure the deleted bill output is not there anymore
            WebServiceException ex = Assert.ThrowsAsync<ServiceStack.WebServiceException>(async () =>
            {
                BillOutput getDeletedRes = await Client.GetAsync(outputGetReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));

            // Read all bill outputs and ensure the deleted output is no longer returned
            outputsGetManyRes = await Client.GetAsync(outputsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(outputsGetManyRes.Count, Is.EqualTo(1));
            Assert.That(outputsGetManyRes.Any(x => x.OutputID == outputCreateRes.OutputID), Is.False);

            // Remove the created bill
            BillDELETERequest billDeleteReq = new BillDELETERequest()
            {
                BillID = billCreateRes.BillID
            };

            await Client.DeleteAsync(billDeleteReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
        }

        [Test]
        public async Task BillOutputs_CustomFields_GET()
        {
            // Read all bill output custom fields.
            List<CustomField> customFields = await Client.GetAsync(new BillOutputCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
            if (customFields.Count == 0)
            {
                // Verify a missing bill output custom field returns 404.
                WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new BillOutputCustomFieldGETRequest()
                    {
                        SettingID = "TEST_SETTING_DOES_NOT_EXIST"
                    });
                });
                Assert.That(ex.StatusCode, Is.EqualTo(404));
                return;
            }

            // Read each bill output custom field.
            foreach (CustomField customField in customFields)
            {
                CustomField customFieldGetRes = await Client.GetAsync(new BillOutputCustomFieldGETRequest()
                {
                    SettingID = customField.SettingID
                });

                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
            }
        }

        [Test]
        public async Task BillOutputs_CustomFieldValues_GET_PATCH()
        {
            // Create a bill with an output for custom field value tests.
            JiwaFinancials.Jiwa.JiwaServiceModel.Bills.Bill bill = await CreateBillWithCustomFieldResourcesAsync();
            string outputId = bill.Outputs[0].OutputID;

            // Read all custom field values for the output.
            BillOutputCustomFieldValuesGETManyRequest valuesGetManyReq = new BillOutputCustomFieldValuesGETManyRequest()
            {
                BillID = bill.BillID,
                OutputID = outputId
            };

            List<CustomFieldValue> values = await Client.GetAsync(valuesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
            if (values.Count == 0)
            {
                string missingSettingId = "TEST_SETTING_DOES_NOT_EXIST";

                // Verify a missing output custom field value returns 404 for GET and PATCH.
                WebServiceException getEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new BillOutputCustomFieldValueGETRequest()
                    {
                        BillID = bill.BillID,
                        OutputID = outputId,
                        SettingID = missingSettingId
                    });
                });
                Assert.That(getEx.StatusCode, Is.EqualTo(404));

                WebServiceException patchEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.PatchAsync(new BillOutputCustomFieldValuePATCHRequest()
                    {
                        BillID = bill.BillID,
                        OutputID = outputId,
                        SettingID = missingSettingId,
                        Contents = "Test value"
                    });
                });
                Assert.That(patchEx.StatusCode, Is.EqualTo(404));
                await DeleteBillAsync(bill.BillID);
                return;
            }

            // Read, update, and verify each output custom field value.
            foreach (CustomFieldValue value in values)
            {
                BillOutputCustomFieldValueGETRequest valueGetReq = new BillOutputCustomFieldValueGETRequest()
                {
                    BillID = bill.BillID,
                    OutputID = outputId,
                    SettingID = value.SettingID
                };

                CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.SettingID, Is.EqualTo(value.SettingID));

                BillOutputCustomFieldValuePATCHRequest valuePatchReq = new BillOutputCustomFieldValuePATCHRequest()
                {
                    BillID = bill.BillID,
                    OutputID = outputId,
                    SettingID = value.SettingID,
                    Contents = value.Contents
                };

                CustomFieldValue valuePatchRes = await Client.PatchAsync(valuePatchReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valuePatchRes.SettingID, Is.EqualTo(valuePatchReq.SettingID));

                // Verify the output custom field value can be read after PATCH.
                valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.Contents, Is.EqualTo(valuePatchReq.Contents));
            }

            await DeleteBillAsync(bill.BillID);
        }
        #endregion
    }
}


