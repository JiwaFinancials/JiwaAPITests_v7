using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using JiwaFinancials.Jiwa.JiwaServiceModel.Debtors;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;
using SalesQuoteDto = JiwaFinancials.Jiwa.JiwaServiceModel.SalesQuotes.SalesQuote;

namespace JiwaAPITests_v7.SalesQuotes
{
    public class LineCustomFieldValues : JiwaAPITest_v7
    {
        private async Task<SalesQuoteDto> CreateSalesQuoteWithLineAsync()
        {
            // Create an inventory item.
            InventoryPOSTRequest itemCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = "Sales Quote Line Custom Field Values Test Item",
                DefaultPrice = 10.00M
            };
            InventoryItem itemCreateRes = await Client.PostAsync(itemCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            // Create a debtor.
            DebtorPOSTRequest debtorCreateReq = new DebtorPOSTRequest()
            {
                AccountNo = RandomString(5),
                Name = "Sales Quote Line Custom Field Values Test Debtor"
            };
            await Client.PostAsync(debtorCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            // Create a sales quote with one line.
            SalesQuotePOSTRequest quoteCreateReq = new SalesQuotePOSTRequest()
            {
                DebtorAccountNo = debtorCreateReq.AccountNo,
                InvoiceInitDate = System.DateTime.Today,
                Lines = new List<JiwaFinancials.Jiwa.JiwaServiceModel.SalesQuotes.SalesQuoteLine>()
                {
                    new JiwaFinancials.Jiwa.JiwaServiceModel.SalesQuotes.SalesQuoteLine()
                    {
                        InventoryID = itemCreateRes.InventoryID,
                        QuantityOrdered = 1
                    }
                }
            };
            SalesQuoteDto quoteCreateRes = await Client.PostAsync(quoteCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(quoteCreateRes.QuoteID, Is.Not.Null);
            return quoteCreateRes;
        }

        [Test]
        public async Task SalesQuoteHistory_LineCustomFieldValues_GETMany()
        {
            // Create a sales quote line to read custom field values for.
            SalesQuoteDto quote = await CreateSalesQuoteWithLineAsync();
            string quoteHistoryID = quote.Histories[0].QuoteHistoryID;
            string quoteLineID = quote.Lines[0].QuoteLineID;

            // Read all custom field values for the sales quote line.
            List<CustomFieldValue> values = await Client.GetAsync(new SalesQuoteLineCustomFieldValuesGETManyRequest()
            {
                QuoteID = quote.QuoteID,
                QuoteHistoryID = quoteHistoryID,
                QuoteLineID = quoteLineID
            });

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
        }

        [Test]
        public async Task SalesQuoteHistory_LineCustomFieldValue_GET_PATCH()
        {
            // Create a sales quote line and find a configured custom field value.
            SalesQuoteDto quote = await CreateSalesQuoteWithLineAsync();
            string quoteHistoryID = quote.Histories[0].QuoteHistoryID;
            string quoteLineID = quote.Lines[0].QuoteLineID;
            List<CustomFieldValue> values = await Client.GetAsync(new SalesQuoteLineCustomFieldValuesGETManyRequest()
            {
                QuoteID = quote.QuoteID,
                QuoteHistoryID = quoteHistoryID,
                QuoteLineID = quoteLineID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(values, Is.Not.Null);
            if (values.Count == 0)
            {
                Assert.Ignore("No sales quote line custom field values are configured, so the item routes cannot be exercised.");
            }

            CustomFieldValue value = values[0];
            SalesQuoteLineCustomFieldValueGETRequest valueGetReq = new SalesQuoteLineCustomFieldValueGETRequest()
            {
                QuoteID = quote.QuoteID,
                QuoteHistoryID = quoteHistoryID,
                QuoteLineID = quoteLineID,
                SettingID = value.SettingID
            };

            // Read the custom field value.
            CustomFieldValue valueGetRes = await Client.GetAsync(valueGetReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(valueGetRes.SettingID, Is.EqualTo(value.SettingID));

            // Update the custom field value without changing its existing contents.
            SalesQuoteLineCustomFieldValuePATCHRequest valuePatchReq = new SalesQuoteLineCustomFieldValuePATCHRequest()
            {
                QuoteID = quote.QuoteID,
                QuoteHistoryID = quoteHistoryID,
                QuoteLineID = quoteLineID,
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
