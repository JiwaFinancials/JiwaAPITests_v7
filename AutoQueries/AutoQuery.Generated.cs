using JiwaFinancials.Jiwa.JiwaServiceModel.Tables;
using JiwaFinancials.Jiwa.JiwaServiceModel.Tables.Or;
using JiwaFinancials.Jiwa.JiwaServiceModel;
using NUnit.Framework;
using ServiceStack;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.AutoQueries
{
    public partial class AutoQuery
    {
        private async Task AssertQueryGet<TResult>(IReturn<QueryResponse<TResult>> request)
        {
            QueryResponse<TResult> res = await Client.GetAsync(request);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(res, Is.Not.Null);
            Assert.That(res.Results, Is.Not.Null);
        }













































































        #region "/Queries/PI_Main"
        [Test]
        public async Task PI_Main_GET()
        {
            // Retrieve PI_Main records
            await AssertQueryGet(new PI_MainQuery());
        }
        #endregion

        #region "/Queries/PluginExceptions"
        [Test]
        public async Task PluginExceptions_GET()
        {
            // Retrieve PluginExceptions records
            await AssertQueryGet(new PluginExceptionQuery());
        }
        #endregion

        #region "/Queries/PO_Main"
        [Test]
        public async Task PO_Main_GET()
        {
            // Retrieve PO_Main records
            await AssertQueryGet(new PO_MainQuery());
        }
        #endregion


        #region "/Queries/QO_Main"
        [Test]
        public async Task QO_Main_GET()
        {
            // Retrieve QO_Main records
            await AssertQueryGet(new QO_MainQuery());
        }
        #endregion


        #region "/Queries/SalesOrderList"
        [Test]
        public async Task SalesOrderList_GET()
        {
            // Retrieve SalesOrderList records
            await AssertQueryGet(new v_Jiwa_SalesOrder_ListQuery());
        }
        #endregion

        #region "/Queries/SalesQuoteList"
        [Test]
        public async Task SalesQuoteList_GET()
        {
            // Retrieve SalesQuoteList records
            await AssertQueryGet(new v_Jiwa_SalesQuote_ListQuery());
        }
        #endregion




        #region "/Queries/SH_BookInMain"
        [Test]
        public async Task SH_BookInMain_GET()
        {
            // Retrieve SH_BookInMain records
            await AssertQueryGet(new SH_BookInMainQuery());
        }
        #endregion


        #region "/Queries/SO_Main"
        [Test]
        public async Task SO_Main_GET()
        {
            // Retrieve SO_Main records
            await AssertQueryGet(new SO_MainQuery());
        }
        #endregion



        #region "/Queries/StartupLog"
        [Test]
        public async Task StartupLog_GET()
        {
            // Retrieve StartupLog records
            await AssertQueryGet(new StartupLogEntryQuery());
        }
        #endregion

        #region "/Queries/SY_Branch"
        [Test]
        public async Task SY_Branch_GET()
        {
            // Retrieve SY_Branch records
            await AssertQueryGet(new SY_BranchQuery());
        }
        #endregion


        #region "/Queries/SY_Plugin"
        [Test]
        public async Task SY_Plugin_GET()
        {
            // Retrieve SY_Plugin records
            await AssertQueryGet(new SY_PluginQuery());
        }
        #endregion

        #region "/Queries/SY_Report"
        [Test]
        public async Task SY_Report_GET()
        {
            // Retrieve SY_Report records
            await AssertQueryGet(new SY_ReportQuery());
        }
        #endregion

        #region "/Queries/SY_ReportSection"
        [Test]
        public async Task SY_ReportSection_GET()
        {
            // Retrieve SY_ReportSection records
            await AssertQueryGet(new SY_ReportSectionQuery());
        }
        #endregion

        #region "/Queries/SY_SysValues"
        [Test]
        public async Task SY_SysValues_GET()
        {
            // Retrieve SY_SysValues records
            await AssertQueryGet(new SY_SysValuesQuery());
        }
        #endregion



        #region "/Queries/SY_WebhookSubscriber"
        [Test]
        public async Task SY_WebhookSubscriber_GET()
        {
            // Retrieve SY_WebhookSubscriber records
            await AssertQueryGet(new SY_WebhookSubscriberQuery());
        }
        #endregion







        #region "/Queries/TX_Main"
        [Test]
        public async Task TX_Main_GET()
        {
            // Retrieve TX_Main records
            await AssertQueryGet(new TX_MainQuery());
        }
        #endregion







        #region "/Queries/WH_Transfer"
        [Test]
        public async Task WH_Transfer_GET()
        {
            // Retrieve WH_Transfer records
            await AssertQueryGet(new WH_TransferQuery());
        }
        #endregion




    }
}
