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
    public class Instructions : WorkOrderTestBase
    {
        #region "WorkOrders_Stages_Instructions"
        [Test]
        public async Task WorkOrders_Stages_Instructions_CRUD()
        {
            // Create a work order to use for stage instruction tests.
            WorkOrderDto workOrderCreateRes = await CreateWorkOrderAsync();
            string workOrderID = workOrderCreateRes.WorkOrderID;
            string stageID = workOrderCreateRes.Stages[0].StageID;

            // Read all instructions for the work order stage.
            WorkOrderInstructionsGETManyRequest instructionsGetManyReq = new WorkOrderInstructionsGETManyRequest()
            {
                WorkOrderID = workOrderID,
                StageID = stageID
            };

            List<WorkOrderInstruction> instructionsGetManyRes = await Client.GetAsync(instructionsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            // Add an instruction to the work order stage.
            WorkOrderInstructionPOSTRequest instructionCreateReq = new WorkOrderInstructionPOSTRequest()
            {
                WorkOrderID = workOrderID,
                StageID = stageID,
                InstructionText = "Instruction " + RandomString(8)
            };

            WorkOrderInstruction instructionCreateRes = await Client.PostAsync(instructionCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(instructionCreateRes.InstructionID, Is.Not.Null);
            Assert.That(instructionCreateRes.InstructionText, Is.EqualTo(instructionCreateReq.InstructionText));

            // Read all instructions again and ensure the new instruction is returned.
            instructionsGetManyRes = await Client.GetAsync(instructionsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(instructionsGetManyRes.Any(x => x.InstructionID == instructionCreateRes.InstructionID), Is.True);

            // Read the created instruction.
            WorkOrderInstructionGETRequest instructionGetReq = new WorkOrderInstructionGETRequest()
            {
                WorkOrderID = workOrderID,
                StageID = stageID,
                InstructionID = instructionCreateRes.InstructionID
            };

            WorkOrderInstruction instructionGetRes = await Client.GetAsync(instructionGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(instructionGetRes.InstructionID, Is.EqualTo(instructionCreateRes.InstructionID));
            Assert.That(instructionGetRes.InstructionText, Is.EqualTo(instructionCreateReq.InstructionText));

            // Update the instruction.
            WorkOrderInstructionPATCHRequest instructionPatchReq = new WorkOrderInstructionPATCHRequest()
            {
                WorkOrderID = workOrderID,
                StageID = stageID,
                InstructionID = instructionCreateRes.InstructionID,
                InstructionText = "Updated instruction " + RandomString(8)
            };

            WorkOrderInstruction instructionPatchRes = await Client.PatchAsync(instructionPatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(instructionPatchRes.InstructionID, Is.EqualTo(instructionPatchReq.InstructionID));
            Assert.That(instructionPatchRes.InstructionID, Is.EqualTo(instructionCreateRes.InstructionID));
            Assert.That(instructionPatchRes.InstructionText, Is.EqualTo(instructionPatchReq.InstructionText));

            // Verify the instruction was updated.
            instructionGetRes = await Client.GetAsync(instructionGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(instructionGetRes.InstructionText, Is.EqualTo(instructionPatchReq.InstructionText));

            // Delete the instruction.
            WorkOrderInstructionDELETERequest instructionDeleteReq = new WorkOrderInstructionDELETERequest()
            {
                WorkOrderID = workOrderID,
                StageID = stageID,
                InstructionID = instructionCreateRes.InstructionID
            };

            await Client.DeleteAsync(instructionDeleteReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Verify the instruction was deleted.
            WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
            {
                _ = await Client.GetAsync(instructionGetReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));

            // Read all instructions again and ensure the deleted instruction is no longer returned.
            instructionsGetManyRes = await Client.GetAsync(instructionsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(instructionsGetManyRes.Any(x => x.InstructionID == instructionCreateRes.InstructionID), Is.False);
        }

        [Test]
        public async Task WorkOrders_Instructions_CustomFields_GET()
        {
            // Read all work order instruction custom fields.
            List<CustomField> customFields = await Client.GetAsync(new WorkOrderInstructionCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
            if (customFields.Count == 0)
            {
                // Verify a missing work order instruction custom field returns 404.
                WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new WorkOrderInstructionCustomFieldGETRequest()
                    {
                        SettingID = "TEST_SETTING_DOES_NOT_EXIST"
                    });
                });
                Assert.That(ex.StatusCode, Is.EqualTo(404));
                return;
            }

            // Read each work order instruction custom field.
            foreach (CustomField customField in customFields)
            {
                CustomField customFieldGetRes = await Client.GetAsync(new WorkOrderInstructionCustomFieldGETRequest()
                {
                    SettingID = customField.SettingID
                });

                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
            }
        }

        [Test]
        public async Task WorkOrders_Instructions_CustomFieldValues_GET_PATCH()
        {
            // Create a work order and instruction to use for custom field value tests.
            WorkOrderDto workOrder = await CreateWorkOrderAsync();
            string stageID = workOrder.Stages[0].StageID;

            WorkOrderInstruction instruction = await Client.PostAsync(new WorkOrderInstructionPOSTRequest()
            {
                WorkOrderID = workOrder.WorkOrderID,
                StageID = stageID,
                InstructionText = "Custom field value test instruction " + RandomString(6)
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(instruction.InstructionID, Is.Not.Null);

            // Read all custom field values for the instruction.
            WorkOrderInstructionCustomFieldValuesGETManyRequest valuesGetManyReq = new WorkOrderInstructionCustomFieldValuesGETManyRequest()
            {
                WorkOrderID = workOrder.WorkOrderID,
                StageID = stageID,
                InstructionID = instruction.InstructionID
            };

            List<CustomFieldValue> values = await Client.GetAsync(valuesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
            if (values.Count == 0)
            {
                string missingSettingID = "TEST_SETTING_DOES_NOT_EXIST";

                // Verify a missing instruction custom field value returns 404 for GET and PATCH.
                WebServiceException getEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.GetAsync(new WorkOrderInstructionCustomFieldValueGETRequest()
                    {
                        WorkOrderID = workOrder.WorkOrderID,
                        StageID = stageID,
                        InstructionID = instruction.InstructionID,
                        SettingID = missingSettingID
                    });
                });
                Assert.That(getEx.StatusCode, Is.EqualTo(404));

                WebServiceException patchEx = Assert.ThrowsAsync<WebServiceException>(async () =>
                {
                    _ = await Client.PatchAsync(new WorkOrderInstructionCustomFieldValuePATCHRequest()
                    {
                        WorkOrderID = workOrder.WorkOrderID,
                        StageID = stageID,
                        InstructionID = instruction.InstructionID,
                        SettingID = missingSettingID,
                        Contents = "Test value"
                    });
                });
                Assert.That(patchEx.StatusCode, Is.EqualTo(404));
                return;
            }

            // Read and update each instruction custom field value.
            foreach (CustomFieldValue value in values)
            {
                WorkOrderInstructionCustomFieldValueGETRequest valueGetReq = new WorkOrderInstructionCustomFieldValueGETRequest()
                {
                    WorkOrderID = workOrder.WorkOrderID,
                    StageID = stageID,
                    InstructionID = instruction.InstructionID,
                    SettingID = value.SettingID
                };

                CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(valueGetRes.SettingID, Is.EqualTo(value.SettingID));

                WorkOrderInstructionCustomFieldValuePATCHRequest valuePatchReq = new WorkOrderInstructionCustomFieldValuePATCHRequest()
                {
                    WorkOrderID = workOrder.WorkOrderID,
                    StageID = stageID,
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
        }
        #endregion
    }
}


