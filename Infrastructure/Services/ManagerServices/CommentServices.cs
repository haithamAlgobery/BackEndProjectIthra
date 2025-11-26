using Domain.Models;
using Infrastructure.DtoModels.DtoComment;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoRegistry;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.Limitations;
using Infrastructure.Services.IManagerServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class CommentServices : ICommentServices
    {
        private readonly IServiceLimitation _serviceLimitation;
        private readonly IRegistryServices _registryServices;

        public CommentServices(IUnitOfWork unitOf, IContentServices contentServices, IServiceLimitation serviceLimitation, IRegistryServices registryServices)
        {
            _unitOf = unitOf;
            _contentServices = contentServices;
            _serviceLimitation = serviceLimitation;
            _registryServices = registryServices;
        }

        private IUnitOfWork _unitOf { get; }
        private IContentServices _contentServices { get; }



        public async Task<IResultProcessing<DtoGetComment>> ProcessingCreateNewComment(DtoOperationsComment model)
        {
            var result = new ResultProcessing<DtoGetComment>();

            var content = await _contentServices.GetContentById(model.ContentId,false);

            if (content == null)
            {
                result.Message = "Error: Id Content not found.";
                return result;

            }

            string? getLimitas = await _serviceLimitation.CommentLimitation(content.Id);
            if (!string.IsNullOrEmpty(getLimitas)) 
            {
                result.Message = getLimitas ;
                return result;
            }


            string? getLimitasByUserId = await _serviceLimitation.CommentByUserLimitation(model.UserId!,content.Id);
            if (!string.IsNullOrEmpty(getLimitasByUserId))
            {
                result.Message = getLimitasByUserId;
                return result;
            }


            Comment newComment = new Comment {
                CommentText = model.CommentText,
                UserId = model.UserId!,
                ContentId = Guid.Parse(model.ContentId),
                DateCreated = DateTime.Now

            };


            await _unitOf.Comment.AddAsync(newComment);
            _unitOf.Save();

            result.IsSccess = true;
            result.Data = MappingData.MapTheComment(newComment);
            result.Data.ShortDetailsUser=await _unitOf.Comment.GetUserDetailsByUserIdAsync(newComment.UserId);
            return result;
        }

     
        public async Task<DtoGetComment> ProcessingGetCommentByIdDto(string id)
        {

            if (!Guid.TryParse(id, out var Id))
            {

                return null;
            }

            try
            {

                return await _unitOf.Comment.GetCommentsByIdContentAsyncDto(Id);
            }
            catch (Exception ex)
            {
                return null;
            }

        }
   

        public async Task<IResultProcessing<IEnumerable<DtoGetComment>>> ProcessingDataCommentsByIdContent(string idContent)
        {
            var result = new ResultProcessing<IEnumerable<DtoGetComment>>();

            var content = await _contentServices.GetContentById(idContent, false);

            if (content == null)
            {
                result.Message = "Error: Id Content not found.";
                return result;

            }

            result.IsSccess = true;
            result.Data = await _unitOf.Comment.GetCommentsByIdContent(Guid.Parse(idContent));
            return result;
        }

        public async Task<IResultProcessing<DtoGetComment>> ProcessingUpdateDateComment(DtoUpdateComment model)
        {
            var result = new ResultProcessing<DtoGetComment>();


            var comment = await ProcessingGetCommentById(model.CommentId);

            if (comment == null)
            {
                result.Message = "Error : Comment Id  not Found";
                return result;
            }

            if (comment.UserId != model.UserId)
            {
                result.Message = "Error: is not user Creation .";
                return result;
            }

            comment.CommentText = model.CommentText;

            await _unitOf.Comment.UpdateAsync(comment);
            _unitOf.Save();

            result.IsSccess = true;
            result.Data = MappingData.MapTheComment(comment);
            result.Data.ShortDetailsUser = await _unitOf.Comment.GetUserDetailsByUserIdAsync(comment.UserId);

            return result;
        }

        public async Task<string> ProcessingDeletedCommentById(string id, string currentUserId)
        {

            if (!Guid.TryParse(id, out var Id))

                return "Error : Comment Id  not Found";

            var comment = await _unitOf.Comment.GetCommentByIdWhitContent(Id);

            if (comment == null)
                return "Error : Comment Id  not Found";

            if (comment.UserId == currentUserId)
            {
                await _unitOf.Comment.DeleteAsync(comment.Id);
                _unitOf.Save();

                return string.Empty;
            }

            if (comment.Content.UserId == currentUserId)
            {
                //حذف التعليق من قبل صاحب المحتوى و ليس من قبل منشى التعليق يمكن اضافة منطق هنا
                await _registryServices.ProcessingCreateNewRegistrUser(new CreateNewRegistryDto {
                
                UserId=comment.UserId,
                Title="حذف تعليق ",
                Details=$"قام صاحب المحتوى '{comment.Content.Title}' بحذف تعليقك '{comment.CommentText}'"
                
                });

                await _unitOf.Comment.DeleteAsync(comment.Id);
                _unitOf.Save();
                return string.Empty;
            }

            return "Error: is not user Creation Comment Or Content .";
        }

        private async Task<Comment> ProcessingGetCommentById(string id)
        {

            if (!Guid.TryParse(id, out var Id))
            {

                return null;
            }

            try
            {

                return await _unitOf.Comment.GetByIdAsync(Id);
            }
            catch (Exception ex)
            {
                return null;
            }

        }

    }
}
