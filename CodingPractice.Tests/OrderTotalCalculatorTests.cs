using CodingPractice.Core.Objects;
using CodingPractice.Core.Problems;
namespace CodingPractice.Tests;

public class OrderTotalCalculatorTests
{
    private readonly OrderTotalCalculator _calculator = new();

    [Fact]
    public void CalculateOrderTotal_EmptyOrder_ReturnsZero()
    {
        var items = new List<OrderItem>();

        var total = _calculator.CalculateOrderTotal(items);

        Assert.Equal(0m, total);
    }

    [Fact]
    public void CalculateOrderTotal_NoDiscount_AppliesTaxOnly()
    {
        var items = new List<OrderItem>
        {
            new OrderItem { Name = "Book", UnitPrice = 20m, Quantity = 2 } // subtotal = 40
        };

        // 40 + 8% tax = 43.20
        var total = _calculator.CalculateOrderTotal(items);

        Assert.Equal(43.20m, total);
    }

    [Fact]
    public void CalculateOrderTotal_DiscountApplied_WhenSubtotalIs100()
    {
        var items = new List<OrderItem>
        {
            new OrderItem { Name = "Shoes", UnitPrice = 50m, Quantity = 2 } // subtotal = 100
        };

        // 100 - 10% = 90
        // 90 + 8% tax = 97.20
        var total = _calculator.CalculateOrderTotal(items);

        Assert.Equal(97.20m, total);
    }

    [Fact]
    public void CalculateOrderTotal_MultipleItems_CalculatesCorrectly()
    {
        var items = new List<OrderItem>
        {
            new OrderItem { Name = "Pen", UnitPrice = 2.50m, Quantity = 4 },  // 10
            new OrderItem { Name = "Notebook", UnitPrice = 15m, Quantity = 3 } // 45
        };

        // subtotal = 55
        // tax = 4.40
        var total = _calculator.CalculateOrderTotal(items);

        Assert.Equal(59.40m, total);
    }

    [Fact]
    public void CalculateOrderTotal_RoundsToTwoDecimalPlaces()
    {
        var items = new List<OrderItem>
        {
            new OrderItem { Name = "Item", UnitPrice = 33.333m, Quantity = 3 }
        };

        var total = _calculator.CalculateOrderTotal(items);

        Assert.Equal(decimal.Round(total, 2), total);
    }
}

