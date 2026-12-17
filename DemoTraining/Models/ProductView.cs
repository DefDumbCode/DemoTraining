using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Linq;

namespace DemoTraining
{
    public partial class Products_
    {
        public string PicturePath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Photo))
                {
                    return $"{System.AppDomain.CurrentDomain.BaseDirectory}/Images/picture.png";
                }
                return System.AppDomain.CurrentDomain.BaseDirectory + "/Images/" + Photo;
            }
        }

        public string Title
        {
            get
            {
                string title = Categories_.CategoryName;
                return title;
            }
        }

        public bool HasDiscount { get { return Discount > 0; } }

        public bool HasBigDiscount { get { return Discount > 15; } }

        public double FinalPrice { get { return Price * (1 - Discount / 100); } }

        public bool IsInStock { get
            {
                return AmountInStock > 0;
            } 
        }

        public int AmountInStock { get 
            {
                return ProductSizes_.Sum(ps => ps.StockQuantity);
                
            } 
        }
    }
}
