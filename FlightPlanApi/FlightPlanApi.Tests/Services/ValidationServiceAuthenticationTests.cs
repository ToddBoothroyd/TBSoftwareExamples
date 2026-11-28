using FlightPlanApi.Services;
using System.Net.Http.Headers;
using System.Text;

namespace FlightPlanApi.Tests;

[TestClass]
public class ValidationServiceAuthenticationTests
{
    [TestMethod]
    public void AuthenticationHeader_ValidBasicHeader_ReturnsTrue()
    {
        var header = new AuthenticationHeaderValue("Basic", "YWRtaW46UEBzc3cwcmQ=");

        Assert.IsTrue(Validation.ValidateAuthenticationHeader(header));
    }

    [TestMethod]
    public void AuthenticationHeader_NonBasicHeader_ReturnsFalse()
    {
        var header = new AuthenticationHeaderValue("Bearer", "token");

        Assert.IsFalse(Validation.ValidateAuthenticationHeader(header));
    }

    [TestMethod]
    public void CredentialBytes_ValidCredentials_ReturnsTrue()
    {
        var credentialBytes = Encoding.UTF8.GetBytes("admin:P@ssw0rd");

        Assert.IsTrue(Validation.ValidateCredentialBytes(credentialBytes));
    }

    [TestMethod]
    public void Credentials_MissingColon_ReturnsFalse()
    {
        Assert.IsFalse(Validation.ValidateCredentials("adminP@ssw0rd"));
    }

    [TestMethod]
    public void Credentials_EmptyUsername_ReturnsFalse()
    {
        Assert.IsFalse(Validation.ValidateCredentials(":P@ssw0rd"));
    }

    [TestMethod]
    public void Credentials_EmptyPassword_ReturnsFalse()
    {
        Assert.IsFalse(Validation.ValidateCredentials("admin:"));
    }

    [TestMethod]
    public void CredentialBytes_InvalidUtf8_ReturnsFalse()
    {
        Assert.IsFalse(Validation.ValidateCredentialBytes(new byte[] { 0xC3, 0x28 }));
    }
}
