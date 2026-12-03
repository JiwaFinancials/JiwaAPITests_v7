using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceStack;

namespace JiwaAPITests_v7.WorkOrders
{
    public class WorkOrder : WorkOrderTestBase
    {
        #region "{Main}"
        [Test]
        public async Task WorkOrder_CRUD()
        {
            // Create a work order.
            JiwaFinancials.Jiwa.JiwaServiceModel.WorkOrders.WorkOrder workOrderCreateRes = await CreateWorkOrderAsync();

            // Read the created work order.
            WorkOrderGETRequest workOrderGetReq = new WorkOrderGETRequest()
            {
                WorkOrderID = workOrderCreateRes.WorkOrderID
            };

            JiwaFinancials.Jiwa.JiwaServiceModel.WorkOrders.WorkOrder workOrderGetRes = await Client.GetAsync(workOrderGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(workOrderGetRes.WorkOrderID, Is.EqualTo(workOrderCreateRes.WorkOrderID));
            Assert.That(workOrderGetRes.BillID, Is.EqualTo(workOrderCreateRes.BillID));
            Assert.That(workOrderGetRes.Stages.Count, Is.EqualTo(workOrderCreateRes.Stages.Count));
            Assert.That(workOrderGetRes.Outputs.Count, Is.EqualTo(workOrderCreateRes.Outputs.Count));

            // Update the work order.
            WorkOrderPATCHRequest workOrderPatchReq = new WorkOrderPATCHRequest()
            {
                WorkOrderID = workOrderCreateRes.WorkOrderID,
                Reference = "Updated work order reference " + RandomString(6),
                DateRequired = DateTime.Today.AddDays(14),
                ProductionQuantity = 7M
            };

            JiwaFinancials.Jiwa.JiwaServiceModel.WorkOrders.WorkOrder workOrderPatchRes = await Client.PatchAsync(workOrderPatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(workOrderPatchRes.WorkOrderID, Is.EqualTo(workOrderPatchReq.WorkOrderID));
            Assert.That(workOrderPatchRes.WorkOrderID, Is.EqualTo(workOrderCreateRes.WorkOrderID));
            Assert.That(workOrderPatchRes.Reference, Is.EqualTo(workOrderPatchReq.Reference));
            Assert.That(workOrderPatchRes.DateRequired, Is.EqualTo(workOrderPatchReq.DateRequired));
            Assert.That(workOrderPatchRes.ProductionQuantity, Is.EqualTo(workOrderPatchReq.ProductionQuantity));

            // Verify the work order was updated.
            workOrderGetRes = await Client.GetAsync(workOrderGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(workOrderGetRes.Reference, Is.EqualTo(workOrderPatchReq.Reference));
            Assert.That(workOrderGetRes.DateRequired, Is.EqualTo(workOrderPatchReq.DateRequired));
            Assert.That(workOrderGetRes.ProductionQuantity, Is.EqualTo(workOrderPatchReq.ProductionQuantity));

            // Delete the work order.
            WorkOrderDELETERequest workOrderDeleteReq = new WorkOrderDELETERequest()
            {
                WorkOrderID = workOrderCreateRes.WorkOrderID
            };

            await Client.DeleteAsync(workOrderDeleteReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Verify the work order was deleted.
            WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
            {
                _ = await Client.GetAsync(workOrderGetReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));
        }

        [Test]
        public async Task WorkOrders_CustomFields_GET()
        {
            // Read all work order custom fields.
            List<CustomField> customFields = await Client.GetAsync(new WorkOrderCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
            if (customFields.Count == 0)
            {
                // Verify a missing work order custom field returns 404.
                WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new WorkOrderCustomFieldGETRequest()
                    {
                        SettingID = "TEST_SETTING_DOES_NOT_EXIST"
                    });
                });
                Assert.That(ex.StatusCode, Is.EqualTo(404));
                return;
            }

            // Read each work order custom field.
            foreach (CustomField customField in customFields)
            {
                CustomField customFieldGetRes = await Client.GetAsync(new WorkOrderCustomFieldGETRequest()
                {
                    SettingID = customField.SettingID
                });

                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
            }
        }

        [Test]
        public async Task WorkOrders_CustomFieldValues_GET_PATCH()
        {
            // Create a work order to use for custom field value tests.
            JiwaFinancials.Jiwa.JiwaServiceModel.WorkOrders.WorkOrder workOrder = await CreateWorkOrderAsync();

            // Read all custom field values for the work order.
            WorkOrderCustomFieldValuesGETManyRequest valuesGetManyReq = new WorkOrderCustomFieldValuesGETManyRequest()
            {
                WorkOrderID = workOrder.WorkOrderID
            };

            List<CustomFieldValue> values = await Client.GetAsync(valuesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
            if (values.Count == 0)
            {
                string missingSettingID = "TEST_SETTING_DOES_NOT_EXIST";

                // Verify a missing work order custom field value returns 404 for GET and PATCH.
                WebServiceException getEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new WorkOrderCustomFieldValueGETRequest()
                    {
                        WorkOrderID = workOrder.WorkOrderID,
                        SettingID = missingSettingID
                    });
                });
                Assert.That(getEx.StatusCode, Is.EqualTo(404));

                WebServiceException patchEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.PatchAsync(new WorkOrderCustomFieldValuePATCHRequest()
                    {
                        WorkOrderID = workOrder.WorkOrderID,
                        SettingID = missingSettingID,
                        Contents = "Test value"
                    });
                });
                Assert.That(patchEx.StatusCode, Is.EqualTo(404));
                return;
            }

            // Read and update each work order custom field value.
            foreach (CustomFieldValue value in values)
            {
                WorkOrderCustomFieldValueGETRequest valueGetReq = new WorkOrderCustomFieldValueGETRequest()
                {
                    WorkOrderID = workOrder.WorkOrderID,
                    SettingID = value.SettingID
                };

                CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.SettingID, Is.EqualTo(value.SettingID));

                WorkOrderCustomFieldValuePATCHRequest valuePatchReq = new WorkOrderCustomFieldValuePATCHRequest()
                {
                    WorkOrderID = workOrder.WorkOrderID,
                    SettingID = value.SettingID,
                    Contents = value.Contents
                };

                CustomFieldValue valuePatchRes = await Client.PatchAsync(valuePatchReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valuePatchRes.SettingID, Is.EqualTo(valuePatchReq.SettingID));

                // Verify the work order custom field value can be read after PATCH.
                valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.Contents, Is.EqualTo(valuePatchReq.Contents));
            }
        }
        #endregion
    }
}

