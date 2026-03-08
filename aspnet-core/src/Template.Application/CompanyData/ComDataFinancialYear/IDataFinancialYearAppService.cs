using App.Application.Services;
using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataCategory.Dto;
using Template.CompanyData.ComDataFinancialYear.Dtos;

namespace Template.CompanyData.ComDataFinancialYear
{
    public interface IDataFinancialYearAppService : IApplicationService
    {
        Task<PagedResultDto<DataFinancialYearDto>> GetDataFinancialYears(GetDataFinancialYearInput input);
        Task<CreateOrUpdateDataFinancialYearDto> GetForEdit(EntityDto<Guid> input);
        Task<CreateOrUpdateDataFinancialYearDto> CreateOrEdit(CreateOrUpdateDataFinancialYearDto input);
        Task Delete(EntityDto<Guid> input);
    }
}