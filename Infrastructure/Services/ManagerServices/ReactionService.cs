using Domain.Models;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoReaction;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.Services.IManagerServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class ReactionService :IReactionServices
    {

        public ReactionService(IUnitOfWork unitOf, IContentServices contentServices)
        {
            _unitOf = unitOf;
            _contentServices = contentServices;
        }

        private IUnitOfWork _unitOf { get; }
        private IContentServices _contentServices { get; }

        public async Task<IResultProcessing<DtoGetReaction>> ProcessingReactionNew(DtoOperationsReaction model)
        {
            var result= new ResultProcessing<DtoGetReaction>();


            var content = await _contentServices.GetContentById(model.ContentId, false);

            if (content == null)
            {
                result.Message = "Error: Id Content not found.";
                return result;

            }

            Like? reaction = await _unitOf.Reaction.GetReactionByUserIdAndContentId(model.UserId!, Guid.Parse(model.ContentId));

            result.IsSccess = true;

            

            if (reaction != null)
            {
                if (reaction.TypeLike != model.ReactionType)
                {
                    //update reaction

                    reaction.TypeLike = !reaction.TypeLike;
                    await _unitOf.Reaction.UpdateAsync(reaction);
                    _unitOf.Save();


                    result.Data = MappingData.MapToReaction(reaction);
                
                    result.Message = "Update Type Reaction";
                    return result;

                }
                else
                {
                    //delete reaction

                    await _unitOf.Reaction.DeleteAsync(reaction.Id);
                    _unitOf.Save();
                    result.Message = "Delete Reaction";
                    return result;
                }

            }
            else {

                //Create New Reation

                Like newReaction = new Like
                {
                    UserId = model.UserId!,
                    ContentId=Guid.Parse(model.ContentId),
                    DateCreated = DateTime.UtcNow,
                    TypeLike=model.ReactionType
                    
                };
                
                await _unitOf.Reaction.AddAsync(newReaction);
                _unitOf.Save();
                result.Data= MappingData.MapToReaction(newReaction);
          
                result.Message = "Create New Reaction";
                return result;
            }

         
        }


        private async Task<Like> ProcessingGetReactionById(string id)
        {

            if (!Guid.TryParse(id, out var Id))
            {

                return null;
            }

            try
            {

                return await _unitOf.Reaction.GetByIdAsync(Id);
            }
            catch (Exception ex)
            {
                return null;
            }

        }
    }
}
