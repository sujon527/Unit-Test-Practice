using DevCode;
using Xunit;

namespace DevCode.Tests;

public class ParkingLotTests
{
    [Fact]
    public void Constructor_ValidTotalSpots_ShouldSetTotalSpots()
    {
        // Arrange
        int totalSpots = 10;

        // Act
        var parkingLot = new ParkingLot(totalSpots);

        // Assert
        Assert.Equal(totalSpots, parkingLot.TotalSpots);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_InvalidTotalSpots_ShouldThrowArgumentException(int totalSpots)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new ParkingLot(totalSpots));
    }

    [Fact]
    public void ParkVehicle_AvailableSpots_ShouldIncreaseOccupiedSpots()
    {
        // Arrange
        var parkingLot = new ParkingLot(5);

        // Act
        parkingLot.ParkVehicle();

        // Assert
        Assert.Equal(1, parkingLot.OccupiedSpots);
    }

    [Fact]
    public void ParkVehicle_FullLot_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var parkingLot = new ParkingLot(1);
        parkingLot.ParkVehicle();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => parkingLot.ParkVehicle());
    }

    [Fact]
    public void RemoveVehicle_OccupiedSpots_ShouldDecreaseOccupiedSpots()
    {
        // Arrange
        var parkingLot = new ParkingLot(5);
        parkingLot.ParkVehicle();

        // Act
        parkingLot.RemoveVehicle();

        // Assert
        Assert.Equal(0, parkingLot.OccupiedSpots);
    }

    [Fact]
    public void RemoveVehicle_EmptyLot_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var parkingLot = new ParkingLot(5);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => parkingLot.RemoveVehicle());
    }

    [Fact]
    public void AvailableSpots_ShouldReflectCurrentState()
    {
        // Arrange
        var parkingLot = new ParkingLot(10);

        // Act
        parkingLot.ParkVehicle();
        parkingLot.ParkVehicle();

        // Assert
        Assert.Equal(8, parkingLot.AvailableSpots);
    }
}
