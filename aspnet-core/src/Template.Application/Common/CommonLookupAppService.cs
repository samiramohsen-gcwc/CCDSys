using App.Application.Services.Dto;
using App.Authorization;
using App.Collections.Extensions;
using App.Domain.Repositories;
using App.Extensions;
using App.Linq.Extensions;
using App.Runtime.Session;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection.Emit;
using System.Threading.Tasks;
using Template.Authorization.Users;
using Template.Authorization.Users.Dto;
using Template.Common.Dto;
using Template.CompanyData;
using Template.CompanyData.ComDataCategory.Dto;
using Template.CompanyData.ComDataField.Dto;
using Template.CompanyData.ComDataType.Dto;
using Template.Organizations;
using Template.Organizations.Dto;
using Template.Sessions;


namespace Template.Common
{
    [AppAuthorize]
    public class CommonLookupAppService : TemplateAppServiceBase, ICommonLookupAppService
    {
        private readonly IRepository<User, long> _usersRepository;
        private readonly IRepository<OrganizationUnitExtended, long> _organizationUnitRepository;
        private readonly IRepository<DataCategory, Guid> _dataCategoryRepository;
        private readonly IRepository<DataSource, Guid> _dataSourceRepository;
        private readonly IRepository<DataField, Guid> _dataFieldRepository;
        private readonly IRepository<DataUnit, Guid> _dataUnitRepository;
        private readonly IRepository<DataFinancialYear, Guid> _dataFinancialYearRepository;


        public CommonLookupAppService(
            IRepository<User, long> usersRepository,
            IRepository<OrganizationUnitExtended, long> organizationUnitRepository,
            IRepository<DataCategory, Guid> dataCategoryRepository,
            IRepository<DataSource, Guid> dataSourceRepository,
            IRepository<DataField, Guid> dataFieldRepository,
            IRepository<DataUnit, Guid> dataUnitRepository,
            IRepository<DataFinancialYear, Guid> dataFinancialYearRepository)
        {
            _usersRepository = usersRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _dataCategoryRepository = dataCategoryRepository;
            _dataFieldRepository = dataFieldRepository;
            _dataUnitRepository = dataUnitRepository;
            _dataSourceRepository = dataSourceRepository;
            _dataFinancialYearRepository = dataFinancialYearRepository;
        }

        public async Task<PagedResultDto<NameValueDto>> FindUsers(FindUsersInput input)
        {
            if (AppSession.TenantId != null)
            {
                //Prevent tenants to get other tenant's users.
                input.TenantId = AppSession.TenantId;
            }

            using (CurrentUnitOfWork.SetTenantId(input.TenantId))
            {
                var query = UserManager.Users
                    .WhereIf(
                        !input.Filter.IsNullOrWhiteSpace(),
                        u =>
                            u.Name.Contains(input.Filter) ||
                            u.Surname.Contains(input.Filter) ||
                            u.UserName.Contains(input.Filter) ||
                            u.EmailAddress.Contains(input.Filter)
                    ).WhereIf(input.ExcludeCurrentUser, u => u.Id != AppSession.GetUserId());

                var userCount = await query.CountAsync();
                var users = await query
                    .OrderBy(u => u.Name)
                    .ThenBy(u => u.Surname)
                    .PageBy(input)
                    .ToListAsync();

                return new PagedResultDto<NameValueDto>(
                    userCount,
                    users.Select(u =>
                        new NameValueDto(
                            u.FullName + " (" + u.EmailAddress + ")",
                            u.Id.ToString()
                            )
                        ).ToList()
                    );
            }
        }
        
        public async Task<ListResultDto<UserComboboxItemDto>> GetUsersForCombobox(long? OrganizationUnitId = null)
        {
            var users = await _usersRepository.GetAllIncluding(u => u.OrganizationUnits)
                .WhereIf(OrganizationUnitId.HasValue, e => e.OrganizationUnits.Any(ou => ou.OrganizationUnitId == OrganizationUnitId))
                .Select(u => new UserComboboxItemDto(u.Id.ToString(), u.FullName, null)
                {
                    EmailAddress = u.EmailAddress,
                    OrganizationUnitId = u.OrganizationUnits != null
                    ? u.OrganizationUnits.FirstOrDefault(ou => !OrganizationUnitId.HasValue || ou.OrganizationUnitId == OrganizationUnitId).OrganizationUnitId
                    : null
                }).ToListAsync();
            return new ListResultDto<UserComboboxItemDto>(users);
        }

        public async Task<ListResultDto<OrganizationUnitDto>> GetOrganizationUnitsForCombobox()
        {
            var organizationUnits = await _organizationUnitRepository.GetAll()
                .Select(u => new OrganizationUnitDto()
                {
                    Id = u.Id,
                    ParentId = u.ParentId,
                    DisplayName = u.DisplayName,
                    ManagerId = u.ManagerId,
                    ViceManagerId = u.ViceManagerId
                }).ToListAsync();
            return new ListResultDto<OrganizationUnitDto>(organizationUnits);
        }    

        public async Task<List<DropDownTypeDto>> GetDataCategoriesForCombobox()
        {
            var dataCategories = await _dataCategoryRepository.GetAll()
                .Select(u => new DropDownTypeDto()
                {
                    Value = u.Id.ToString(), 
                    Label = u.Name
                }).ToListAsync();
            return new List<DropDownTypeDto>(dataCategories);
        }

        public async Task<List<DropDownTypeDto>> GetDataSourcesForCombobox()
        {
            var dataSources = await _dataSourceRepository.GetAll()
                .Select(u => new DropDownTypeDto()
                {
                    Value = u.Id.ToString(),
                    Label = u.Name
                }).ToListAsync();
            return new List<DropDownTypeDto>(dataSources);
        }

        public async Task<List<DropDownTypeDto>> GetDataFieldsForCombobox(string? type, Guid? category)
        {
            var dataFields = await _dataFieldRepository.GetAll().WhereIf(!type.IsNullOrEmpty(), m => (int)m.TypeId == Convert.ToInt32(type))
                .WhereIf(category != null, m=>m.CategoryId == category)
                .Select(u => new DropDownTypeDto()
                {
                    Value = u.Id.ToString(),
                    Label = u.Name
                }).ToListAsync();
            return new List<DropDownTypeDto>(dataFields);
        }

        public async Task<List<DropDownTypeDto>> GetDataUnitsForCombobox()
        {
            var dataUnits = await _dataUnitRepository.GetAll()
                .Select(u => new DropDownTypeDto()
                {
                    Value = u.Id.ToString(),
                    Label = u.Name
                }).ToListAsync();
            return new List<DropDownTypeDto>(dataUnits);
        }

        public async Task<List<DropDownTypeDto>> GetDataFinancialYearsForCombobox()
        {
            var dataFinancialYears = await _dataFinancialYearRepository.GetAll()
                .Select(u => new DropDownTypeDto()
                {
                    Value = u.Id.ToString(),
                    Label = u.Name
                }).ToListAsync();
            return new List<DropDownTypeDto>(dataFinancialYears);
        }

        public List<DropDownTypeDto> GetDataTypesForCombobox()
        {
            var dataTypes = Enum.GetValues(typeof(DataType)).Cast<DataType>().ToList()
                .Select(u => new DropDownTypeDto()
                {
                    Value = ((int)u).ToString(),
                    Label = u.ToFriendlyString()
                }).ToList();
            return new List<DropDownTypeDto>(dataTypes);
        }

        public List<DropDownTypeDto> GetDataQuartersForCombobox()
        {
            var quarters = Enum.GetValues(typeof(Quarter)).Cast<Quarter>().ToList()
                .Select(u => new DropDownTypeDto()
                {
                    Value = ((int)u).ToString(),
                    Label = u.ToFriendlyString()
                }).ToList();
            return new List<DropDownTypeDto>(quarters);
        }

        public List<DropDownTypeDto> GetDataMonthsForCombobox()
        {
            var months = Enum.GetValues(typeof(Months)).Cast<Months>().ToList()
                .Select(u => new DropDownTypeDto()
                {
                    Value = ((int)u).ToString(),
                    Label = u.ToFriendlyString()
                }).ToList();
            return new List<DropDownTypeDto>(months);
        }
    }
}
