using System.Diagnostics;

namespace BicycleDrive
{
    /// <summary>
    /// Дополнительные вычисляемые свойства товара (частичный класс
    /// поверх сгенерированного EDMX).
    /// </summary>
    public partial class Product
    {
        /// <summary>
        /// Итоговая цена с учётом действующей скидки.
        /// </summary>
        public decimal FinalPrice
        {
            get { return Price * (100 - DiscountPercent) / 100m; }
        }

        /// <summary>
        /// Признак того, что на товар действует скидка.
        /// </summary>
        public bool HasDiscount
        {
            get { return DiscountPercent > 0; }
        }

        /// <summary>
        /// Признак отсутствия товара на складе.
        /// </summary>
        public bool IsOutOfStock
        {
            get { return QuantityInStock == 0; }
        }
    }
}