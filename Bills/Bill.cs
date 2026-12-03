using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using JiwaFinancials.Jiwa.JiwaServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceStack;
using JiwaFinancials.Jiwa.JiwaServiceModel.Bills;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using JiwaFinancials.Jiwa.JiwaServiceModel.Tables.Or;

namespace JiwaAPITests_v7.Bills
{
    public class Bill : BillTestBase
    {
        #region "{Main}"
        [Test]
        public async Task Bill_CRUD()
        {
            // Create an item for the output
            InventoryPOSTRequest outputItemCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Output Item Test",
                DefaultPrice = 99.99M
            };

            InventoryItem outputItemCreateRes = await Client.PostAsync(outputItemCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(outputItemCreateRes.PartNo, Is.EqualTo(outputItemCreateReq.PartNo));
            Assert.That(outputItemCreateRes.InventoryID, !Is.Null);

            // Create the input items            
            InventoryPOSTRequest inputItem1CreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Input Item 1 Test",
                DefaultPrice = 12.75M
            };

            InventoryItem inputItem1CreateRes = await Client.PostAsync(inputItem1CreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(inputItem1CreateRes.PartNo, Is.EqualTo(inputItem1CreateReq.PartNo));
            Assert.That(inputItem1CreateRes.InventoryID, !Is.Null);

            InventoryPOSTRequest inputItem2CreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Input Item 2 Test",
                DefaultPrice = 13.14M
            };

            InventoryItem inputItem2CreateRes = await Client.PostAsync(inputItem2CreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(inputItem2CreateRes.PartNo, Is.EqualTo(inputItem2CreateReq.PartNo));
            Assert.That(inputItem2CreateRes.InventoryID, !Is.Null);

            InventoryPOSTRequest inputItem3CreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Input Item 3 Test",
                DefaultPrice = 17.95M
            };

            InventoryItem inputItem3CreateRes = await Client.PostAsync(inputItem3CreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(inputItem3CreateRes.PartNo, Is.EqualTo(inputItem3CreateReq.PartNo));
            Assert.That(inputItem3CreateRes.InventoryID, !Is.Null);

            // Create a bill
            BillPOSTRequest billCreateReq = new BillPOSTRequest()
            {
                Stages = new List<JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillStage>()
                {
                    {
                        new JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillStage()
                        {
                            Name = "Stage 1",
                            Inputs = new List<JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillInput>()
                            {
                                new JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillInput()
                                {
                                    PartNo = inputItem1CreateRes.PartNo, Quantity = 1, IsRatio = true
                                },
                                new JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillInput()
                                {
                                    PartNo = inputItem2CreateRes.PartNo, Quantity = 2, IsRatio = true
                                },
                                new JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillInput()
                                {
                                    PartNo = inputItem3CreateRes.PartNo, Quantity = 1, IsRatio = true
                                }
                            }
                        }
                    }
                },
                Outputs = new List<JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillOutput>()
                {
                    new JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillOutput() { PartNo = outputItemCreateRes.PartNo, Quantity = 1, IsRatio = true }
                }
            };

            JiwaFinancials.Jiwa.JiwaServiceModel.Bills.Bill billCreateRes = await Client.PostAsync(billCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(billCreateRes.BillID, !Is.Null);

            // Get the bill
            BillGETRequest billGetReq = new BillGETRequest() { BillID = billCreateRes.BillID };
            JiwaFinancials.Jiwa.JiwaServiceModel.Bills.Bill billGetRes = await Client.GetAsync(billGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(billGetRes.BillID, Is.EqualTo(billCreateRes.BillID));

            // Get an input item from the bill
            BillInputGETRequest billInputItemGetReq = new BillInputGETRequest()
            {
                BillID = billCreateRes.BillID,
                StageID = billCreateRes.Stages[0].StageID,
                InputID = billCreateRes.Stages[0].Inputs[0].InputID
            };
            JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillInput billInputItemGetRes = await Client.GetAsync(billInputItemGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(billInputItemGetRes.PartNo, Is.EqualTo(inputItem1CreateReq.PartNo));
            Assert.That(billInputItemGetRes.InputID, Is.EqualTo(billCreateRes.Stages[0].Inputs[0].InputID));

            // Remove an input from the bill
            BillInputDELETERequest billInputItemDeleteReq = new BillInputDELETERequest()
            {
                BillID = billCreateRes.BillID,
                StageID = billCreateRes.Stages[0].StageID,
                InputID = billCreateRes.Stages[0].Inputs[0].InputID
            };
            await Client.DeleteAsync(billInputItemDeleteReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Verify the bill input is no longer present
            WebServiceException ex = Assert.ThrowsAsync<ServiceStack.WebServiceException>(async () =>
            {
                JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillInput getDeletedRes = await Client.GetAsync(billInputItemGetReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));

            // Add another Input to the bill
            JiwaFinancials.Jiwa.JiwaServiceModel.BillInputPOSTRequest billInputItemCreateReq = new BillInputPOSTRequest()
            {
                BillID = billCreateRes.BillID,
                StageID = billCreateRes.Stages[0].StageID,
                PartNo = inputItem1CreateRes.PartNo,
                Quantity = 1,
                IsRatio = true
            };
            JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillInput billInputItemCreateRes = await Client.PostAsync(billInputItemCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(billInputItemCreateRes.InputID, !Is.Null);

            // Update an input on the bill
            JiwaFinancials.Jiwa.JiwaServiceModel.BillInputPATCHRequest billInputItemPachReq = new BillInputPATCHRequest()
            {
                BillID = billCreateRes.BillID,
                StageID = billCreateRes.Stages[0].StageID,
                InputID = billInputItemCreateRes.InputID,
                Quantity = 5
            };
            JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillInput billInputItemPatchRes = await Client.PatchAsync(billInputItemPachReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(billInputItemPatchRes.InputID, Is.EqualTo(billInputItemPachReq.InputID));
            Assert.That(billInputItemPatchRes.Quantity, Is.EqualTo(billInputItemPachReq.Quantity));

            // Delete the bill
            BillDELETERequest billDeleteReq = new BillDELETERequest()
            {
                BillID = billCreateRes.BillID
            };
            await Client.DeleteAsync(billDeleteReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Verify the deleted bill is not present
            billGetReq = new BillGETRequest() { BillID = billCreateRes.BillID };            
            ex = Assert.ThrowsAsync<ServiceStack.WebServiceException>(async () =>
            {
                JiwaFinancials.Jiwa.JiwaServiceModel.Bills.Bill getDeletedRes = await Client.GetAsync(billGetReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));
        }

        [Test]
        public async Task Bill_PATCH()
        {
            // Create a bill to exercise the Bill PATCH route.
            JiwaFinancials.Jiwa.JiwaServiceModel.Bills.Bill bill = await CreateBillWithCustomFieldResourcesAsync();

            // Update the bill using its ID and verify the response identifies the same bill.
            BillPATCHRequest billPatchReq = new BillPATCHRequest()
            {
                BillID = bill.BillID
            };

            JiwaFinancials.Jiwa.JiwaServiceModel.Bills.Bill billPatchRes = await Client.PatchAsync(billPatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(billPatchRes.BillID, Is.EqualTo(billPatchReq.BillID));

            await DeleteBillAsync(bill.BillID);
        }

        [Test]
        public async Task Bills_CustomFields_GET()
        {
            // Read all bill custom fields.
            List<CustomField> customFields = await Client.GetAsync(new BillCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
            if (customFields.Count == 0)
            {
                // Verify a missing bill custom field returns 404.
                WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new BillCustomFieldGETRequest()
                    {
                        SettingID = "TEST_SETTING_DOES_NOT_EXIST"
                    });
                });
                Assert.That(ex.StatusCode, Is.EqualTo(404));
                return;
            }

            // Read each bill custom field.
            foreach (CustomField customField in customFields)
            {
                CustomField customFieldGetRes = await Client.GetAsync(new BillCustomFieldGETRequest()
                {
                    SettingID = customField.SettingID
                });

                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
            }
        }

        [Test]
        public async Task Bills_CustomFieldValues_GET_PATCH()
        {
            // Create a bill to use for custom field value tests.
            JiwaFinancials.Jiwa.JiwaServiceModel.Bills.Bill bill = await CreateBillWithCustomFieldResourcesAsync();

            // Read all custom field values for the bill.
            BillCustomFieldValuesGETManyRequest valuesGetManyReq = new BillCustomFieldValuesGETManyRequest()
            {
                BillID = bill.BillID
            };

            List<CustomFieldValue> values = await Client.GetAsync(valuesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
            if (values.Count == 0)
            {
                string missingSettingId = "TEST_SETTING_DOES_NOT_EXIST";

                // Verify a missing bill custom field value returns 404 for GET and PATCH.
                WebServiceException getEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new BillCustomFieldValueGETRequest()
                    {
                        BillID = bill.BillID,
                        SettingID = missingSettingId
                    });
                });
                Assert.That(getEx.StatusCode, Is.EqualTo(404));

                WebServiceException patchEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.PatchAsync(new BillCustomFieldValuePATCHRequest()
                    {
                        BillID = bill.BillID,
                        SettingID = missingSettingId,
                        Contents = "Test value"
                    });
                });
                Assert.That(patchEx.StatusCode, Is.EqualTo(404));
                await DeleteBillAsync(bill.BillID);
                return;
            }

            // Read, update, and verify each bill custom field value.
            foreach (CustomFieldValue value in values)
            {
                BillCustomFieldValueGETRequest valueGetReq = new BillCustomFieldValueGETRequest()
                {
                    BillID = bill.BillID,
                    SettingID = value.SettingID
                };

                CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.SettingID, Is.EqualTo(value.SettingID));

                BillCustomFieldValuePATCHRequest valuePatchReq = new BillCustomFieldValuePATCHRequest()
                {
                    BillID = bill.BillID,
                    SettingID = value.SettingID,
                    Contents = value.Contents
                };

                CustomFieldValue valuePatchRes = await Client.PatchAsync(valuePatchReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valuePatchRes.SettingID, Is.EqualTo(valuePatchReq.SettingID));

                // Verify the bill custom field value can be read after PATCH.
                valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.Contents, Is.EqualTo(valuePatchReq.Contents));
            }

            await DeleteBillAsync(bill.BillID);
        }
        #endregion
    }
}

