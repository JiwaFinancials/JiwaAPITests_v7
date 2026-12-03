using JiwaFinancials.Jiwa.JiwaServiceModel;
using NUnit.Framework;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Webhooks
{
    public class Test : JiwaAPITest_v7
    {
        [Test]
        public async Task WebhooksTest_POST()
        {
            // Send a test webhook payload.
            await Client.PostAsync(new WebhooksTestPOSTRequest()
            {
                Body = "Test webhook " + RandomString(8)
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
        }
    }
}
