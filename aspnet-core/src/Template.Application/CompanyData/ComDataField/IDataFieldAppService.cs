using App.Application.Services.Dto;
using App.Application.Services;
using Template.CompanyData.ComDataCategory.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataField.Dto;

namespace Template.CompanyData.ComDataField
{
    public interface IDataFieldAppService : IApplicationService
    {
        Task<PagedResultDto<DataFieldDto>> GetDataFields(GetDataFieldInput input);
        Task<CreateOrUpdateDataFieldDto> GetForEdit(EntityDto<Guid> input);
        Task<CreateOrUpdateDataFieldDto> CreateOrEdit(CreateOrUpdateDataFieldDto input);
        Task Delete(EntityDto<Guid> input);
        Task<PagedResultDto<DataFieldDto>> GetDataFieldsByType(GetDataFieldInput input);
        Task<PagedResultDto<DataFieldDto>> GetDataFieldsByTypeAndCategory(GetDataFieldFilter input);
    }
}
