using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Web.DataAccess.Repository.IRepository
{
    public interface IProductRepository : IRepository<Web.Models.Product>
    {
        void Update(Web.Models.Product obj);
    }
}
