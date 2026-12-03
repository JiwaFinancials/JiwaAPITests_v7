using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using NUnit.Framework;
using ServiceStack;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.SalesOrders
{
    public class CustomFields : SalesOrderRouteTestBase
    {
        [Test]
        public async Task SalesOrders_CustomFields_GET()
        {
            // Read sales order custom field definitions.
            List<CustomField> customFields = await Client.GetAsync(new SalesOrderCustomFieldsGETManyRequest());

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
        }

        [Test]
        public async Task SalesOrders_CustomField_GET()
        {
            // Find a configured sales order custom field.
            List<CustomField> customFields = await Client.GetAsync(new SalesOrderCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            if (customFields.Count == 0)
            {
                Assert.Ignore("No sales order custom fields are configured, so the item route cannot be exercised.");
            }

            // Read the custom field definition.
            CustomField customField = customFields[0];
            CustomField customFieldGetRes = await Client.GetAsync<CustomField>($"/SalesOrders/CustomFields/{customField.SettingID}");

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
        }

        [Test]
        public async Task SalesOrderHistory_CustomFields_GET()
        {
            // Read sales order history custom field definitions.
            List<CustomField> customFields = await Client.GetAsync(new SalesOrderHistoryCustomFieldsGETManyRequest());

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
        }

        [Test]
        public async Task SalesOrderLines_CustomFields_GET()
        {
            // Read sales order line custom field definitions.
            List<CustomField> customFields = await Client.GetAsync(new SalesOrderLineCustomFieldsGETManyRequest());

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
        }

        [Test]
        public async Task SalesOrderLines_CustomField_GET()
        {
            // Find a configured sales order line custom field.
            List<CustomField> customFields = await Client.GetAsync(new SalesOrderLineCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            if (customFields.Count == 0)
            {
                Assert.Ignore("No sales order line custom fields are configured, so the item route cannot be exercised.");
            }

            // Read the custom field definition.
            CustomField customField = customFields[0];
            CustomField customFieldGetRes = await Client.GetAsync<CustomField>($"/SalesOrders/Lines/CustomFields/{customField.SettingID}");

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
        }
    }
}
