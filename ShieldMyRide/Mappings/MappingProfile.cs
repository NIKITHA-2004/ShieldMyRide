using AutoMapper;
using ShieldMyRide.Authentication;
using ShieldMyRide.DTOs;
using ShieldMyRide.DTOs.UserDTO;
using ShieldMyRide.Helpers;

namespace ShieldMyRide.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Admin Mapping
            CreateMap<ApplicationUser, AdminDTO>();

            // Customer Mapping (with masking)
            CreateMap<ApplicationUser, CustomerDTO>()
                .ForMember(dest => dest.AadhaarMasked,
                    opt => opt.MapFrom(src => MaskingHelper.MaskAadhaar(src.AadhaarHash)))
                .ForMember(dest => dest.PanMasked,
                    opt => opt.MapFrom(src => MaskingHelper.MaskPan(src.PanHash)));

            // Officer Mapping (with masking)
            CreateMap<ApplicationUser, OfficerDetailDTO>()
                .ForMember(dest => dest.AadhaarMasked,
                    opt => opt.MapFrom(src => MaskingHelper.MaskAadhaar(src.AadhaarHash)))
                .ForMember(dest => dest.PanMasked,
                    opt => opt.MapFrom(src => MaskingHelper.MaskPan(src.PanHash)));
        }
    }
}
