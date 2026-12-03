using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.SalesOrders
{
    public class LineCustomFieldValues : SalesOrderRouteTestBase
    {
        [Test]
        public async Task SalesOrderHistory_LineCustomFieldValues_GETMany()
        {
            // Create a sales order line to read custom field values for.
            var salesOrder = await CreateSalesOrderWithLineAsync();

            // Read all custom field values for the sales order line.
            SalesOrderLineCustomFieldValuesGETManyRequest valuesGetManyReq = new SalesOrderLineCustomFieldValuesGETManyRequest()
            {
                InvoiceID = salesOrder.InvoiceID,
                InvoiceHistoryID = salesOrder.Histories[0].InvoiceHistoryID,
                InvoiceLineID = salesOrder.Lines[0].InvoiceLineID
            };
            List<CustomFieldValue> valuesGetManyRes = await Client.GetAsync(valuesGetManyReq);

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(valuesGetManyRes, Is.Not.Null);
        }

        [Test]
        public async Task SalesOrderHistory_LineCustomFieldValue_GET_PATCH()
        {
            // Create a sales order line and find a configured custom field value.
            var salesOrder = await CreateSalesOrderWithLineAsync();
            string invoiceHistoryID = salesOrder.Histories[0].InvoiceHistoryID;
            string invoiceLineID = salesOrder.Lines[0].InvoiceLineID;
            List<CustomFieldValue> values = await Client.GetAsync(new SalesOrderLineCustomFieldValuesGETManyRequest()
            {
                InvoiceID = salesOrder.InvoiceID,
                InvoiceHistoryID = invoiceHistoryID,
                InvoiceLineID = invoiceLineID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
            if (values.Count == 0)
            {
                Assert.Ignore("No sales order line custom field values are configured, so the item routes cannot be exercised.");
            }

            CustomFieldValue value = values[0];
            SalesOrderLineCustomFieldValueGETRequest valueGetReq = new SalesOrderLineCustomFieldValueGETRequest()
            {
                InvoiceID = salesOrder.InvoiceID,
                InvoiceHistoryID = invoiceHistoryID,
                InvoiceLineID = invoiceLineID,
                SettingID = value.SettingID
            };

            // Read the custom field value.
            CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(valueGetRes.SettingID, Is.EqualTo(value.SettingID));

            // Update the custom field value without changing its existing contents.
            SalesOrderLineCustomFieldValuePATCHRequest valuePatchReq = new SalesOrderLineCustomFieldValuePATCHRequest()
            {
                InvoiceID = salesOrder.InvoiceID,
                InvoiceHistoryID = invoiceHistoryID,
                InvoiceLineID = invoiceLineID,
                SettingID = value.SettingID,
                Contents = valueGetRes.Contents ?? string.Empty
            };
            CustomFieldValue valuePatchRes = await Client.PatchAsync(valuePatchReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(valuePatchRes.SettingID, Is.EqualTo(valuePatchReq.SettingID));
            Assert.That(valuePatchRes.Contents, Is.EqualTo(valuePatchReq.Contents));

            // Verify the custom field value can still be read after PATCH.
            valueGetRes = await Client.GetAsync(valueGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(valueGetRes.Contents, Is.EqualTo(valuePatchReq.Contents));
        }
    }
}
