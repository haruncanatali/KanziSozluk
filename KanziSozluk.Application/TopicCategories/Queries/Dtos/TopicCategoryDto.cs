using AutoMapper;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Mappings;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;
using KanziSozluk.Domain.Enums;

namespace KanziSozluk.Application.TopicCategories.Queries.Dtos
{
    public class TopicCategoryDto : BaseDto, IMapFrom<TopicCategory>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public TopicCategoryStatus Status { get; set; }
        public string StatusTxt { get; set; }
        public string CreatedAtTxt { get; set; }
        public string UpdatedTxt { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<TopicCategory, TopicCategoryDto>()
                .ForMember(dest => dest.StatusTxt, opt => 
                    opt.MapFrom(c=>c.Status.GetDescription()))
                .ForMember(dest => dest.CreatedAtTxt, opt => 
                    opt.MapFrom(c=>c.CreatedAt.ToPrivateDateString(true)))
                .ForMember(dest => dest.UpdatedTxt, opt => 
                    opt.MapFrom(c=>c.UpdatedAt.ToPrivateNullableDateString(true)));
        }
    }
}
