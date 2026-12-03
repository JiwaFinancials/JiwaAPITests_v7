using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;
using NUnit.Framework;
using ServiceStack;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.SalesQuotes
{
    public class CustomFields : JiwaAPITest_v7
    {
        [Test]
        public async Task SalesQuotes_CustomFields_GET()
        {
            // Read sales quote custom field definitions.
            List<CustomField> customFields = await Client.GetAsync(new SalesQuoteCustomFieldsGETManyRequest());

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
        }

        [Test]
        public async Task SalesQuotes_CustomField_GET()
        {
            // Find a configured sales quote custom field.
            List<CustomField> customFields = await Client.GetAsync(new SalesQuoteCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
            if (customFields.Count == 0)
            {
                Assert.Ignore("No sales quote custom fields are configured, so the item route cannot be exercised.");
            }

            // Read the custom field definition.
            CustomField customField = customFields[0];
            CustomField customFieldGetRes = await Client.GetAsync<CustomField>($"/SalesQuotes/CustomFields/{customField.SettingID}");

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
        }

        [Test]
        public async Task SalesQuoteLines_CustomFields_GET()
        {
            // Read sales quote line custom field definitions.
            List<CustomField> customFields = await Client.GetAsync(new SalesQuoteLineCustomFieldsGETManyRequest());

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
        }

        [Test]
        public async Task SalesQuoteLines_CustomField_GET()
        {
            // Find a configured sales quote line custom field.
            List<CustomField> customFields = await Client.GetAsync(new SalesQuoteLineCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFields, Is.Not.Null);
            if (customFields.Count == 0)
            {
                Assert.Ignore("No sales quote line custom fields are configured, so the item route cannot be exercised.");
            }

            // Read the custom field definition.
            CustomField customField = customFields[0];
            CustomField customFieldGetRes = await Client.GetAsync<CustomField>($"/SalesQuotes/Lines/CustomFields/{customField.SettingID}");

            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(customFieldGetRes.SettingID, Is.EqualTo(customField.SettingID));
        }
    }
}
