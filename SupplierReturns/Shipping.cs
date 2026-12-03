using JiwaFinancials.Jiwa.JiwaServiceModel;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.SupplierReturns
{
    public class Shipping : SupplierReturnTestBase
    {
        [Test]
        public async Task SupplierReturnShipping_GET_NotFound_ForInvalidShippingID()
        {
            // The API exposes only a GET route for supplier return shipping, so no test-owned
            // shipping record can be created through the public routes.
            SupplierReturnShippingGETRequest shippingGetReq = new SupplierReturnShippingGETRequest
            {
                ShippingID = Guid.NewGuid().ToString()
            };

            // Verify that an unknown shipping record cannot be read
            await AssertNotFound(() => Client.GetAsync(shippingGetReq));
        }
    }
}
