using App.Application.Services.Dto;
using App.Application.Services;
using Template.CompanyData.ComDataFieldRecord.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataCategory.Dto;

namespace Template.CompanyData.ComDataCategory
{
    public interface IDataCategoryAppService : IApplicationService
    {
        Task<PagedResultDto<DataCategoryDto>> GetDataCategories(GetDataCategoryInput input);
        Task<CreateOrUpdateDataCategoryDto> GetForEdit(EntityDto<Guid> input);
        Task<CreateOrUpdateDataCategoryDto> CreateOrEdit(CreateOrUpdateDataCategoryDto input);
        Task Delete(EntityDto<Guid> input);
        Task<string> GetNameById(Guid id);
    }
}
