using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory.SOH;
using JiwaFinancials.Jiwa.JiwaServiceModel.WorkOrders;
using NUnit.Framework;
using ServiceStack;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkOrderDto = JiwaFinancials.Jiwa.JiwaServiceModel.WorkOrders.WorkOrder;
using AllocationDto = JiwaFinancials.Jiwa.JiwaServiceModel.WorkOrders.Allocation;

namespace JiwaAPITests_v7.WorkOrders
{
    public class Allocations : WorkOrderTestBase
    {
        #region "WorkOrders_Allocations"
        [Test]
        public async Task WorkOrders_Allocations_CRUD()
        {
            // Create inventory, seed stock, and create a work order for allocation tests.
            InventoryPOSTRequest inputItemCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Work Order Allocation Input Test Item",
                DefaultPrice = 12.50M
            };

            InventoryItem inputItemCreateRes = await Client.PostAsync(inputItemCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(inputItemCreateRes.InventoryID, Is.Not.Null);
            await EnsureStockOnHandAsync(inputItemCreateRes.PartNo, 5M);

            InventoryPOSTRequest outputItemCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Work Order Allocation Output Test Item",
                DefaultPrice = 99.99M
            };

            InventoryItem outputItemCreateRes = await Client.PostAsync(outputItemCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(outputItemCreateRes.InventoryID, Is.Not.Null);

            WorkOrderDto workOrderCreateRes = await CreateWorkOrderAsync();
            string workOrderID = workOrderCreateRes.WorkOrderID;
            string stageID = workOrderCreateRes.Stages[0].StageID;

            // Create the input used by the allocation.
            WorkOrderInputPOSTRequest inputCreateReq = new WorkOrderInputPOSTRequest()
            {
                WorkOrderID = workOrderID,
                StageID = stageID,
                PartNo = inputItemCreateRes.PartNo,
                Quantity = 1M,
                IsRatio = false
            };

            WorkOrderInput inputCreateRes = await Client.PostAsync(inputCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(inputCreateRes.InputID, Is.Not.Null);

            // Create the output used by the allocation.
            WorkOrderOutputPOSTRequest outputCreateReq = new WorkOrderOutputPOSTRequest()
            {
                WorkOrderID = workOrderID,
                PartNo = outputItemCreateRes.PartNo,
                Quantity = 1M,
                IsRatio = false,
                IsSerial = true,
                DecimalPlaces = 0
            };

            WorkOrderOutput outputCreateRes = await Client.PostAsync(outputCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(outputCreateRes.OutputID, Is.Not.Null);

            // Start the work order.
            WorkOrderPATCHRequest workOrderStartReq = new WorkOrderPATCHRequest()
            {
                WorkOrderID = workOrderID,
                ProductionQuantity = 1M,
                Status = WorkOrderStatuses.Started
            };

            _ = await Client.PatchAsync(workOrderStartReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            // Set the input quantity to zero so it can be fulfilled by a line detail.
            WorkOrderInputPATCHRequest inputPatchReq = new WorkOrderInputPATCHRequest()
            {
                WorkOrderID = workOrderID,
                StageID = stageID,
                InputID = inputCreateRes.InputID,
                Quantity = 0M
            };

            _ = await Client.PatchAsync(inputPatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            // Create the input line detail.
            WorkOrderInputLineDetailPOSTRequest inputLineDetailCreateReq = new WorkOrderInputLineDetailPOSTRequest()
            {
                WorkOrderID = workOrderID,
                StageID = stageID,
                InputID = inputCreateRes.InputID,
                Quantity = 1M
            };

            InventorySOHLineDetail inputLineDetailCreateRes = await Client.PostAsync(inputLineDetailCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(inputLineDetailCreateRes.LineDetailID, Is.Not.Null);

            // Create the output line detail.
            WorkOrderOutputLineDetailPOSTRequest outputLineDetailCreateReq = new WorkOrderOutputLineDetailPOSTRequest()
            {
                WorkOrderID = workOrderID,
                OutputID = outputCreateRes.OutputID,
                Quantity = 1M,
                SerialNo = RandomString(8)
            };

            InventorySOHLineDetail outputLineDetailCreateRes = await Client.PostAsync(outputLineDetailCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(outputLineDetailCreateRes.LineDetailID, Is.Not.Null);

            // Create allocation.
            WorkOrderAllocationPOSTRequest allocationCreateReq = new WorkOrderAllocationPOSTRequest()
            {
                WorkOrderID = workOrderID,
                InputLineDetailID = inputLineDetailCreateRes.LineDetailID,
                OutputLineDetailID = outputLineDetailCreateRes.LineDetailID,
                InputQuantity = 1M,
                OutputQuantity = 1M
            };

            AllocationDto allocationCreateRes = await Client.PostAsync(allocationCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(allocationCreateRes.AllocationID, Is.Not.Null);
            Assert.That(allocationCreateRes.InputLineDetailID, Is.EqualTo(inputLineDetailCreateRes.LineDetailID));
            Assert.That(allocationCreateRes.OutputLineDetailID, Is.EqualTo(outputLineDetailCreateRes.LineDetailID));
            Assert.That(allocationCreateRes.InputQuantity, Is.EqualTo(1M));
            Assert.That(allocationCreateRes.OutputQuantity, Is.EqualTo(1M));

            // Read all allocations and verify the created allocation is returned.
            WorkOrderAllocationsGETManyRequest allocationsGetManyReq = new WorkOrderAllocationsGETManyRequest()
            {
                WorkOrderID = workOrderID
            };

            List<AllocationDto> allocationsGetManyRes = await Client.GetAsync(allocationsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(allocationsGetManyRes.Any(x => x.AllocationID == allocationCreateRes.AllocationID), Is.True);

            // Read allocation.
            WorkOrderAllocationGETRequest allocationGetReq = new WorkOrderAllocationGETRequest()
            {
                WorkOrderID = workOrderID,
                AllocationID = allocationCreateRes.AllocationID
            };

            AllocationDto allocationGetRes = await Client.GetAsync(allocationGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(allocationGetRes.AllocationID, Is.EqualTo(allocationCreateRes.AllocationID));
            Assert.That(allocationGetRes.InputLineDetailID, Is.EqualTo(inputLineDetailCreateRes.LineDetailID));
            Assert.That(allocationGetRes.OutputLineDetailID, Is.EqualTo(outputLineDetailCreateRes.LineDetailID));

            // Delete allocation.
            WorkOrderAllocationDELETERequest allocationDeleteReq = new WorkOrderAllocationDELETERequest()
            {
                WorkOrderID = workOrderID,
                AllocationID = allocationCreateRes.AllocationID
            };

            await Client.DeleteAsync(allocationDeleteReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Verify deletion.
            WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
            {
                _ = await Client.GetAsync(allocationGetReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));

            allocationsGetManyRes = await Client.GetAsync(allocationsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(allocationsGetManyRes.Any(x => x.AllocationID == allocationCreateRes.AllocationID), Is.False);
        }
        #endregion
    }
}
