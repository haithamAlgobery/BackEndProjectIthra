using Domain.Models;
using Infrastructure.FolderRepository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderUnitOfWork
{
    public interface IUnitOfWork
    {
        public IRepositoryCategory Category { get; }
        public IRepositoryTypeConetnt TypeConetnt { get; }
        public IRepositoryContent Content { get; }
        public IRepositoryTags Tags { get; }

        public IRepositoryResource Resource { get; }
        public IRepositoryFile File { get; }
        public IRepositoryComment Comment { get; }

        public IRepositoryReaction Reaction { get; }

        public IRepositoryFavorite Favorite { get; }
       public IRepositoryView View { get; }
        public IRepositoryDataBasic DataBasic { get;  }
        public IRepositoryFileDownload FileDownload { get; }

        public IRepositoryReportType ReportType { get; }
        public IRepositoryReport Report { get; }

        public void Save();
    }
}
