using Domain.Models;
using Infrastructure.Data;
using Infrastructure.FolderRepository.IRepository;
using Infrastructure.FolderRepository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderUnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        public MyAppDBContext MyAppDBContext { get; }

        private IRepositoryCategory _category;
        private IRepositoryTypeConetnt _typeContent;
        private IRepositoryContent _content;
        private IRepositoryTags _tags;
        private IRepositoryResource _resource;
        private IRepositoryFile _file;
        private IRepositoryComment _comment;
        private IRepositoryReaction _reaction;
        private IRepositoryFavorite _favorite;
        private IRepositoryView _view;
        private IRepositoryDataBasic _dataBaic;
        private IRepositoryReportType _reportType;
        private IRepositoryFileDownload _fileDownload;
        private IRepositoryReport _report;


        public IRepositoryCategory Category {  get
            {
                return _category ?? (_category = new RepositoryCategory(MyAppDBContext));
            }}

        public IRepositoryTypeConetnt TypeConetnt
        {
            get
            {
                return _typeContent ?? (_typeContent = new RepositoryTypeContent(MyAppDBContext));
            }
        }

        public IRepositoryContent Content
        {
            get
            {
                return _content ?? (_content = new RepositoryContent(MyAppDBContext));
            }
        }

        public IRepositoryTags Tags
        {
            get
            {
                return _tags ?? (_tags = new RepositoryTags(MyAppDBContext));
            }
        }

        public IRepositoryResource Resource
        {
            get
            {
                return _resource ?? (_resource = new RepositoryResource(MyAppDBContext));
            }
        }
        public IRepositoryFile File 
        {
            get
            {
                return _file ?? (_file = new RepositoryFile(MyAppDBContext));
            }
        }

        public IRepositoryComment Comment
        {
            get
            {
                return _comment ?? (_comment = new RepositoryComment(MyAppDBContext));
            }
        }

        public IRepositoryReaction Reaction
        {
            get
            {
                return _reaction ?? (_reaction = new RepositoryReaction(MyAppDBContext));
            }
        }

        public IRepositoryFavorite Favorite
        {
            get
            {
                return _favorite ?? (_favorite = new RepositoryFavorite(MyAppDBContext));
            }
        }

        public IRepositoryView View
        {
            get
            {
                return _view ?? (_view = new RepositoryView(MyAppDBContext));
            }
        }

        public IRepositoryDataBasic DataBasic
        {
            get
            {
                return _dataBaic ?? (_dataBaic = new RepositoryDataBasic(MyAppDBContext));
            }
        }

        public IRepositoryFileDownload FileDownload
        {
            get
            {
                return _fileDownload ?? (_fileDownload = new RepositoryFileDownload(MyAppDBContext));
            }
        }
        public IRepositoryReportType ReportType
        {
            get
            {
                return _reportType ?? (_reportType = new RepositoryReportType(MyAppDBContext));
            }
        }

        public IRepositoryReport Report
        {
            get
            {
                return _report ?? (_report = new RepositoryReport(MyAppDBContext));
            }
        }



        public UnitOfWork(MyAppDBContext myAppDBContext)
        {

            MyAppDBContext = myAppDBContext;
        }



        public void Save()
        {
           MyAppDBContext.SaveChanges();
        }


    }
}
