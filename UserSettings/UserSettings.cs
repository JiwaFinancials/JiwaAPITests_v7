using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.Tables;
using NUnit.Framework;
using ServiceStack;
using System.Threading.Tasks;

namespace JiwaAPITests_v7.UserSettings
{
    public class UserSettings : JiwaAPITest_v7
    {
        [Test]
        public async Task UserSettings_GET_POST()
        {
            // Read user settings.
            QueryResponse<SY_UserProfile> userSettingsGetRes = await Client.GetAsync(new UserSettingsGETManyRequest());
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(userSettingsGetRes, Is.Not.Null);
            Assert.That(userSettingsGetRes.Results, Is.Not.Null);

            // Create a unique user setting.
            UserSettingPOSTRequest userSettingPostReq = new UserSettingPOSTRequest()
            {
                Section = "API Tests " + RandomString(8),
                IDKey = "UserSetting-" + RandomString(8),
                Contents = "Created " + RandomString(8)
            };
            await Client.PostAsync(userSettingPostReq);
            Assert.That(LastHttpStatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
        }
    }
}
