using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Creditors;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using JiwaFinancials.Jiwa.JiwaServiceModel.LandedCost.Shipments;
using JiwaFinancials.Jiwa.JiwaServiceModel.PurchaseOrders;
using NUnit.Framework;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PurchaseOrderDto = JiwaFinancials.Jiwa.JiwaServiceModel.PurchaseOrders.PurchaseOrder;
using ShipmentDto = JiwaFinancials.Jiwa.JiwaServiceModel.LandedCost.Shipments.Shipment;

namespace JiwaAPITests_v7.Shipments
{
    public class Shipment : JiwaAPITest_v7
    {
        #region "{Main}"
        [Test]
        public async Task Shipment_CRUD()
        {
            // Create a shipment.
            LandedCostShipmentPOSTRequest shipmentCreateReq = new LandedCostShipmentPOSTRequest()
            {
                DeliveryNotes = "Shipment " + RandomString(8)
            };

            ShipmentDto shipmentCreateRes = await Client.PostAsync(shipmentCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(shipmentCreateRes.ShipmentID, Is.Not.Null);

            // Read the created shipment.
            LandedCostShipmentGETRequest shipmentGetReq = new LandedCostShipmentGETRequest()
            {
                ShipmentID = shipmentCreateRes.ShipmentID
            };

            ShipmentDto shipmentGetRes = await Client.GetAsync(shipmentGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(shipmentGetRes.ShipmentID, Is.EqualTo(shipmentCreateRes.ShipmentID));

            // Update the shipment.
            LandedCostShipmentPATCHRequest shipmentPatchReq = new LandedCostShipmentPATCHRequest()
            {
                ShipmentID = shipmentCreateRes.ShipmentID,
                DeliveryNotes = "Updated Shipment " + RandomString(8),
                WayBillNo = "WB" + RandomString(6)
            };

            ShipmentDto shipmentPatchRes = await Client.PatchAsync(shipmentPatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(shipmentPatchRes.ShipmentID, Is.EqualTo(shipmentPatchReq.ShipmentID));
            Assert.That(shipmentPatchRes.ShipmentID, Is.EqualTo(shipmentCreateRes.ShipmentID));
            Assert.That(shipmentPatchRes.DeliveryNotes, Is.EqualTo(shipmentPatchReq.DeliveryNotes));

            // Verify the shipment was updated.
            shipmentGetRes = await Client.GetAsync(shipmentGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(shipmentGetRes.DeliveryNotes, Is.EqualTo(shipmentPatchReq.DeliveryNotes));
        }
        #endregion

        #region "{Activate}"
        [Test]
        public async Task Shipment_Activate()
        {
            // Create a shipment to activate.
            LandedCostShipmentPOSTRequest shipmentCreateReq = new LandedCostShipmentPOSTRequest();
            ShipmentDto shipmentCreateRes = await Client.PostAsync(shipmentCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(shipmentCreateRes.ShipmentID, Is.Not.Null);

            // Activate the created shipment.
            LandedCostShipmentACTIVATERequest shipmentActivateReq = new LandedCostShipmentACTIVATERequest()
            {
                ShipmentID = shipmentCreateRes.ShipmentID
            };

            await Client.PostAsync(shipmentActivateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
        }
        #endregion

        #region "{FromPurchaseOrders}"
        [Test]
        public async Task Shipment_FromPurchaseOrders_CreatesShipment()
        {
            // Create an inventory item for the purchase order line.
            InventoryPOSTRequest inventoryCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Shipment From Purchase Orders Test Item",
                DefaultPrice = 10.00M
            };

            InventoryItem inventoryCreateRes = await Client.PostAsync(inventoryCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(inventoryCreateRes.InventoryID, Is.Not.Null);

            // Create a creditor and purchase order.
            CreditorPOSTRequest creditorCreateReq = new CreditorPOSTRequest()
            {
                AccountNo = RandomString(5),
                Name = "Shipment From Purchase Orders Test Creditor"
            };

            Creditor creditorCreateRes = await Client.PostAsync(creditorCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(creditorCreateRes.CreditorID, Is.Not.Null);

            PurchaseOrderPOSTRequest purchaseOrderCreateReq = new PurchaseOrderPOSTRequest()
            {
                CreditorAccountNo = creditorCreateRes.AccountNo,
                Reference = "PO-" + RandomString(8),
                OrderDate = DateTime.Today,
                Lines = new List<PurchaseOrderLine>()
                {
                    new PurchaseOrderLine()
                    {
                        PartNo = inventoryCreateRes.PartNo,
                        Quantity = 2M
                    }
                }
            };

            PurchaseOrderDto purchaseOrderCreateRes = await Client.PostAsync(purchaseOrderCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(purchaseOrderCreateRes.PurchaseOrderID, Is.Not.Null);
            Assert.That(purchaseOrderCreateRes.OrderNo, Is.Not.Null);

            // Activate the purchase order before creating a shipment from it.
            PurchaseOrderACTIVATERequest purchaseOrderActivateReq = new PurchaseOrderACTIVATERequest()
            {
                PurchaseOrderID = purchaseOrderCreateRes.PurchaseOrderID
            };

            await Client.PostAsync(purchaseOrderActivateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            // Create a shipment from the purchase order number.
            LandedCostShipmentCREATEFromPORequest shipmentCreateFromPOReq = new LandedCostShipmentCREATEFromPORequest()
            {
                OrderNos = new[] { purchaseOrderCreateRes.OrderNo }
            };

            ShipmentDto shipmentCreateFromPORes = await Client.PostAsync<ShipmentDto>(
                $"/Shipments/FromPurchaseOrders/{Uri.EscapeDataString(purchaseOrderCreateRes.OrderNo)}",
                shipmentCreateFromPOReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(shipmentCreateFromPORes.ShipmentID, Is.Not.Null);
            Assert.That(shipmentCreateFromPORes.PurchaseOrders.Any(x => x.OrderNo == purchaseOrderCreateRes.OrderNo), Is.True);
        }
        #endregion
    }
}


