using Domain.Models;
using Infrastructure.Data;
using Infrastructure.FolderRepository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class RepositoryDataBasic : Repository<DataInfo>, IRepositoryDataBasic
    {
        public RepositoryDataBasic(MyAppDBContext myAppDB) : base(myAppDB)
        {
            _myAppDB = myAppDB;
        }

        public MyAppDBContext _myAppDB { get; }
    }
}
