using System.Globalization;

namespace RestaurangLunaMvc.ViewModel.Menu
{
    public static class MenuFormat
    {
        private static readonly CultureInfo Swedish = CultureInfo.GetCultureInfo("sv-SE");

        /// <summary>Formats a price the Swedish way, e.g. "1 245 kr" or "89,50 kr".</summary>
        public static string Price(double price)
        {
            var format = price % 1 == 0 ? "N0" : "N2";
            return $"{price.ToString(format, Swedish)} kr";
        }
    }
}
