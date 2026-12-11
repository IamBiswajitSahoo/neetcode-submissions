public class Solution {
    public int MaxProfit(int[] prices) {
        // Pattern: Same Direction Two Pointers + Maxing profit + Minimize Price
        // Goal is to find max profit

        int minPrice = prices[0];
        int bestProfit = -1;

        foreach (int price in prices)
        {
            bestProfit = Math.Max(bestProfit, price - minPrice);
            minPrice = Math.Min(price, minPrice);
        }

        return bestProfit;
    }
}
