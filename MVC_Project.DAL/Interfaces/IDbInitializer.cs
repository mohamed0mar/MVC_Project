using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Project.DAL.Interfaces
{
    public interface IDbInitializer
    {
        void Initialize();
        void SeedData();
    }
}
