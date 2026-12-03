using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.SalesOrders;
using JiwaFinancials.Jiwa.JiwaServiceModel.Tables;
using NUnit.Framework;
using ServiceStack;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SalesOrderDto = JiwaFinancials.Jiwa.JiwaServiceModel.SalesOrders.SalesOrder;

namespace JiwaAPITests_v7.SalesOrders
{
    public class LineDetails : SalesOrderRouteTestBase
    {
        [Test]
        public async Task SalesOrderHistory_Lines_LineDetails_CRUD()
        {
            // Create a sales order line to add line details to.
            SalesOrderDto salesOrder = await CreateSalesOrderWithLineAsync();
            string invoiceID = salesOrder.InvoiceID;
            string invoiceHistoryID = salesOrder.Histories[0].InvoiceHistoryID;
            string invoiceLineID = salesOrder.Lines[0].InvoiceLineID;

            // Seed stock so line details can be allocated to the sales order line.
            await EnsureStockOnHandAsync(salesOrder.Lines[0].PartNo, 1M);
            QueryResponse<IN_SOH> stockQueryRes = await Client.GetAsync(new IN_SOHQuery()
            {
                InventoryID = salesOrder.Lines[0].InventoryID,
                QuantityLeftGreaterThan = 0M
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            IN_SOH availableStock = stockQueryRes.Results.First(x => x.QuantityLeft > 0M);

            // Read all line details for the sales order line.
            SalesOrderLineDetailsGETManyRequest lineDetailsGetManyReq = new SalesOrderLineDetailsGETManyRequest()
            {
                InvoiceID = invoiceID,
                InvoiceHistoryID = invoiceHistoryID,
                InvoiceLineID = invoiceLineID
            };
            List<SalesOrderLineDetail> lineDetailsGetManyRes = await Client.GetAsync(lineDetailsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(lineDetailsGetManyRes, Is.Not.Null);

            // Create a line detail.
            SalesOrderLineDetailPOSTRequest lineDetailCreateReq = new SalesOrderLineDetailPOSTRequest()
            {
                InvoiceID = invoiceID,
                InvoiceHistoryID = invoiceHistoryID,
                InvoiceLineID = invoiceLineID,
                SOHID = availableStock.LinkID,
                Quantity = 1M,
                SerialNo = availableStock.SerialNo
            };
            SalesOrderLineDetail lineDetailCreateRes = await Client.PostAsync(lineDetailCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(lineDetailCreateRes.LineDetailID, Is.Not.Null);

            // Read the created line detail.
            SalesOrderLineDetailGETRequest lineDetailGetReq = new SalesOrderLineDetailGETRequest()
            {
                InvoiceID = invoiceID,
                InvoiceHistoryID = invoiceHistoryID,
                InvoiceLineID = invoiceLineID,
                LineDetailID = lineDetailCreateRes.LineDetailID
            };
            SalesOrderLineDetail lineDetailGetRes = await Client.GetAsync(lineDetailGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(lineDetailGetRes.LineDetailID, Is.EqualTo(lineDetailCreateRes.LineDetailID));

            // Update the created line detail.
            SalesOrderLineDetailPATCHRequest lineDetailPatchReq = new SalesOrderLineDetailPATCHRequest()
            {
                InvoiceID = invoiceID,
                InvoiceHistoryID = invoiceHistoryID,
                InvoiceLineID = invoiceLineID,
                LineDetailID = lineDetailCreateRes.LineDetailID,
                Quantity = 0.5M
            };
            SalesOrderLineDetail lineDetailPatchRes = await Client.PatchAsync(lineDetailPatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(lineDetailPatchRes.LineDetailID, Is.EqualTo(lineDetailPatchReq.LineDetailID));
            Assert.That(lineDetailPatchRes.Quantity, Is.EqualTo(lineDetailPatchReq.Quantity));

            // Verify the updated line detail.
            lineDetailGetRes = await Client.GetAsync(lineDetailGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(lineDetailGetRes.Quantity, Is.EqualTo(lineDetailPatchReq.Quantity));

            // Delete the line detail.
            SalesOrderLineDetailDELETERequest lineDetailDeleteReq = new SalesOrderLineDetailDELETERequest()
            {
                InvoiceID = invoiceID,
                InvoiceHistoryID = invoiceHistoryID,
                InvoiceLineID = invoiceLineID,
                LineDetailID = lineDetailCreateRes.LineDetailID
            };
            await Client.DeleteAsync(lineDetailDeleteReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Verify the line detail was deleted.
            WebServiceException ex = Assert.ThrowsAsync<WebServiceException>(async () =>
            {
                _ = await Client.GetAsync(lineDetailGetReq);
            });
            Assert.That(ex.StatusCode, Is.EqualTo(404));

            lineDetailsGetManyRes = await Client.GetAsync(lineDetailsGetManyReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(lineDetailsGetManyRes.Any(x => x.LineDetailID == lineDetailCreateRes.LineDetailID), Is.False);
        }
    }
}
