using App.Application.Services.Dto;
using App.Collections.Extensions;
using App.Domain.Repositories;
using App.Linq.Extensions;
using App.UI;
using Template.CompanyData.ComDataCategory.Dto;
using Template.CompanyData.ComDataCategory;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataType.Dto;
using Microsoft.EntityFrameworkCore;

namespace Template.CompanyData.ComDataType
{
    public class DataTypeAppService : TemplateAppServiceBase, IDataTypeAppService
    {
        private readonly IRepository<DataField, Guid> _DataFieldRepository;

        public DataTypeAppService(IRepository<DataField, Guid> dataFieldRepository)
        {
            _DataFieldRepository = dataFieldRepository;
        }

        #region Commented
        //public async Task<CreateOrUpdateDataTypeDto> CreateOrEdit(CreateOrUpdateDataTypeDto input)
        //{
        //    if (input.Id == null)
        //    {
        //        return await Create(input);
        //    }
        //    else
        //    {
        //        return await Update(input);
        //    }
        //}

        //private async Task<CreateOrUpdateDataTypeDto> Create(CreateOrUpdateDataTypeDto input)
        //{
        //    var DataTypes = new lis;
        //    var typNameExist = DataTypes.Any(a => a.Name == input.Name);

        //    if (typNameExist)
        //    {
        //        throw new UserFriendlyException(L("TypeNameAlreadyExist"));
        //    }

        //    var typ = ObjectMapper.Map<DataType>(input);

        //    await _DataTypeRepository.InsertAsync(typ);
        //    input.Id = typ.Id;

        //    return input;
        //}
        //private async Task<CreateOrUpdateDataTypeDto> Update(CreateOrUpdateDataTypeDto input)
        //{
        //    bool typNameExist = false;
        //    var DataTypes = await _DataTypeRepository.GetAll().ToListAsync();
        //    var oldItem = DataTypes.FirstOrDefault((a => a.Id == input.Id));
        //    if (oldItem != null)
        //        typNameExist = DataTypes.Any(a => a.Name == input.Name && (a.Id != oldItem.Id));

        //    if (typNameExist)
        //    {
        //        throw new UserFriendlyException(L("TypeNameAlreadyExist"));
        //    }

        //    var typ = ObjectMapper.Map<DataType>(input);

        //    oldItem.Update(typ);
        //    return input;
        //} 

        //public async Task Delete(EntityDto<Guid> input)
        //{
        //    if (await HasFields(input))
        //        throw new UserFriendlyException(L("TypeHasRelatedFields"));

        //    await _DataTypeRepository.DeleteAsync(input.Id);
        //}

        //public async Task<CreateOrUpdateDataTypeDto> GetForEdit(EntityDto<Guid> input)
        //{
        //    var Category = await _DataTypeRepository.GetAll().FirstOrDefaultAsync(a => a.Id == input.Id);
        //    if (Category == null)
        //        throw new UserFriendlyException("invalid id");
        //    return ObjectMapper.Map<CreateOrUpdateDataTypeDto>(Category);
        //}
        #endregion

        public async Task<PagedResultDto<DataTypeDto>> GetDataTypes(GetDataTypeInput input)
        {
            var currentLanguage = CultureInfo.CurrentUICulture.Name;
            var filteredResult = Enum.GetValues(typeof(DataType)).Cast<DataType>().ToList();

            try
            {
                var defaultOrder = "creationTime desc";
                var order = input.Sorting ?? defaultOrder;

                //var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
                var result = ObjectMapper.Map<List<DataTypeDto>>(filteredResult);
                var totalCount = filteredResult.Count;
                return new PagedResultDto<DataTypeDto>(totalCount, result);
            }
            catch
            {
                throw new UserFriendlyException("invalid");
            }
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
