using AutoMapper;
using Template.CompanyData.ComDataCategory.Dto;
using Template.CompanyData.ComDataField.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataField.Mapper
{
    public class DataFieldMapperProfile : Profile
    {
        public DataFieldMapperProfile()
        {
            CreateMap<DataField, DataFieldDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name))
                .ForMember(m => m.SourceId, opt => opt.MapFrom(input => input.SourceId))
                .ForMember(m => m.SourceName, opt => opt.MapFrom(input => input.Source.Name))
                .ForMember(m => m.CategoryId, opt => opt.MapFrom(input => input.CategoryId))
                .ForMember(m=>m.CategoryName, opt => opt.MapFrom(input => input.Category.Name))
                .ForMember(m => m.UnitId, opt => opt.MapFrom(input => input.UnitId))
                .ForMember(m => m.UnitName, opt => opt.MapFrom(input => input.Unit.Name))
                .ForMember(m => m.TypeId, opt => opt.MapFrom(input => input.TypeId)).ReverseMap();

            CreateMap<DataField, CreateOrUpdateDataFieldDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name))
                .ForMember(m => m.SourceId, opt => opt.MapFrom(input => input.SourceId))
                .ForMember(m => m.CategoryId, opt => opt.MapFrom(input => input.CategoryId))
                .ForMember(m => m.UnitId, opt => opt.MapFrom(input => input.UnitId))
                .ForMember(m => m.TypeId, opt => opt.MapFrom(input => ((int)input.TypeId).ToString())).ReverseMap();
        }
    }
}
