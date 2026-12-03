using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using JiwaFinancials.Jiwa.JiwaServiceModel.WorkOrders;
using NUnit.Framework;
using ServiceStack;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkOrderDto = JiwaFinancials.Jiwa.JiwaServiceModel.WorkOrders.WorkOrder;

namespace JiwaAPITests_v7.WorkOrders
{
    public class Stages : WorkOrderTestBase
    {
        #region "WorkOrders_Stages"
        [Test]
        public async Task WorkOrders_Stages_CRUD()
        {
            // Create a work order to use for stage tests.
            WorkOrderDto workOrderCreateRes = await CreateWorkOrderAsync();

            // Read all stages for the work order.
            WorkOrderStagesGETManyRequest stagesGetManyReq = new WorkOrderStagesGETManyRequest()
            {
                WorkOrderID = workOrderCreateRes.WorkOrderID
            };

            List<WorkOrderStage> stagesGetManyRes = await Client.GetAsync(stagesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(stagesGetManyRes.Count, Is.GreaterThan(0));

            // Append a new stage to the work order.
            WorkOrderStagePOSTRequest stageCreateReq = new WorkOrderStagePOSTRequest()
            {
                WorkOrderID = workOrderCreateRes.WorkOrderID,
                Name = "Test Stage " + RandomString(6)
            };

            WorkOrderStage stageCreateRes = await Client.PostAsync(stageCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(stageCreateRes.StageID, Is.Not.Null);
            Assert.That(stageCreateRes.Name, Is.EqualTo(stageCreateReq.Name));

            // Read all stages again and ensure the new stage is returned.
            stagesGetManyRes = await Client.GetAsync(stagesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(stagesGetManyRes.Any(x => x.StageID == stageCreateRes.StageID), Is.True);

            // Read the created stage.
            WorkOrderStageGETRequest stageGetReq = new WorkOrderStageGETRequest()
            {
                WorkOrderID = workOrderCreateRes.WorkOrderID,
                StageID = stageCreateRes.StageID
            };

            WorkOrderStage stageGetRes = await Client.GetAsync(stageGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(stageGetRes.StageID, Is.EqualTo(stageCreateRes.StageID));
            Assert.That(stageGetRes.Name, Is.EqualTo(stageCreateReq.Name));

            // Update the created stage.
            WorkOrderStagePATCHRequest stagePatchReq = new WorkOrderStagePATCHRequest()
            {
                WorkOrderID = workOrderCreateRes.WorkOrderID,
                StageID = stageCreateRes.StageID,
                Name = "Updated Stage " + RandomString(6)
            };

            WorkOrderStage stagePatchRes = await Client.PatchAsync(stagePatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(stagePatchRes.StageID, Is.EqualTo(stagePatchReq.StageID));
            Assert.That(stagePatchRes.StageID, Is.EqualTo(stageCreateRes.StageID));
            Assert.That(stagePatchRes.Name, Is.EqualTo(stagePatchReq.Name));

            // Verify the stage was updated.
            stageGetRes = await Client.GetAsync(stageGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(stageGetRes.Name, Is.EqualTo(stagePatchReq.Name));

            // Delete the stage.
            WorkOrderStageDELETERequest stageDeleteReq = new WorkOrderStageDELETERequest()
            {
                WorkOrderID = workOrderCreateRes.WorkOrderID,
                StageID = stageCreateRes.StageID
            };

            await Client.DeleteAsync(stageDeleteReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Verify the stage was deleted.
            WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
            {
                _ = await Client.GetAsync(stageGetReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));

            // Read all stages again and ensure the deleted stage is no longer returned.
            stagesGetManyRes = await Client.GetAsync(stagesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(stagesGetManyRes.Any(x => x.StageID == stageCreateRes.StageID), Is.False);
        }

        [Test]
        public async Task WorkOrders_Stages_CustomFields_GET()
        {
            // Read all work order stage custom fields.
            List<CustomField> customFields = await Client.GetAsync(new WorkOrderStageCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
            if (customFields.Count == 0)
            {
                // Verify a missing work order stage custom field returns 404.
                WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new WorkOrderStageCustomFieldGETRequest()
                    {
                        SettingID = "TEST_SETTING_DOES_NOT_EXIST"
                    });
                });
                Assert.That(ex.StatusCode, Is.EqualTo(404));
                return;
            }

            // Read each work order stage custom field.
            foreach (CustomField customField in customFields)
            {
                CustomField customFieldGetRes = await Client.GetAsync(new WorkOrderStageCustomFieldGETRequest()
                {
                    SettingID = customField.SettingID
                });

                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
            }
        }

        [Test]
        public async Task WorkOrders_Stages_CustomFieldValues_GET_PATCH()
        {
            // Create a work order to use for stage custom field value tests.
            WorkOrderDto workOrder = await CreateWorkOrderAsync();
            string stageID = workOrder.Stages[0].StageID;

            // Read all custom field values for the stage.
            WorkOrderStageCustomFieldValuesGETManyRequest valuesGetManyReq = new WorkOrderStageCustomFieldValuesGETManyRequest()
            {
                WorkOrderID = workOrder.WorkOrderID,
                StageID = stageID
            };

            List<CustomFieldValue> values = await Client.GetAsync(valuesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
            if (values.Count == 0)
            {
                string missingSettingID = "TEST_SETTING_DOES_NOT_EXIST";

                // Verify a missing stage custom field value returns 404 for GET and PATCH.
                WebServiceException getEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new WorkOrderStageCustomFieldValueGETRequest()
                    {
                        WorkOrderID = workOrder.WorkOrderID,
                        StageID = stageID,
                        SettingID = missingSettingID
                    });
                });
                Assert.That(getEx.StatusCode, Is.EqualTo(404));

                WebServiceException patchEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.PatchAsync(new WorkOrderStageCustomFieldValuePATCHRequest()
                    {
                        WorkOrderID = workOrder.WorkOrderID,
                        StageID = stageID,
                        SettingID = missingSettingID,
                        Contents = "Test value"
                    });
                });
                Assert.That(patchEx.StatusCode, Is.EqualTo(404));
                return;
            }

            // Read and update each stage custom field value.
            foreach (CustomFieldValue value in values)
            {
                WorkOrderStageCustomFieldValueGETRequest valueGetReq = new WorkOrderStageCustomFieldValueGETRequest()
                {
                    WorkOrderID = workOrder.WorkOrderID,
                    StageID = stageID,
                    SettingID = value.SettingID
                };

                CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.SettingID, Is.EqualTo(value.SettingID));

                WorkOrderStageCustomFieldValuePATCHRequest valuePatchReq = new WorkOrderStageCustomFieldValuePATCHRequest()
                {
                    WorkOrderID = workOrder.WorkOrderID,
                    StageID = stageID,
                    SettingID = value.SettingID,
                    Contents = value.Contents
                };

                CustomFieldValue valuePatchRes = await Client.PatchAsync(valuePatchReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valuePatchRes.SettingID, Is.EqualTo(valuePatchReq.SettingID));

                // Verify the stage custom field value can be read after PATCH.
                valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.Contents, Is.EqualTo(valuePatchReq.Contents));
            }
        }
        #endregion
    }
}


