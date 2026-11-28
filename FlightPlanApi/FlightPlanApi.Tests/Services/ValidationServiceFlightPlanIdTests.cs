using FlightPlanApi.Services;

namespace FlightPlanApi.Tests;

[TestClass]
public class ValidationServiceFlightPlanIdTests
{
    private string validFlightPlanId = "13a2f624684e4c98aac25963596d542b";
    private string invalidFlightPlanIdHasCap = "13a2F624684e4c98aac25963596d542b";
    private string invalidFlightPlanIdHasBracket = "13a2<624684e4c98aac25963596d542b";
    private string invalidFlightPlanIdNoNumbers = "abcdefghijklmnopqrstuvwxyzabcdef";
    private string invalidFlightPlanIdNoLetters = "12345678901234567890123456789012";
    private string invalidFlightPlanIdHasPoundSign = "13a2#624684e4c98aac25963596d542b";


    [TestMethod]
    public void FlightPlanID_ValidValue_ReturnTrue()
    {
        Assert.IsTrue(Validation.ValidateFlightPlanId(validFlightPlanId));
    }

    [TestMethod]
    public void FlightPlanID_EmptyValue_ReturnFalse()
    {
        Assert.IsFalse(Validation.ValidateFlightPlanId(""));
    }

    [TestMethod]
    public void FlightPlanID_NullValue_ReturnFalse()
    {
        string? nada = null;
        Assert.IsFalse(Validation.ValidateFlightPlanId(nada!));
    }

    [TestMethod]
    public void FlightPlanID_EmptySpaceValue_ReturnFalse()
    {
        Assert.IsFalse(Validation.ValidateFlightPlanId(" "));
    }

    [TestMethod]
    public void FlightPlanID_LengthLessThan32_ReturnFalse()
    {
        string value = "I am not 32 characters long";
        Assert.IsFalse(Validation.ValidateFlightPlanId(value));
    }

    [TestMethod]
    public void FlightPlanID_LengthMoreThan32_ReturnFalse()
    {
        string value = "I am most certainly longer than 32 characters";
        Assert.IsFalse(Validation.ValidateFlightPlanId(value));
    }


    [TestMethod]
    public void FlightPlanID_LengthIs32_ReturnTrue()
    {
        string value = "iramr32rcharactersrlongrforrsure";
        Assert.IsTrue(Validation.ValidateFlightPlanId(value));
    }

    [TestMethod]
    public void FlightPlanID_ContainsSpace_ReturnFalse()
    {
        string value = "I am 32 characters long for sure";
        Assert.IsFalse(Validation.ValidateFlightPlanId(value));
    }

    [TestMethod]
    public void FlightPlanID_ContainsCapitalLetter_ReturnFalse()
    {
        Assert.IsFalse(Validation.ValidateFlightPlanId(invalidFlightPlanIdHasCap));
    }

    [TestMethod]
    public void FlightPlanID_ContainsPoundSign_ReturnFalse()
    {
        Assert.IsFalse(Validation.ValidateFlightPlanId(invalidFlightPlanIdHasPoundSign));
    }

    [TestMethod]
    public void FlightPlanID_ContainsBracket_ReturnFalse()
    {
        Assert.IsFalse(Validation.ValidateFlightPlanId(invalidFlightPlanIdHasBracket));
    }

    [TestMethod]
    public void FlightPlanID_ContainsNoNumbers_ReturnFalse()
    {
        Assert.IsFalse(Validation.ValidateFlightPlanId(invalidFlightPlanIdNoNumbers));
    }

    [TestMethod]
    public void FlightPlanID_ContainsNoLetters_ReturnFalse()
    {
        Assert.IsFalse(Validation.ValidateFlightPlanId(invalidFlightPlanIdNoLetters));
    }

    
}
