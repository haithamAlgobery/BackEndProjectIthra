using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoReaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IReactionServices
    {
        Task<IResultProcessing<DtoGetReaction>> ProcessingReactionNew(DtoOperationsReaction model);
    }
}
