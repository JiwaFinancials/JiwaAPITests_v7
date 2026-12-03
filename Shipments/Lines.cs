using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Creditors;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using JiwaFinancials.Jiwa.JiwaServiceModel.LandedCost.Shipments;
using JiwaFinancials.Jiwa.JiwaServiceModel.PurchaseOrders;
using NUnit.Framework;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PurchaseOrderDto = JiwaFinancials.Jiwa.JiwaServiceModel.PurchaseOrders.PurchaseOrder;
using ShipmentDto = JiwaFinancials.Jiwa.JiwaServiceModel.LandedCost.Shipments.Shipment;
using ShipmentLineDto = JiwaFinancials.Jiwa.JiwaServiceModel.LandedCost.Shipments.ShipmentLine;

namespace JiwaAPITests_v7.Shipments
{
    public class Lines : JiwaAPITest_v7
    {
        #region "{Lines}"
        [Test]
        public async Task ShipmentLines_ReadAndUpdate()
        {
            // Create a shipment.
            LandedCostShipmentPOSTRequest shipmentCreateReq = new LandedCostShipmentPOSTRequest()
            {
                DeliveryNotes = "Shipment " + RandomString(8)
            };

            ShipmentDto shipmentCreateRes = await Client.PostAsync(shipmentCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(shipmentCreateRes.ShipmentID, Is.Not.Null);

            // Read all shipment lines for the created shipment.
            LandedCostShipmentLinesGETManyRequest shipmentLinesGetManyReq = new LandedCostShipmentLinesGETManyRequest()
            {
                ShipmentID = shipmentCreateRes.ShipmentID
            };

            List<ShipmentLineDto> shipmentLinesGetManyRes = await Client.GetAsync(shipmentLinesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(shipmentLinesGetManyRes, Is.Not.Null);
        }

        [Test]
        public async Task ShipmentLines_ReadAndUpdateByID()
        {
            // Create an inventory item and creditor for the purchase order.
            InventoryPOSTRequest inventoryCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Shipment Line Test Item",
                DefaultPrice = 10.00M
            };

            InventoryItem inventoryCreateRes = await Client.PostAsync(inventoryCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(inventoryCreateRes.InventoryID, Is.Not.Null);

            CreditorPOSTRequest creditorCreateReq = new CreditorPOSTRequest()
            {
                AccountNo = RandomString(5),
                Name = "Shipment Line Test Creditor"
            };

            Creditor creditorCreateRes = await Client.PostAsync(creditorCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(creditorCreateRes.CreditorID, Is.Not.Null);

            // Create and activate a purchase order with a line.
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

            PurchaseOrderACTIVATERequest purchaseOrderActivateReq = new PurchaseOrderACTIVATERequest()
            {
                PurchaseOrderID = purchaseOrderCreateRes.PurchaseOrderID
            };

            await Client.PostAsync(purchaseOrderActivateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            // Create a shipment and append the purchase order.
            LandedCostShipmentPOSTRequest shipmentCreateReq = new LandedCostShipmentPOSTRequest()
            {
                DeliveryNotes = "Shipment " + RandomString(8)
            };

            ShipmentDto shipmentCreateRes = await Client.PostAsync(shipmentCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(shipmentCreateRes.ShipmentID, Is.Not.Null);

            LandedCostShipmentPurchaseOrderPOSTRequest shipmentPurchaseOrderCreateReq = new LandedCostShipmentPurchaseOrderPOSTRequest()
            {
                ShipmentID = shipmentCreateRes.ShipmentID,
                OrderID = purchaseOrderCreateRes.PurchaseOrderID
            };

            await Client.PostAsync(shipmentPurchaseOrderCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            // Read a shipment line by its IDs.
            LandedCostShipmentLinesGETManyRequest shipmentLinesGetManyReq = new LandedCostShipmentLinesGETManyRequest()
            {
                ShipmentID = shipmentCreateRes.ShipmentID
            };

            List<ShipmentLineDto> shipmentLinesGetManyRes = await Client.GetAsync(shipmentLinesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(shipmentLinesGetManyRes, Is.Not.Empty);

            ShipmentLineDto shipmentLine = shipmentLinesGetManyRes[0];
            Assert.That(shipmentLine.LineID, Is.Not.Null);

            LandedCostShipmentLineGETRequest shipmentLineGetReq = new LandedCostShipmentLineGETRequest()
            {
                ShipmentID = shipmentCreateRes.ShipmentID,
                LineID = shipmentLine.LineID
            };

            ShipmentLineDto shipmentLineGetRes = await Client.GetAsync(shipmentLineGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(shipmentLineGetRes.LineID, Is.EqualTo(shipmentLine.LineID));
            Assert.That(shipmentLineGetRes.InventoryID, Is.EqualTo(inventoryCreateRes.InventoryID));

            // Update the shipment line and verify the change.
            LandedCostShipmentLinePATCHRequest shipmentLinePatchReq = new LandedCostShipmentLinePATCHRequest()
            {
                ShipmentID = shipmentCreateRes.ShipmentID,
                LineID = shipmentLine.LineID,
                Weight = 12.5M
            };

            ShipmentLineDto shipmentLinePatchRes = await Client.PatchAsync(shipmentLinePatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(shipmentLinePatchRes.LineID, Is.EqualTo(shipmentLine.LineID));
            Assert.That(shipmentLinePatchRes.Weight, Is.EqualTo(shipmentLinePatchReq.Weight));

            shipmentLineGetRes = await Client.GetAsync(shipmentLineGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(shipmentLineGetRes.Weight, Is.EqualTo(shipmentLinePatchReq.Weight));
        }
        #endregion
    }
}
