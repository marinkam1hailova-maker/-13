using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Models;

namespace WpfApp.Interfaces
{
    public interface IUsers
    {
        void All(out List<Users> Users);
    }
}