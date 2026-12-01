using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;
using System.IO;

namespace UP._01._01.A
{
    public partial class Product
    {
        private string _coverPathImg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", "picture.png");
        public string CoverPathImg
        {
            get
            {
                var covPath = CoverPath == null ? _coverPathImg : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", CoverPath);

                return File.Exists(covPath) ? covPath : _coverPathImg;
            }
            set
            {
                _coverPathImg = value;
            }
        }

        public bool IsDiscountBig => QuantityStocke > 0 && Discount > 15;

        private bool _isActive = true;
        public bool IsActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
            }
        }
        public bool IsProd => QuantityStocke > 0;
        private decimal _totalPrice;

        public decimal totalPrice
        {
            get
            {
                if (IsDiscount)
                {
                    _totalPrice = Price - (Price * Discount / 100);
                }
                return _totalPrice;
            }
            set
            {
                _totalPrice = value;
            }
        }

        public string CategoryNameAndName => $"{ProductCategory?.Name}  |  {Name}";
        public bool IsDiscount => IsProd && Discount > 0;
    }

}
