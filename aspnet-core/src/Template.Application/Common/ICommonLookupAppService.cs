using App.Application.Services;
using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Template.Authorization.Users.Dto;
using Template.Common.Dto;
using Template.CompanyData.ComDataCategory.Dto;
using Template.CompanyData.ComDataField.Dto;
using Template.CompanyData.ComDataType.Dto;
using Template.Organizations.Dto;

namespace Template.Common
{
    public interface ICommonLookupAppService : IApplicationService
    {
        Task<ListResultDto<UserComboboxItemDto>> GetUsersForCombobox(long? OrganizationUnitId = null);
        Task<ListResultDto<OrganizationUnitDto>> GetOrganizationUnitsForCombobox();
        Task<PagedResultDto<NameValueDto>> FindUsers(FindUsersInput input);
        Task<List<DropDownTypeDto>> GetDataCategoriesForCombobox();
        Task<List<DropDownTypeDto>> GetDataSourcesForCombobox();
        Task<List<DropDownTypeDto>> GetDataFieldsForCombobox(string? type, Guid? category);
        Task<List<DropDownTypeDto>> GetDataUnitsForCombobox();
        List<DropDownTypeDto> GetDataTypesForCombobox();
        List<DropDownTypeDto> GetDataMonthsForCombobox();
        List<DropDownTypeDto> GetDataQuartersForCombobox();
        Task<List<DropDownTypeDto>> GetDataFinancialYearsForCombobox();
    }
}