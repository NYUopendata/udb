using System.Numerics;
namespace IPWeb.Ulist.Domain.ExpertiseReview;

public sealed record ReviewTokenUsage(long Input, long CachedInput, long CacheWrite30m, long CacheWrite12h, long Output);
public sealed record ReviewTokenRates(decimal Input, decimal CachedInput, decimal CacheWrite30m, decimal CacheWrite12h, decimal Output);
public static class ReviewCostRules
{
    public static decimal Calculate(ReviewTokenUsage usage,ReviewTokenRates rates)
    {
        var discounted=(BigInteger)usage.CachedInput+usage.CacheWrite30m+usage.CacheWrite12h;
        if(usage.Input<0||usage.CachedInput<0||usage.CacheWrite30m<0||usage.CacheWrite12h<0||usage.Output<0||discounted>usage.Input)
            throw new ArgumentException("UsageInvalid");
        var prices=new[]{rates.Input,rates.CachedInput,rates.CacheWrite30m,rates.CacheWrite12h,rates.Output};
        if(prices.Any(x=>x<0))throw new ArgumentException("PriceInvalid");
        // Integer arithmetic preserves all decimal digits before checking SQL decimal(20,8).
        static BigInteger Units(decimal value)
        {
            var bits=decimal.GetBits(value);var scale=(bits[3]>>16)&0xff;
            var mantissa=(BigInteger)(uint)bits[0]+((BigInteger)(uint)bits[1]<<32)+((BigInteger)(uint)bits[2]<<64);
            return mantissa*BigInteger.Pow(10,28-scale);
        }
        var tokens=new[]{(BigInteger)usage.Input-discounted,usage.CachedInput,usage.CacheWrite30m,usage.CacheWrite12h,usage.Output};
        var sum=BigInteger.Zero;for(var i=0;i<tokens.Length;i++)sum+=tokens[i]*Units(prices[i]);
        var scaled=BigInteger.DivRem(sum,BigInteger.Pow(10,26),out var remainder);
        if(remainder!=0||scaled>BigInteger.Pow(10,20)-1)throw new ArgumentException("CostNotRepresentable");
        return (decimal)scaled/100000000m;
    }
}
