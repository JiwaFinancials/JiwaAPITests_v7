using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Bills;
using JiwaFinancials.Jiwa.JiwaServiceModel.Inventory;
using System.Collections.Generic;
using System.Threading.Tasks;
using BillDto = JiwaFinancials.Jiwa.JiwaServiceModel.Bills.Bill;
using BillInputDto = JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillInput;
using BillOutputDto = JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillOutput;
using BillStageDto = JiwaFinancials.Jiwa.JiwaServiceModel.Bills.BillStage;

namespace JiwaAPITests_v7.Bills
{
    public class BillTestBase : JiwaAPITest_v7
    {
        protected async Task<BillDto> CreateBillWithCustomFieldResourcesAsync()
        {
            InventoryItem outputItem = await CreateInventoryItemAsync("Bill custom field output");
            InventoryItem inputItem = await CreateInventoryItemAsync("Bill custom field input");

            BillPOSTRequest billCreateReq = new BillPOSTRequest()
            {
                Stages = new List<BillStageDto>()
                {
                    new BillStageDto()
                    {
                        Name = "Bill custom field stage " + RandomString(6),
                        Inputs = new List<BillInputDto>()
                        {
                            new BillInputDto()
                            {
                                PartNo = inputItem.PartNo,
                                Quantity = 1,
                                IsRatio = true
                            }
                        }
                    }
                },
                Outputs = new List<BillOutputDto>()
                {
                    new BillOutputDto()
                    {
                        PartNo = outputItem.PartNo,
                        Quantity = 1,
                        IsRatio = true
                    }
                }
            };

            BillDto bill = await Client.PostAsync(billCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(bill.BillID, Is.Not.Null);
            Assert.That(bill.Stages[0].StageID, Is.Not.Null);
            Assert.That(bill.Stages[0].Inputs[0].InputID, Is.Not.Null);
            Assert.That(bill.Outputs[0].OutputID, Is.Not.Null);
            return bill;
        }

        protected async Task<InventoryItem> CreateInventoryItemAsync(string description)
        {
            InventoryPOSTRequest itemCreateReq = new InventoryPOSTRequest()
            {
                PartNo = RandomString(5),
                Description = description,
                DefaultPrice = 10M
            };

            InventoryItem item = await Client.PostAsync(itemCreateReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(item.InventoryID, Is.Not.Null);
            Assert.That(item.PartNo, Is.EqualTo(itemCreateReq.PartNo));
            return item;
        }

        protected async Task DeleteBillAsync(string billId)
        {
            await Client.DeleteAsync(new BillDELETERequest() { BillID = billId });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.NoContent));
        }
    }
}
