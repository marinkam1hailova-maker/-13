using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Models;

namespace WpfApp1.Interfaces
{
    public interface IMessages
    {
        void All(out List<Messages> Messages);
        void Save(bool Update = false);
        void Delete();
    }
}