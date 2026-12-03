using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.LandedCost.BookIns;
using JiwaFinancials.Jiwa.JiwaServiceModel.LandedCost.Shipments;
using JiwaFinancials.Jiwa.JiwaServiceModel.PurchaseOrders;
using JiwaAPITests_v7.PurchaseOrders;
using ServiceStack;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookInDto = JiwaFinancials.Jiwa.JiwaServiceModel.LandedCost.BookIns.BookIn;
using BookInLineDto = JiwaFinancials.Jiwa.JiwaServiceModel.LandedCost.BookIns.BookInLine;
using PurchaseOrderDto = JiwaFinancials.Jiwa.JiwaServiceModel.PurchaseOrders.PurchaseOrder;

namespace JiwaAPITests_v7.BookIns
{
    public class Lines : PurchaseOrderTestBase
    {
        private async Task<(Shipment shipment, BookInDto bookIn)> CreateBookInWithLineAsync()
        {
            // Create parent resource
            (_, _, PurchaseOrderDto purchaseOrderCreateRes) = await CreatePurchaseOrderWithLineAsync();

            PurchaseOrderACTIVATERequest purchaseOrderActivateReq = new PurchaseOrderACTIVATERequest()
            {
                PurchaseOrderID = purchaseOrderCreateRes.PurchaseOrderID
            };

            _ = await Client.PostAsync(purchaseOrderActivateReq);

            // Create a shipment and append the purchase order.
            LandedCostShipmentPOSTRequest shipmentCreateReq = new LandedCostShipmentPOSTRequest();
            Shipment shipmentCreateRes = await Client.PostAsync(shipmentCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(shipmentCreateRes.ShipmentID, Is.Not.Null.And.Not.Empty);

            LandedCostShipmentPurchaseOrderPOSTRequest shipmentPurchaseOrderCreateReq = new LandedCostShipmentPurchaseOrderPOSTRequest()
            {
                ShipmentID = shipmentCreateRes.ShipmentID,
                OrderID = purchaseOrderCreateRes.PurchaseOrderID
            };

            _ = await Client.PostAsync(shipmentPurchaseOrderCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            // Receive stock from the purchase order line to create a book in.
            PurchaseOrderReceiveStockCREATEFromPOLinesRequest receiveStockReq = new PurchaseOrderReceiveStockCREATEFromPOLinesRequest()
            {
                ReceivedDate = System.DateTime.Today,
                ReceivedPOLineQuantities = new List<ReceivedPOLineQuantity>()
                {
                    new ReceivedPOLineQuantity()
                    {
                        OrderLineID = purchaseOrderCreateRes.Lines[0].PurchaseOrderLineID,
                        Quantity = 2M
                    }
                }
            };

            List<ReceivalDocument> receiveStockRes = await Client.PostAsync(receiveStockReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            ReceivalDocument bookInDocument = receiveStockRes.Single(x => x.IsLandedCostBookIn == true && !string.IsNullOrWhiteSpace(x.DocumentID));

            LandedCostBookInGETRequest bookInGetReq = new LandedCostBookInGETRequest()
            {
                BookInID = bookInDocument.DocumentID
            };

            BookInDto bookInCreateRes = await Client.GetAsync(bookInGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(bookInCreateRes.BookInID, Is.EqualTo(bookInDocument.DocumentID));

            return (shipmentCreateRes, bookInCreateRes);
        }

        #region "{Lines}"
        [Test]
        public async Task BookIn_Lines_ReadUpdateDelete()
        {
            // Create parent resource
            (_, BookInDto bookInCreateRes) = await CreateBookInWithLineAsync();

            // Read child resources
            LandedCostBookInLinesGETManyRequest linesGetManyReq = new LandedCostBookInLinesGETManyRequest()
            {
                BookInID = bookInCreateRes.BookInID
            };

            List<BookInLineDto> linesGetManyRes = await Client.GetAsync(linesGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(linesGetManyRes, Is.Not.Null);
            Assert.That(linesGetManyRes.Count, Is.GreaterThan(0));

            BookInLineDto firstLine = linesGetManyRes.First();
            Assert.That(firstLine.LineID, Is.Not.Null.And.Not.Empty);

            // Read child resource
            LandedCostBookInLineGETRequest lineGetReq = new LandedCostBookInLineGETRequest()
            {
                BookInID = bookInCreateRes.BookInID,
                LineID = firstLine.LineID
            };

            BookInLineDto lineGetRes = await Client.GetAsync(lineGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(lineGetRes.LineID, Is.EqualTo(firstLine.LineID));

            // Update child resource
            decimal updatedQuantity = (lineGetRes.Quantity ?? 0M) + 1M;
            LandedCostBookInLinePATCHRequest linePatchReq = new LandedCostBookInLinePATCHRequest()
            {
                BookInID = bookInCreateRes.BookInID,
                LineID = firstLine.LineID,
                Quantity = updatedQuantity
            };

            BookInLineDto linePatchRes = await Client.PatchAsync(linePatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(linePatchRes.LineID, Is.EqualTo(linePatchReq.LineID));
            Assert.That(linePatchRes.Quantity, Is.EqualTo(updatedQuantity));

            // Verify update
            lineGetRes = await Client.GetAsync(lineGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(lineGetRes.Quantity, Is.EqualTo(updatedQuantity));

            // Delete child resource
            LandedCostBookInLineDELETERequest lineDeleteReq = new LandedCostBookInLineDELETERequest()
            {
                BookInID = bookInCreateRes.BookInID,
                LineID = firstLine.LineID
            };

            await Client.DeleteAsync(lineDeleteReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Verify deletion
            WebServiceException lineDeleteEx = Assert.ThrowsAsync<WebServiceException>(async () =>
            {
                _ = await Client.GetAsync(lineGetReq);
            });
            Assert.That(lineDeleteEx.StatusCode, Is.EqualTo(404));
        }
        #endregion
    }
}
