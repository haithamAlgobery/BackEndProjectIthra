using Domain.Models;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoTypeContent;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.ManagmentFiles;
using Infrastructure.Services.IManagerServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class TypeConetntServices :ITypeContentServices
    {
        public TypeConetntServices(IUnitOfWork unitOf)
        {
            _unitOf = unitOf;
           
        }
        private IUnitOfWork _unitOf { get; }

        public async Task<IResultProcessing<DtoGetTypeContent>> CreateNewTypeContent(DtoGetTypeContent model)
        {
            if (await GetTypeContentByCode(model.Code) != null) {
                return new ResultProcessing<DtoGetTypeContent>
                {
                    Message = "Code is already Creater"
                };
            }

            Types TypeNew = new Types
            {
                Code = model.Code,
                Title = model.Title,
            };

          await  _unitOf.TypeConetnt.AddAsync(TypeNew);

            _unitOf.Save();
            return new ResultProcessing<DtoGetTypeContent>
            {
                IsSccess = true,
                Message = "Sccess Create New Type Content",
                Data=new DtoGetTypeContent
                {
                    Title=TypeNew.Title,
                    Code=TypeNew.Code,
                }
                
            };

        }

      

        public async Task<IEnumerable<DtoGetTypeContent>> GetAllTypesContentAsync()
        {
            return await _unitOf.TypeConetnt.GetAllContentTypes();
        }

        public async Task<DtoGetTypeContent> GetTypeContentByCode(string code)
        {
           return await _unitOf.TypeConetnt.GetTypeContentByCode(code);
        }
        public async Task<bool> DeletedTypeContent(string code)
        {
            
            var type=await GetTypeContentByCode(code);
            if(type == null) return false;

            await _unitOf.TypeConetnt.DeletedContentTypeByCode(code);
            _unitOf.Save();
            return true;

        }


        public async Task<Types> GetTypesNotDtoAsync(string typeKey)
        {
          return  await _unitOf.TypeConetnt.GetTypeContentFull(typeKey);
        }
   
    }
}
