using AutoMapper;
using Template.CompanyData.ComDataField.Dto;
using Template.CompanyData.ComDataType.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData.ComDataType.Mapper
{
    public class DataTypeMapperProfile : Profile
    {
        public DataTypeMapperProfile()
        {
            CreateMap<DataType, DataTypeDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => (int)input))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.ToFriendlyString())).ReverseMap();

            //CreateMap<DataType, CreateOrUpdateDataTypeDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
            //    .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name)).ReverseMap();
        }
    }
}
