using AutoMapper;
using Template.CompanyData.ComDataField.Dto;
using Template.CompanyData.ComDataFieldRecord.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataFieldRecord.Mapper
{
    public class DataFieldRecordMapperProfile : Profile
    {
        public DataFieldRecordMapperProfile()
        {
            CreateMap<DataFieldRecord, DataFieldRecordDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.CreatedUserId, opt => opt.MapFrom(input => input.CreatorUserId))
                .ForMember(m => m.Note, opt => opt.MapFrom(input => input.Notes))
                .ForMember(m => m.DataFinancialYear, opt => opt.MapFrom(input => input.FinancialYearId))
                .ForMember(m => m.DataMonth, opt => opt.MapFrom(input => input.DataMonth))
                .ForMember(m => m.DataMonthText, opt => opt.MapFrom(input => input.DataMonth.ToFriendlyString()))
                .ForMember(m => m.Year, opt => opt.MapFrom(input => input.FinancialYear.Name))
                .ForMember(m => m.Value, opt => opt.MapFrom(input => input.Value))
                .ForMember(m => m.Quarter, opt => opt.MapFrom(input => input.Quarter.Value))
                .ForMember(m => m.QuarterName, opt => opt.MapFrom(input => input.Quarter.Value.ToFriendlyString()))
                .ForMember(m => m.DataFieldName, opt => opt.MapFrom(input => input.Field.Name))
                .ForMember(m => m.DataFieldId, opt => opt.MapFrom(input => input.FieldId))
                .ForMember(m => m.DataCategoryName, opt => opt.MapFrom(input => input.Field.Category.Name))
                .ForMember(m => m.DataCategoryId, opt => opt.MapFrom(input => input.Field.CategoryId))
                .ForMember(m => m.DataUnitName, opt => opt.MapFrom(input => input.Field.Unit.Name))
                .ForMember(m => m.DataUnitId, opt => opt.MapFrom(input => input.Field.UnitId))
                .ForMember(m => m.DataTypeName, opt => opt.MapFrom(input => input.Field.TypeId.ToFriendlyString()))
                .ForMember(m => m.DataTypeId, opt => opt.MapFrom(input => input.Field.TypeId)).ReverseMap();

            CreateMap<DataFieldRecord, CreateOrUpdateDataFieldRecordDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Note, opt => opt.MapFrom(input => input.Notes))
                .ForMember(m => m.Value, opt => opt.MapFrom(input => input.Value))
                .ForMember(m => m.DataMonth, opt => opt.MapFrom(input => input.DataMonth))
                .ForMember(m => m.DataFinancialYear, opt => opt.MapFrom(input => input.FinancialYearId))
                .ForMember(m => m.DataFieldId, opt => opt.MapFrom(input => input.FieldId))
                .ForMember(m => m.Quarter, opt => opt.MapFrom(input => input.Quarter));
            //.ForMember(m => m.DataCategoryId, opt => opt.MapFrom(input => input.Field.CategoryId))
            //.ForMember(m => m.DataTypeId, opt => opt.MapFrom(input => ((int)input.Field.TypeId).ToString()))
            //.ReverseMap();

            CreateMap<CreateOrUpdateDataFieldRecordDto, DataFieldRecord>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Notes, opt => opt.MapFrom(input => input.Note))
                .ForMember(m => m.Value, opt => opt.MapFrom(input => input.Value))
                .ForMember(m => m.Quarter, opt => opt.MapFrom(input => input.Quarter))
                .ForMember(m => m.FinancialYearId, opt => opt.MapFrom(input => input.DataFinancialYear))
                .ForMember(m => m.DataMonth, opt => opt.MapFrom(input => input.DataMonth))
                .ForMember(m => m.FieldId, opt => opt.MapFrom(input => input.DataFieldId));
            //.ForMember(m => m.Field.CategoryId, opt => opt.MapFrom(input => input.DataCategoryId))
            //.ForMember(m => m.Field.TypeId, opt => opt.MapFrom(input => input.DataTypeId.ToString()));
            //.ReverseMap();

            CreateMap<DataFieldRecord, DataFieldRecordCEODto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Value, opt => opt.MapFrom(input => input.Value))
                .ForMember(m => m.DataFieldName, opt => opt.MapFrom(input => input.Field.Name))
                .ForMember(m => m.DataFieldId, opt => opt.MapFrom(input => input.FieldId))
                .ForMember(m => m.FinanicialYear, opt => opt.MapFrom(input => input.FinancialYear.Name))
                .ForMember(m => m.DataTypeId, opt => opt.MapFrom(input => input.Field.TypeId))
                .ForMember(m => m.DataTypeName, opt => opt.MapFrom(input => input.Field.TypeId.ToFriendlyString()))
                .ForMember(m => m.DataUnitName, opt => opt.MapFrom(input => input.Field.Unit.Name))
                .ForMember(m => m.DataUnitId, opt => opt.MapFrom(input => input.Field.UnitId)).ReverseMap();
        }
    }
}
