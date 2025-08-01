using System;
using AutoMapper;
using WhatsappBusiness.CloudApi.Webhook;
using Profile = AutoMapper.Profile;


namespace WhatsappBusiness.CloudApi.Database
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<TextMessage, TextMessageEntity>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.From))
                .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.Text.Body))
                .ForMember(dest => dest.Timestamp, opt => opt.MapFrom(src => src.Timestamp))
                .ForMember(dest => dest.WaId, opt => opt.MapFrom(src => src.From))
                .ForMember(dest => dest.WamId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Direction, opt => opt.Ignore())
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type))
                .ForMember(dest => dest.EntryId, opt => opt.Ignore())
                .ForMember(dest => dest.MessageId, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.ConversationId, opt => opt.Ignore());
        }
    }
}
