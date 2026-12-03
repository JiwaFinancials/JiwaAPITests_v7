using JiwaFinancials.Jiwa.JiwaServiceModel;
using NUnit.Framework;

namespace JiwaAPITests_v7.Inventory
{
    public class CustomField : InventoryTestBase
    {
        [Test]
        public async Task InventoryCustomFields()
        {
            await Client.GetAsync(new InventoryCustomFieldsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
        }
    }
}
