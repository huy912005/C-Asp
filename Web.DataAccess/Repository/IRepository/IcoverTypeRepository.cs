using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Models;

namespace Web.DataAccess.Repository.IRepository
{
    public interface IcoverTypeRepository :IRepository<CoverType>
    {
        void update(CoverType coverType);
    }
}
