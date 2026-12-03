using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Tables;
using NUnit.Framework;
using ServiceStack;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Reports
{
    public class PDF : JiwaAPITest_v7
    {
        [Test]
        public async Task ReportPDFDownload_GET()
        {
            // Read an enabled report to obtain a valid ReportID.
            QueryResponse<SY_Report> reportsGetRes = await Client.GetAsync(new SY_ReportQuery()
            {
                IsEnabled = true,
                Take = 10,
                OrderBy = "Title"
            });
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(reportsGetRes.Results, Is.Not.Null.And.Not.Empty);

            SY_Report report = reportsGetRes.Results.First();

            // Download the report as a PDF.
            byte[] pdf = await Client.GetAsync<byte[]>($"/Reports/{report.RecID}/PDF/Download");
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(pdf, Is.Not.Null.And.Not.Empty);
            Assert.That(Encoding.ASCII.GetString(pdf, 0, System.Math.Min(pdf.Length, 5)), Is.EqualTo("%PDF-"));
        }
    }
}
