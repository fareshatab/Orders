using System;
using System.Collections.Generic;
using System.Text;

namespace Orders.Core.Options
{
    public class JwtOptions
    {
        public string Issuer { get; set; }
        public string SigningKey { get; set; }
    }
}
