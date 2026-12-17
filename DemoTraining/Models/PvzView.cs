using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DemoTraining
{
    public partial class PVZs_
    {
        public string FullAddress
        {
            get
            {
                return $"{Address}, {MailIndex}";
            }
        }
    }
}
