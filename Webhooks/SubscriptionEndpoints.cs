using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Tables;
using JiwaFinancials.Jiwa.JiwaServiceModel.Webhooks;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Webhooks
{
    public class SubscriptionEndpoints : JiwaAPITest_v7
    {
        private async Task<(string SubscriberID, string SubscriptionID)> CreateSubscription()
        {
            // Read available webhook events to use a valid event name.
            List<WebHookEvent> eventsGetManyRes = await Client.GetAsync(new WebhooksEventsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(eventsGetManyRes, Is.Not.Null.And.Not.Empty);

            // Create a subscriber and subscription for the route test.
            SY_WebhookSubscriber subscriberPostRes = await Client.PostAsync(new WebhooksSubscriberPOSTRequest()
            {
                Name = "Test Subscriber " + RandomString(8),
                IsEnabled = true
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(subscriberPostRes.RecID, Is.Not.EqualTo(Guid.Empty));

            SY_WebhookSubscription subscriptionPostRes = await Client.PostAsync(new WebhooksSubscriptionPOSTRequest()
            {
                SubscriberID = subscriberPostRes.RecID.ToString(),
                EventName = eventsGetManyRes[0].Name,
                URL = "https://example.com/webhook/" + RandomString(8)
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(subscriptionPostRes.RecID, Is.Not.EqualTo(Guid.Empty));

            return (subscriberPostRes.RecID.ToString(), subscriptionPostRes.RecID.ToString());
        }

        [Test]
        public async Task Subscriptions_GET()
        {
            (string subscriberID, string subscriptionID) = await CreateSubscription();

            // Read all subscriptions for the subscriber.
            List<SY_WebhookSubscription> subscriptionsGetManyRes = await Client.GetAsync(new WebhooksSubscriptionsGETManyRequest()
            {
                SubscriberID = subscriberID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(subscriptionsGetManyRes, Is.Not.Null);
            Assert.That(subscriptionsGetManyRes.Exists(x => x.RecID.ToString() == subscriptionID), Is.True);

            // Delete the test subscription and subscriber.
            await Client.DeleteAsync(new WebhooksSubscriptionDELETERequest()
            {
                SubscriberID = subscriberID,
                SubscriptionID = subscriptionID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
            await Client.DeleteAsync(new WebhooksSubscriberDELETERequest() { SubscriberID = subscriberID });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
        }

        [Test]
        public async Task Subscription_DELETE()
        {
            (string subscriberID, string subscriptionID) = await CreateSubscription();

            // Delete the subscription.
            await Client.DeleteAsync(new WebhooksSubscriptionDELETERequest()
            {
                SubscriberID = subscriberID,
                SubscriptionID = subscriptionID
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));

            // Delete the subscriber.
            await Client.DeleteAsync(new WebhooksSubscriberDELETERequest() { SubscriberID = subscriberID });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
        }
    }
}
