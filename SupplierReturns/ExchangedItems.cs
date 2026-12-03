using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;
using SupplierReturnCodeDto = JiwaFinancials.Jiwa.JiwaServiceModel.SupplierReturns.ReturnCode;

namespace JiwaAPITests_v7.SupplierReturns
{
    public class ExchangedItems : SupplierReturnTestBase
    {
        [Test]
        public async Task SupplierReturnCreditExchangedItem_CRUD()
        {
            string creditID = await CreateCreditAsync();
            string inventoryID = null;
            string lineID = null;
            string exchangedItemID = null;
            bool exchangedItemDeleted = false;

            try
            {
                // Create inventory for the supplier return Exchange line and exchanged item
                InventoryPOSTRequest itemCreateReq = new InventoryPOSTRequest
                {
                    PartNo = RandomString(8),
                    Description = "Supplier Return Exchanged Item",
                    DefaultPrice = 25.50M
                };
                InventoryItem itemCreateRes = await Client.PostAsync(itemCreateReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
                Assert.That(itemCreateRes.InventoryID, Is.Not.Null.And.Not.Empty);
                inventoryID = itemCreateRes.InventoryID;

                // Add an Exchange line to the supplier return credit
                SupplierReturnCreditLinePOSTRequest lineCreateReq = new SupplierReturnCreditLinePOSTRequest
                {
                    CreditID = creditID,
                    InventoryID = inventoryID,
                    ReturnCode = new SupplierReturnCodeDto
                    {
                        Code = "EX",
                        Description = "Exchange",
                        ReturnType = SupplierReturnCodeDto.ReturnTypes.Exchange
                    },
                    Remark = "Supplier Return Exchange Line " + RandomString(6)
                };
                var lineCreateRes = await Client.PostAsync(lineCreateReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
                Assert.That(lineCreateRes.RecID, Is.Not.Null.And.Not.Empty);
                Assert.That(lineCreateRes.ReturnCode.Code, Is.EqualTo("EX"));
                lineID = lineCreateRes.RecID;

                // Append an exchanged item to the Exchange line
                SupplierReturnCreditExchangedItemPOSTRequest exchangedItemCreateReq = new SupplierReturnCreditExchangedItemPOSTRequest
                {
                    CreditID = creditID,
                    InventoryID = inventoryID,
                    SupplierReturnCreditLineID = lineID,
                    Quantity = 1,
                    Remark = "Supplier Return Exchanged Item " + RandomString(6)
                };
                var exchangedItemCreateRes = await Client.PostAsync(exchangedItemCreateReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
                Assert.That(exchangedItemCreateRes.RecID, Is.Not.Null.And.Not.Empty);
                Assert.That(exchangedItemCreateRes.InventoryID, Is.EqualTo(inventoryID));
                Assert.That(exchangedItemCreateRes.SupplierReturnCreditLineID, Is.EqualTo(lineID));
                Assert.That(exchangedItemCreateRes.Quantity, Is.EqualTo(exchangedItemCreateReq.Quantity));
                Assert.That(exchangedItemCreateRes.Remark, Is.EqualTo(exchangedItemCreateReq.Remark));
                exchangedItemID = exchangedItemCreateRes.RecID;

                // Read all supplier return exchanged items and ensure the new item is present
                SupplierReturnCreditExchangedItemsGETManyRequest exchangedItemsGetManyReq = new SupplierReturnCreditExchangedItemsGETManyRequest
                {
                    CreditID = creditID
                };
                var exchangedItemsGetManyRes = await Client.GetAsync(exchangedItemsGetManyReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(exchangedItemsGetManyRes.Any(x => x.RecID == exchangedItemID), Is.True);

                // Read the created supplier return exchanged item
                SupplierReturnCreditExchangedItemGETRequest exchangedItemGetReq = new SupplierReturnCreditExchangedItemGETRequest
                {
                    CreditID = creditID,
                    SupplierReturnCreditExchangedItemID = exchangedItemID
                };
                var exchangedItemGetRes = await Client.GetAsync(exchangedItemGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(exchangedItemGetRes.RecID, Is.EqualTo(exchangedItemID));
                Assert.That(exchangedItemGetRes.InventoryID, Is.EqualTo(inventoryID));
                Assert.That(exchangedItemGetRes.SupplierReturnCreditLineID, Is.EqualTo(lineID));
                Assert.That(exchangedItemGetRes.Quantity, Is.EqualTo(exchangedItemCreateReq.Quantity));
                Assert.That(exchangedItemGetRes.Remark, Is.EqualTo(exchangedItemCreateReq.Remark));

                // Update the exchanged item with PATCH
                SupplierReturnCreditExchangedItemPATCHRequest exchangedItemPatchReq = new SupplierReturnCreditExchangedItemPATCHRequest
                {
                    CreditID = creditID,
                    SupplierReturnCreditExchangedItemID = exchangedItemID,
                    Remark = "Updated Supplier Return Exchanged Item " + RandomString(6)
                };
                var exchangedItemPatchRes = await Client.PatchAsync(exchangedItemPatchReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(exchangedItemPatchRes.RecID, Is.EqualTo(exchangedItemID));
                Assert.That(exchangedItemPatchRes.Remark, Is.EqualTo(exchangedItemPatchReq.Remark));

                // Verify the PATCH update
                exchangedItemGetRes = await Client.GetAsync(exchangedItemGetReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(exchangedItemGetRes.Remark, Is.EqualTo(exchangedItemPatchReq.Remark));

                // Remove the supplier return exchanged item
                await Client.DeleteAsync(new SupplierReturnCreditExchangedItemDELETERequest
                {
                    CreditID = creditID,
                    SupplierReturnCreditExchangedItemID = exchangedItemID
                });
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
                exchangedItemDeleted = true;

                // Verify the deleted exchanged item is not available by ID or in the collection
                await AssertNotFound(() => Client.GetAsync(exchangedItemGetReq));
                exchangedItemsGetManyRes = await Client.GetAsync(exchangedItemsGetManyReq);
                Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
                Assert.That(exchangedItemsGetManyRes.Any(x => x.RecID == exchangedItemID), Is.False);
            }
            finally
            {
                if (!exchangedItemDeleted && !string.IsNullOrEmpty(exchangedItemID))
                {
                    await Client.DeleteAsync(new SupplierReturnCreditExchangedItemDELETERequest
                    {
                        CreditID = creditID,
                        SupplierReturnCreditExchangedItemID = exchangedItemID
                    });
                }

                if (!string.IsNullOrEmpty(lineID))
                {
                    await Client.DeleteAsync(new SupplierReturnCreditLineDELETERequest
                    {
                        CreditID = creditID,
                        SupplierReturnCreditLineID = lineID
                    });
                }

                if (!string.IsNullOrEmpty(inventoryID))
                {
                    await Client.DeleteAsync(new InventoryDELETERequest { InventoryID = inventoryID });
                }
            }
        }
    }
}
