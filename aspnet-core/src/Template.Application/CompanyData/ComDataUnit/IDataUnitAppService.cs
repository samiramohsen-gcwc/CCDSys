using App.Application.Services;
using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataCategory.Dto;
using Template.CompanyData.ComDataUnit.Dto;

namespace Template.CompanyData.ComDataUnit
{
    public interface IDataUnitAppService : IApplicationService
    {
        Task<PagedResultDto<DataUnitDto>> GetDataUnits(GetDataUnitInput input);
        Task<CreateOrUpdateDataUnitDto> GetForEdit(EntityDto<Guid> input);
        Task<CreateOrUpdateDataUnitDto> CreateOrEdit(CreateOrUpdateDataUnitDto input);
        Task Delete(EntityDto<Guid> input);
    }
}
