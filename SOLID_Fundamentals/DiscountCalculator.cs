//OCP



namespace SOLID_Fundamentals
{
    
    public interface IDiscountStrategy
    {
        decimal CalculateDiscount(decimal orderAmount);
    }

    public class RegularDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.05m;
    }

    public class PremiumDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.10m;
    }

    public class VIPDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.15m;
    }

    public class StudentDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.08m;
    }

    public class SeniorDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.07m;
    }

    public class NoDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => 0;
    }

    public interface IShippingStrategy
    {
        decimal CalculateShippingCost(decimal weight, string destination);
    }

    public class StandardShipping : IShippingStrategy
    {
        public decimal CalculateShippingCost(decimal weight, string destination) => 5.00m + (weight * 0.5m);
    }

    public class ExpressShipping : IShippingStrategy
    {
        public decimal CalculateShippingCost(decimal weight, string destination) => 15.00m + (weight * 1.0m);
    }

    public class OvernightShipping : IShippingStrategy
    {
        public decimal CalculateShippingCost(decimal weight, string destination) => 25.00m + (weight * 2.0m);
    }

    public class InternationalShipping : IShippingStrategy
    {
        public decimal CalculateShippingCost(decimal weight, string destination)
        {
            switch (destination)
            {
                case "USA": return 30.00m;
                case "Europe": return 35.00m;
                case "Asia": return 40.00m;
                default: return 50.00m;
            }
        }
    }

    public class DiscountStrategyFactory
    {
        public static IDiscountStrategy GetDiscountStrategy(string customerType)
        {
            return customerType switch
            {
                "Regular" => new RegularDiscount(),
                "Premium" => new PremiumDiscount(),
                "VIP" => new VIPDiscount(),
                "Student" => new StudentDiscount(),
                "Senior" => new SeniorDiscount(),
                _ => new NoDiscount()
            };
        }
    }

    public class ShippingStrategyFactory
    {
        public static IShippingStrategy GetShippingStrategy(string shippingMethod)
        {
            return shippingMethod switch
            {
                "Standard" => new StandardShipping(),
                "Express" => new ExpressShipping(),
                "Overnight" => new OvernightShipping(),
                "International" => new InternationalShipping(),
                _ => null
            };
        }
    }

    public class DiscountCalculator
    {
        public decimal CalculateDiscount(string customerType, decimal orderAmount)
        {
            var strategy = DiscountStrategyFactory.GetDiscountStrategy(customerType);
            return strategy.CalculateDiscount(orderAmount);
        }

        public decimal CalculateShippingCost(string shippingMethod, decimal weight, string destination)
        {
            var strategy = ShippingStrategyFactory.GetShippingStrategy(shippingMethod);
            return strategy?.CalculateShippingCost(weight, destination) ?? 0;
        }
    }
}