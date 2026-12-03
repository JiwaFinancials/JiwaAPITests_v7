using JiwaFinancials.Jiwa.JiwaServiceModel.Tables;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.Staff
{
    public class Current : JiwaAPITest_v7
    {
        [Test]
        public async Task StaffCurrent_GET()
        {
            // Read the current staff member.
            HR_Staff currentStaff = await Client.GetAsync<HR_Staff>("/Staff/Current");
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(currentStaff, Is.Not.Null);
            Assert.That(currentStaff.StaffID, Is.Not.Null.And.Not.Empty);
            Assert.That(currentStaff.Username, Is.Not.Null.And.Not.Empty);
        }

        [Test]
        public async Task StaffCurrentList_GET()
        {
            // Read the current staff list.
            List<HR_Staff> currentStaffList = await Client.GetAsync<List<HR_Staff>>("/Staff/Current/List");
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(currentStaffList, Is.Not.Null.And.Not.Empty);
            Assert.That(currentStaffList[0].StaffID, Is.Not.Null.And.Not.Empty);
        }
    }
}
