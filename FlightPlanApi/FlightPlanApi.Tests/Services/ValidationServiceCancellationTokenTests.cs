namespace FlightPlanApi.Tests;

using FlightPlanApi.Services;

[TestClass]
public class ValidationServiceCancellationTokenTests
{
    [TestMethod]
    public void CancellationToken_IsValid_ReturnsTrue()
    {
        using var cts = new CancellationTokenSource();
        CancellationToken token = cts.Token;

        bool result = Validation.ValidateCancellationToken(token);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void CancellationToken_IsValidThreeSeconds_ReturnsTrue()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        CancellationToken token = cts.Token;

        bool result = Validation.ValidateCancellationToken(token);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void CancellationToken_IsCancelled_ReturnsFalse()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(33));
        CancellationToken token = cts.Token;
        cts.Cancel();

        bool result = Validation.ValidateCancellationToken(token);


        Assert.IsFalse(result);
    }
}
