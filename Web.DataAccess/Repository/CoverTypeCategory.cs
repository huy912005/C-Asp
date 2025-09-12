using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.DataAccess.Repository.IRepository;
using Web.Models;
using Wev.Data;

namespace Web.DataAccess.Repository
{
    public class CoverTypeCategory : Repository<CoverType>, IcoverTypeRepository
    {
        public readonly ApplicationDbContext _db;
        public CoverTypeCategory(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void update(CoverType coverType)
        {
            _db.CoverTypes.Update(coverType);
        }
    }
}
