using App.Application.Services.Dto;
using App.Collections.Extensions;
using App.Domain.Repositories;
using App.Linq.Extensions;
using App.UI;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using Template.Authorization.Users;
using Template.CompanyData.ComDataCategory.Dto;
using Template.CompanyData.ComDataFieldRecord.Dto;
using Template.CompanyData.ComDataUser;
using Template.Users;

namespace Template.CompanyData.ComDataFieldRecord
{
    public class DataFieldRecordAppService : TemplateAppServiceBase, IDataFieldRecordAppService
    {
        private readonly IRepository<DataFieldRecord, Guid> _DataFieldRecordRepository;
        private readonly IRepository<DataField, Guid> _DataFieldRepository;
        private readonly IUserDataAppService _UserDataRepository;

        public DataFieldRecordAppService(IRepository<DataFieldRecord, Guid> DataFieldRecordRepository,
            IRepository<DataField, Guid> DataFieldRepository,
            IUserDataAppService userDataRepository)
        {
            _DataFieldRecordRepository = DataFieldRecordRepository;
            _DataFieldRepository = DataFieldRepository;
            _UserDataRepository = userDataRepository;
        }

        public async Task<CreateOrUpdateDataFieldRecordDto> CreateOrEdit(CreateOrUpdateDataFieldRecordDto input)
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

        private async Task<CreateOrUpdateDataFieldRecordDto> Create(CreateOrUpdateDataFieldRecordDto input)
        {
            var dfrNameExist = await CheckExistanceAsync(input.DataTypeId, input.DataFinancialYear, input.DataMonth, input.Quarter, input.DataFieldId);

            if (dfrNameExist)
            {
                throw new UserFriendlyException(L("DataFieldRecordAlreadyExist"));
            }

            var dfr = ObjectMapper.Map<DataFieldRecord>(input);
            //if (input.DataTypeId == ((int)DataType.Quarterly).ToString())
            //    dfr.Quarter = (Quarter)GetQuarter(input.DataMonth);

            await _DataFieldRecordRepository.InsertAsync(dfr);
            input.Id = dfr.Id;

            return input;
        }
        private async Task<CreateOrUpdateDataFieldRecordDto> Update(CreateOrUpdateDataFieldRecordDto input)
        {
            
            var DataFieldRecords = await _DataFieldRecordRepository.GetAll().ToListAsync();
            var oldItem = DataFieldRecords.FirstOrDefault((a => a.Id == input.Id));
            //if (oldItem != null)
            //    dfrExist = DataFieldRecords.Any(a => a.FinancialYearId == input.DataFinancialYear && a.FieldId == input.DataFieldId && (a.Id != oldItem.Id));
            bool dfrExist = await CheckExistanceForUpdateAsync(input.DataTypeId, input.DataFinancialYear, input.DataMonth, input.Quarter, input.DataFieldId,  input.Id.Value);
            if (dfrExist)
            {
                throw new UserFriendlyException(L("DataFieldRecordAlreadyExist"));
            }

            var cat = ObjectMapper.Map<DataFieldRecord>(input);

            oldItem.Update(cat);
            return input;
        }

        public async Task Delete(EntityDto<Guid> input)
        {
            //if (await HasFields(input))
            //    throw new UserFriendlyException(L("CategoryHasRelatedFields"));

            await _DataFieldRecordRepository.DeleteAsync(input.Id);
        }

        public async Task<PagedResultDto<DataFieldRecordDto>> GetDataFieldRecords(GetDataFieldRecordInput input)
        {
            var defaultOrder = "creationTime desc";
            var order = input.Sorting ?? defaultOrder;
            string filtertext = !string.IsNullOrWhiteSpace(input.Filter) ? input.Filter.Trim() : "" ;

            try
            {
                var currentLanguage = CultureInfo.CurrentUICulture.Name;
                var filteredResult = _DataFieldRecordRepository.GetAllIncluding(m => m.Field, m => m.Field.Unit, m => m.Field.Category, m => m.FinancialYear)
                                     .WhereIf(input.CategoryId != null, a => a.Field.CategoryId == input.CategoryId)
                                     .WhereIf(input.FinancialYear != null, a => a.FinancialYearId == input.FinancialYear)
                                     .WhereIf(input.Month > 0, a => (int)a.DataMonth == input.Month)
                                     .WhereIf(!string.IsNullOrWhiteSpace(filtertext), a => a.Field.Name.Contains(filtertext))
                                     .WhereIf(input.TypeId != null, a => (int)a.Field.TypeId == input.TypeId)
                                     .WhereIf(input.UnitId != null, a => a.Field.UnitId == input.UnitId)
                                     .WhereIf(input.Quarter != null && input.Quarter > 0, a => (int)a.Quarter == input.Quarter);

                //a.Field.TypeId.ToFriendlyString().Contains(filtertext) || a.Quarter.Value.ToFriendlyString().Contains(filtertext)))); 

                var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();

                // ✅ هنا بنعدل الشهر بناءً على الربع أو النوع
                pagedAndFilteredResult.ForEach(x =>
                {
                    if (x.Field.TypeId == DataType.Quarterly || x.Field.TypeId == DataType.Yearly)
                    {
                        x.DataMonth = 0;
                    }
                    if (x.Field.TypeId == DataType.Monthly || x.Field.TypeId == DataType.Yearly)
                    {
                        x.Quarter = 0;
                    }
                });

                var result = ObjectMapper.Map<List<DataFieldRecordDto>>(pagedAndFilteredResult);
                result.ForEach(x => x.CreatedUserName = _UserDataRepository.GetUserNameById(x.CreatedUserId));

                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<DataFieldRecordDto>(totalCount, result);
            }
            catch (Exception ex)
            {
                throw new NotImplementedException();
            }
        }

//        public async Task<PagedResultDto<ItemGroup>> GetGroupedItems(GetDataFieldRecordInput input)
//        {
//            var defaultOrder = "creationTime desc";
//            var order = input.Sorting ?? defaultOrder;

//            try
//            {
//                var currentLanguage = CultureInfo.CurrentUICulture.Name;
//                var filteredResult = _DataFieldRecordRepository.GetAllIncluding(m => m.Field, m => m.Field.Unit, m => m.Field.Category, m => m.FinancialYear)
//                                     .WhereIf(input.CategoryId != null, a => a.Field.CategoryId == input.CategoryId)
//                                     .WhereIf(input.FinancialYear != null, a => a.FinancialYearId == input.FinancialYear)
//                                     .WhereIf(input.Month > 0, a => (int)a.DataMonth == input.Month)
//                                     .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), a => a.Field.Name.Contains(input.Filter))
//                                     .WhereIf(input.TypeId != null, a => (int)a.Field.TypeId == input.TypeId)
//                                     .WhereIf(input.UnitId != null, a => a.Field.UnitId == input.UnitId)
//                                     .WhereIf(input.Quarter != null && input.Quarter > 0, a => (int)a.Quarter == input.Quarter);

//                //a.Field.TypeId.ToFriendlyString().Contains(input.Filter) || a.Quarter.Value.ToFriendlyString().Contains(input.Filter)))); 

//                var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();
//                var result = ObjectMapper.Map<List<DataFieldRecordDto>>(pagedAndFilteredResult);
//                //var groupedData = result
//                //.GroupBy(item => item.DataTypeId)
//                //.Select(group => new ItemGroup
//                //{
//                //    Type = group.Key.ToFriendlyString(),
//                //    Records = group.Select(item => new DataFieldRecordDto
//                //    {
//                //        Id = item.Id,
//                //        Name = item.Name,
//                //        Quantity = item.Quantity
//                //    }).ToList()
//                //})
//                //.ToList();

//                var totalCount = await filteredResult.CountAsync();
//                return new PagedResultDto<ItemGroup>(totalCount, result);
//            }
//            catch (Exception ex)
//            {
//                throw new NotImplementedException();
//            }
//        }
//}

        public async Task<PagedResultDto<DataFieldRecordCEODto>> GetDataFieldRecordsByCategory(GetDataFieldRecordFilter input)
        {
            var defaultOrder = "creationTime desc";
            var order = input.Sorting ?? defaultOrder;

            try
            {
                var currentLanguage = CultureInfo.CurrentUICulture.Name;
                var filteredResult = _DataFieldRecordRepository.GetAllIncluding(m => m.Field, m => m.Field.Unit, m=>m.FinancialYear)
                                     .Where(a => a.Field.CategoryId == input.CategoryId)
                                     .WhereIf(input.FinancialYear != null, a => a.FinancialYearId == input.FinancialYear)
                                     .WhereIf(input.Month > 0, a=>(int)a.DataMonth == input.Month)
                                     .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                                              a => a.Field.Name.Contains(input.Filter) || a.Field.Unit.Name.Contains(input.Filter));
                //a.Field.TypeId.ToFriendlyString().Contains(input.Filter) || a.Quarter.Value.ToFriendlyString().Contains(input.Filter)))); 

                var pagedAndFilteredResult = await filteredResult.OrderBy(order).PageBy(input).ToListAsync();

                // ✅ هنا بنعدل الشهر بناءً على الربع أو النوع
                pagedAndFilteredResult.ForEach(x =>
                {
                    if (x.Field.TypeId == DataType.Quarterly || x.Field.TypeId == DataType.Yearly)
                    {
                        x.DataMonth = 0;
                    }
                    if (x.Field.TypeId == DataType.Monthly || x.Field.TypeId == DataType.Yearly)
                    {
                        x.Quarter = 0;
                    }
                });

                var result = ObjectMapper.Map<List<DataFieldRecordCEODto>>(pagedAndFilteredResult);
                //result.ForEach(x => x.CreatedUserName = _UserDataRepository.GetUserNameById(x.CreatedUserId));

                var totalCount = await filteredResult.CountAsync();
                return new PagedResultDto<DataFieldRecordCEODto>(totalCount, result);
            }
            catch (Exception ex)
            {
                throw new NotImplementedException();
            }
        }

        public async Task<CreateOrUpdateDataFieldRecordDto> GetForEdit(EntityDto<Guid> input)
        {
            var Record = await _DataFieldRecordRepository.GetAll().Include(a=>a.Field).FirstOrDefaultAsync(a => a.Id == input.Id);
            if (Record == null)
                throw new UserFriendlyException("invalid id");
            Record.Field = await _DataFieldRepository.GetAsync(Record.FieldId.Value);
            var res = ObjectMapper.Map<CreateOrUpdateDataFieldRecordDto>(Record);
            res.DataCategoryId = Record.Field.CategoryId;
            res.DataTypeId = ((int)Record.Field.TypeId).ToString();
            return res;
        }

        private async Task<bool> CheckExistanceAsync(string dataType, Guid year, int month, int quarter, Guid fieldId)
        {
            bool res = true;
            var DataFieldRecords = new List<DataFieldRecord>();
            switch (dataType)
            {
                case "1":
                    DataFieldRecords = await _DataFieldRecordRepository.GetAll().Where(a => a.FieldId == fieldId && a.FinancialYearId == year).ToListAsync();
                    res =  DataFieldRecords.Any(a => (int)a.DataMonth == month);
                    break;

                case "2":
                    DataFieldRecords = await _DataFieldRecordRepository.GetAll().Include(m=>m.Field).Where(a => a.FieldId == fieldId && a.FinancialYearId == year).ToListAsync();
                    res = DataFieldRecords.Any(a => (int)a.Quarter == quarter);
                    break;

                case "3":
                    DataFieldRecords = await _DataFieldRecordRepository.GetAll().Where(a => a.FieldId == fieldId).ToListAsync();
                    res = DataFieldRecords.Any(a => a.FinancialYearId == year);
                    break;
            }

            return res;
        }

        private async Task<bool> CheckExistanceForUpdateAsync(string dataType, Guid year, int month, int quarter, Guid fieldId, Guid id)
        {
            bool res = true;
            var DataFieldRecords = new List<DataFieldRecord>();
            switch (dataType)
            {
                case "1":
                    DataFieldRecords = await _DataFieldRecordRepository.GetAll().Where(a => a.Id != id && a.FieldId == fieldId && a.FinancialYearId == year).ToListAsync();
                    res = DataFieldRecords.Any(a => (int)a.DataMonth == month);
                    break;

                case "2":
                    DataFieldRecords = await _DataFieldRecordRepository.GetAll().Include(m => m.Field).Where(a => a.Id != id && a.FieldId == fieldId && a.FinancialYearId == year).ToListAsync();
                    res = DataFieldRecords.Any(a => (int)a.Quarter == quarter);
                    break;

                case "3":
                    DataFieldRecords = await _DataFieldRecordRepository.GetAll().Where(a => a.Id != id && a.FieldId == fieldId).ToListAsync();
                    res = DataFieldRecords.Any(a => a.FinancialYearId == year);
                    break;
            }

            return res;
        }

        private int GetQuarter(int month)
        {
            int res = 0;
            switch(month)
            {
                case 1: 
                case 2: 
                case 3:
                        res = 3;
                    break;
                case 4:
                case 5:
                case 6:
                        res = 4;
                    break;
                case 7:
                case 8:
                case 9:
                        res = 1;
                    break;
                case 10:
                case 11:
                case 12:
                        res = 2;
                    break;
                default: res = 0;
                    break;
            }

            return res;
        }

        
    }
}
