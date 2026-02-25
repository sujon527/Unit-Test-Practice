using DevCode;
using Xunit;

namespace DevCode.Tests;

public class BankAccountTests
{
    [Fact]
    public void Balance_Initially_ShouldBeZero()
    {
        // Arrange
        var account = new BankAccount();

        // Act
        var balance = account.Balance;

        // Assert
        Assert.Equal(0, balance);
    }

    [Fact]
    public void Deposit_ValidAmount_ShouldIncreaseBalance()
    {
        // Arrange
        var account = new BankAccount();
        var depositAmount = 100m;

        // Act
        account.Deposit(depositAmount);

        // Assert
        Assert.Equal(depositAmount, account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Deposit_InvalidAmount_ShouldThrowArgumentException(decimal amount)
    {
        // Arrange
        var account = new BankAccount();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => account.Deposit(amount));
        Assert.Equal("Amount must be greater than zero.", exception.Message);
    }

    [Fact]
    public void Withdraw_ValidAmount_ShouldDecreaseBalance()
    {
        // Arrange
        var account = new BankAccount();
        account.Deposit(200m);
        var withdrawAmount = 50m;

        // Act
        account.Withdraw(withdrawAmount);

        // Assert
        Assert.Equal(150m, account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void Withdraw_InvalidAmount_ShouldThrowArgumentException(decimal amount)
    {
        // Arrange
        var account = new BankAccount();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => account.Withdraw(amount));
        Assert.Equal("Amount must be greater than zero.", exception.Message);
    }

    [Fact]
    public void Withdraw_MoreThanBalance_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var account = new BankAccount();
        account.Deposit(100m);
        var withdrawAmount = 150m;

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => account.Withdraw(withdrawAmount));
        Assert.Equal("Insufficient balance.", exception.Message);
    }
}
