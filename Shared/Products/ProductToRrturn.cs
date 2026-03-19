using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Shared.Products
{
    public class ProductPramatar
    {
        public int? typeId { get; set; }
        public int? brandId { get; set; }
        public string? sort { get; set; }
        public string? search { get; set; }
        public int? Pagelimit { get; set; } =4 ;
        public int? pageIndex { get; set; } = 1;
    }
}
