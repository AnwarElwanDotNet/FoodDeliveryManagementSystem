using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbRefreshTokens : BaseTable
    {
        public string Token { get; set; }

        public string UserId { get; set; }

        public DateTime Expires { get; set; }
    }
}
