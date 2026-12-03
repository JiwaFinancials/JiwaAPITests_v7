using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using JiwaFinancials.Jiwa.JiwaServiceModel.WorkOrders;
using NUnit.Framework;
using ServiceStack;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkOrderDto = JiwaFinancials.Jiwa.JiwaServiceModel.WorkOrders.WorkOrder;

namespace JiwaAPITests_v7.WorkOrders
{
    public class Input : WorkOrderTestBase
    {
        #region "WorkOrders_Stages_Inputs"
        [Test]
        public async Task WorkOrders_Stages_Inputs_CRUD()
        {
            // Create an inventory item for the stage input.
            InventoryPOSTRequest inputItemCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Work Order Stage Input Test Item",
                DefaultPrice = 10.00M
            };

            InventoryItem inputItemCreateRes = await Client.PostAsync(inputItemCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(inputItemCreateRes.InventoryID, Is.Not.Null);

            // Create a work order to use for stage input tests.
            WorkOrderDto workOrderCreateRes = await CreateWorkOrderAsync();

            string workOrderID = workOrderCreateRes.WorkOrderID;
            string stageID = workOrderCreateRes.Stages[0].StageID;

            // Read all inputs for the work order stage.
            WorkOrderInputsGETManyRequest inputsGetManyReq = new WorkOrderInputsGETManyRequest()
            {
                WorkOrderID = workOrderID,
                StageID = stageID
            };

            List<WorkOrderInput> inputsGetManyRes = await Client.GetAsync(inputsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            // Append an input to the work order stage.
            WorkOrderInputPOSTRequest inputCreateReq = new WorkOrderInputPOSTRequest()
            {
                WorkOrderID = workOrderID,
                StageID = stageID,
                PartNo = inputItemCreateRes.PartNo,
                Quantity = 3M,
                IsRatio = true
            };

            WorkOrderInput inputCreateRes = await Client.PostAsync(inputCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(inputCreateRes.InputID, Is.Not.Null);
            Assert.That(inputCreateRes.PartNo, Is.EqualTo(inputCreateReq.PartNo));

            // Read all inputs again and ensure the new input is returned.
            inputsGetManyRes = await Client.GetAsync(inputsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(inputsGetManyRes.Any(x => x.InputID == inputCreateRes.InputID), Is.True);

            // Read the created input.
            WorkOrderInputGETRequest inputGetReq = new WorkOrderInputGETRequest()
            {
                WorkOrderID = workOrderID,
                StageID = stageID,
                InputID = inputCreateRes.InputID
            };

            WorkOrderInput inputGetRes = await Client.GetAsync(inputGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(inputGetRes.InputID, Is.EqualTo(inputCreateRes.InputID));
            Assert.That(inputGetRes.PartNo, Is.EqualTo(inputCreateReq.PartNo));

            // Update the input.
            WorkOrderInputPATCHRequest inputPatchReq = new WorkOrderInputPATCHRequest()
            {
                WorkOrderID = workOrderID,
                StageID = stageID,
                InputID = inputCreateRes.InputID,
                Quantity = 7M
            };

            WorkOrderInput inputPatchRes = await Client.PatchAsync(inputPatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(inputPatchRes.InputID, Is.EqualTo(inputPatchReq.InputID));
            Assert.That(inputPatchRes.InputID, Is.EqualTo(inputCreateRes.InputID));
            Assert.That(inputPatchRes.Quantity, Is.EqualTo(inputPatchReq.Quantity));

            // Verify the input was updated.
            inputGetRes = await Client.GetAsync(inputGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(inputGetRes.Quantity, Is.EqualTo(inputPatchReq.Quantity));

            // Delete the input.
            WorkOrderInputDELETERequest inputDeleteReq = new WorkOrderInputDELETERequest()
            {
                WorkOrderID = workOrderID,
                StageID = stageID,
                InputID = inputCreateRes.InputID
            };

            await Client.DeleteAsync(inputDeleteReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Verify the input was deleted.
            WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
            {
                _ = await Client.GetAsync(inputGetReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));

            // Read all inputs again and ensure the deleted input is no longer returned.
            inputsGetManyRes = await Client.GetAsync(inputsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(inputsGetManyRes.Any(x => x.InputID == inputCreateRes.InputID), Is.False);
        }

        [Test]
        public async Task WorkOrders_Inputs_CustomFields_GET()
        {
            // Read all work order input custom fields.
            List<CustomField> customFields = await Client.GetAsync(new WorkOrderInputCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
            if (customFields.Count == 0)
            {
                // Verify a missing work order input custom field returns 404.
                WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new WorkOrderInputCustomFieldGETRequest()
                    {
                        SettingID = "TEST_SETTING_DOES_NOT_EXIST"
                    });
                });
                Assert.That(ex.StatusCode, Is.EqualTo(404));
                return;
            }

            // Read each work order input custom field.
            foreach (CustomField customField in customFields)
            {
                CustomField customFieldGetRes = await Client.GetAsync(new WorkOrderInputCustomFieldGETRequest()
                {
                    SettingID = customField.SettingID
                });

                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
            }
        }

        [Test]
        public async Task WorkOrders_Inputs_CustomFieldValues_GET_PATCH()
        {
            // Create a work order and input to use for custom field value tests.
            WorkOrderDto workOrder = await CreateWorkOrderAsync();
            string stageID = workOrder.Stages[0].StageID;

            InventoryPOSTRequest inputItemCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Work Order Stage Input Custom Field Test Item",
                DefaultPrice = 10.00M
            };

            InventoryItem inputItem = await Client.PostAsync(inputItemCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(inputItem.InventoryID, Is.Not.Null);

            WorkOrderInput input = await Client.PostAsync(new WorkOrderInputPOSTRequest()
            {
                WorkOrderID = workOrder.WorkOrderID,
                StageID = stageID,
                PartNo = inputItem.PartNo,
                Quantity = 1M,
                IsRatio = true
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(input.InputID, Is.Not.Null);

            // Read all custom field values for the input.
            WorkOrderInputCustomFieldValuesGETManyRequest valuesGetManyReq = new WorkOrderInputCustomFieldValuesGETManyRequest()
            {
                WorkOrderID = workOrder.WorkOrderID,
                StageID = stageID,
                InputID = input.InputID
            };

            List<CustomFieldValue> values = await Client.GetAsync(valuesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
            if (values.Count == 0)
            {
                string missingSettingID = "TEST_SETTING_DOES_NOT_EXIST";

                // Verify a missing input custom field value returns 404 for GET and PATCH.
                WebServiceException getEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new WorkOrderInputCustomFieldValueGETRequest()
                    {
                        WorkOrderID = workOrder.WorkOrderID,
                        StageID = stageID,
                        InputID = input.InputID,
                        SettingID = missingSettingID
                    });
                });
                Assert.That(getEx.StatusCode, Is.EqualTo(404));

                WebServiceException patchEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.PatchAsync(new WorkOrderInputCustomFieldValuePATCHRequest()
                    {
                        WorkOrderID = workOrder.WorkOrderID,
                        StageID = stageID,
                        InputID = input.InputID,
                        SettingID = missingSettingID,
                        Contents = "Test value"
                    });
                });
                Assert.That(patchEx.StatusCode, Is.EqualTo(404));
                return;
            }

            // Read and update each input custom field value.
            foreach (CustomFieldValue value in values)
            {
                WorkOrderInputCustomFieldValueGETRequest valueGetReq = new WorkOrderInputCustomFieldValueGETRequest()
                {
                    WorkOrderID = workOrder.WorkOrderID,
                    StageID = stageID,
                    InputID = input.InputID,
                    SettingID = value.SettingID
                };

                CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.SettingID, Is.EqualTo(value.SettingID));

                WorkOrderInputCustomFieldValuePATCHRequest valuePatchReq = new WorkOrderInputCustomFieldValuePATCHRequest()
                {
                    WorkOrderID = workOrder.WorkOrderID,
                    StageID = stageID,
                    InputID = input.InputID,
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
        }
        #endregion
    }
}


