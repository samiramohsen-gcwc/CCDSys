using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template.CompanyData.ComDataField.Dto;
using Template.CompanyData.ComDataFinancialYear.Dtos;

namespace Template.CompanyData.ComDataFinancialYear.Mapper
{
    public class DataFinancialYearMapperProfile : Profile
    {
        public DataFinancialYearMapperProfile()
        {
            CreateMap<DataFinancialYear, DataFinancialYearDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name))
                .ForMember(m => m.DateFrom, opt => opt.MapFrom(input => input.DateFrom))
                .ForMember(m => m.DateTo, opt => opt.MapFrom(input => input.DateTo)).ReverseMap();

            CreateMap<DataFinancialYear, CreateOrUpdateDataFinancialYearDto>().ForMember(m => m.Id, opt => opt.MapFrom(input => input.Id))
                .ForMember(m => m.Name, opt => opt.MapFrom(input => input.Name))
                .ForMember(m => m.DateFrom, opt => opt.MapFrom(input => input.DateFrom))
                .ForMember(m => m.DateTo, opt => opt.MapFrom(input => input.DateTo)).ReverseMap();
        }
    }
}