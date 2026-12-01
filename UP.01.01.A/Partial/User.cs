using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP._01._01.A
{
    public partial class User
    {
        public bool IsAdmin => RoleID == 3;
        public bool IsManager => RoleID == 2;

        public string FIO => $"{Famil} {Name} {Otchestvo}";
    }
}
