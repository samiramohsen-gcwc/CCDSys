using App.Application.Services.Dto;
using App.Collections.Extensions;
using App.Domain.Repositories;
using App.Linq.Extensions;
using App.UI;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataSource.Dto;

namespace Template.CompanyData.ComDataSource
{
    public class DataSourceAppService : TemplateAppServiceBase, IDataSourceAppService
    {
        private readonly IRepository<DataSource, Guid> _DataSourceRepository;
        private readonly IRepository<DataField, Guid> _DataFieldRepository;

        public DataSourceAppService(IRepository<DataSource, Guid> dataSourceRepository, IRepository<DataField, Guid> dataFieldRepository)
        {
            _DataSourceRepository = dataSourceRepository;
            _DataFieldRepository = dataFieldRepository;
        }
        public async Task<CreateOrUpdateDataSourceDto> CreateOrEdit(CreateOrUpdateDataSourceDto input)
        {
            if (input.Id == null)
            {
                return await Create(input);
            }
            else
            {
                return await Update(input);
            }
        }

        private async Task<CreateOrUpdateDataSourceDto> Create(CreateOrUpdateDataSourceDto input)
        {
            var DataSources = await _DataSourceRepository.GetAll().ToListAsync();
            var empNameExist = DataSources.Any(a => a.Name == input.Name);

            if (empNameExist)
            {
                throw new UserFriendlyException(L("SourceNameAlreadyExist"));
            }

            var emp = ObjectMapper.Map<DataSource>(input);

            await _DataSourceRepository.InsertAsync(emp);
            input.Id = emp.Id;

            return input;
        }
        private async Task<CreateOrUpdateDataSourceDto> Update(CreateOrUpdateDataSourceDto input)
        {
            bool catNameExist = false;
            var DataSources = await _DataSourceRepository.GetAll().ToListAsync();
            var oldItem = DataSources.FirstOrDefault((a => a.Id == input.Id));
            if (oldItem != null)
                catNameExist = DataSources.Any(a => a.Name == input.Name && (a.Id != oldItem.Id));

            if (catNameExist)
            {
                throw new UserFriendlyException(L("SourceNameAlreadyExist"));
            }

            var cat = ObjectMapper.Map<DataSource>(input);

            oldItem.Update(cat);
            return input;
        }

        public async Task Delete(EntityDto<Guid> input)
        {
            if (await HasFields(input))
                throw new UserFriendlyException(L("SourceHasRelatedFields"));

            await _DataSourceRepository.DeleteAsync(input.Id);
        }

        public async Task<PagedResultDto<DataSourceDto>> GetDataSources(GetDataSourceInput input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            var filteredResult = _DataSourceRepository.GetAllIncluding(x => x.CreatorUser)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), a => a.Name.Contains(input.Filter));
            //a.NetworkSource == (int)Enum.Parse(typeof(NetworkSource), input.Filter));

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<DataSourceDto>>(pagedAndFilteredResult);
                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<DataSourceDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
        }

        public async Task<CreateOrUpdateDataSourceDto> GetForEdit(EntityDto<Guid> input)
        {
            var Source = await _DataSourceRepository.GetAll().FirstOrDefaultAsync(a => a.Id == input.Id);
            if (Source == null)
                throw new UserFriendlyException("invalid id");
            return ObjectMapper.Map<CreateOrUpdateDataSourceDto>(Source);
        }

        private async Task<bool> HasFields(EntityDto<Guid> input)
        {
            var FieldFound = await _DataFieldRepository
                .GetAllIncluding()
                .AsNoTracking()
                .Where(s => s.Id == input.Id)
                .FirstOrDefaultAsync();

            if (FieldFound == null)
                return false;
            else
                return true;
        }
    }
}
