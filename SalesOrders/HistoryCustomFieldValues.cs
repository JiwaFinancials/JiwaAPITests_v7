using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.SalesOrders
{
    public class HistoryCustomFieldValues : SalesOrderRouteTestBase
    {
        [Test]
        public async Task SalesOrderHistory_CustomFieldValues_GETMany()
        {
            // Create a sales order with a history to read custom field values for.
            var salesOrder = await CreateSalesOrderWithLineAsync();

            // Read all custom field values for the sales order history.
            SalesOrderHistoryCustomFieldValuesGETManyRequest valuesGetManyReq = new SalesOrderHistoryCustomFieldValuesGETManyRequest()
            {
                InvoiceID = salesOrder.InvoiceID,
                InvoiceHistoryID = salesOrder.Histories[0].InvoiceHistoryID
            };
            List<CustomFieldValue> valuesGetManyRes = await Client.GetAsync(valuesGetManyReq);

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(valuesGetManyRes, Is.Not.Null);
        }

        [Test]
        public async Task SalesOrderHistory_CustomFieldValue_GET_PATCH()
        {
            // Create a sales order and find a configured history custom field value.
            var salesOrder = await CreateSalesOrderWithLineAsync();
            string invoiceHistoryID = salesOrder.Histories[0].InvoiceHistoryID;
            List<CustomFieldValue> values = await Client.GetAsync(new SalesOrderHistoryCustomFieldValuesGETManyRequest()
            {
                InvoiceID = salesOrder.InvoiceID,
                InvoiceHistoryID = invoiceHistoryID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
            if (values.Count == 0)
            {
                Assert.Ignore("No sales order history custom field values are configured, so the item routes cannot be exercised.");
            }

            CustomFieldValue value = values[0];
            SalesOrderHistoryCustomFieldValuesGETRequest valueGetReq = new SalesOrderHistoryCustomFieldValuesGETRequest()
            {
                InvoiceID = salesOrder.InvoiceID,
                InvoiceHistoryID = invoiceHistoryID,
                SettingID = value.SettingID
            };

            // Read the custom field value.
            CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(valueGetRes.SettingID, Is.EqualTo(value.SettingID));

            // Update the custom field value without changing its existing contents.
            SalesOrderHistoryCustomFieldValuesPATCHRequest valuePatchReq = new SalesOrderHistoryCustomFieldValuesPATCHRequest()
            {
                InvoiceID = salesOrder.InvoiceID,
                InvoiceHistoryID = invoiceHistoryID,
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
