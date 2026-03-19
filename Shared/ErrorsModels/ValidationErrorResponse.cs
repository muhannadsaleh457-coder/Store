using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Shared.ErrorsModels
{
    public class ValidationErrorResponse
    {
        public int statusCode { get; set; } = 400;
        public IEnumerable<validationErros> Errors { get; set; }
    }

    public class validationErros
    {
        public string field { get; set; }
        public IEnumerable<string> errors { get; set; }
    }
}
