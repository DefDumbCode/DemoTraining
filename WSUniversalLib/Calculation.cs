using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSUniversalLib
{
    public abstract class Calculation
    {
        private static Dictionary<int, double> CategoriesMultipliers = new Dictionary<int, double>() 
        {
            {1, 2.3 },
            {2, 4.5 }
        };

        private static Dictionary<int, double> SupplierLoses = new Dictionary<int, double>()
        {
            {1, 0.001 },
            {2, 0.005 }
        };

        public static int GetQuantityForOrder(int categoryId, int supplierId, int count, double price, double discount)
        {
            double totalPrice = (double)count * (price * (1 - discount)) * CategoriesMultipliers[categoryId];
            totalPrice = totalPrice / (1 - SupplierLoses[supplierId]);
            return (int)Math.Ceiling(totalPrice);
        }
    }
}
