using AutoMapper;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Mappings;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Entities;

namespace KanziSozluk.Application.EntryLikes.Queries.Dtos
{
    public class EntryLikeDto : BaseDto, IMapFrom<EntryLike>
    {
        public bool IsUpvote { get; set; }
        public long EntryId { get; set; }

        public string CreatedAtTxt { get; set; }
        public string VoteTxt { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<EntryLike, EntryLikeDto>()
                .ForMember(dest => dest.CreatedAtTxt, opt =>
                    opt.MapFrom(c => c.CreatedAt.ToPrivateDateString(true)))
                .ForMember(dest => dest.VoteTxt, opt => 
                    opt.MapFrom(c=>c.IsUpvote.ToBoolTrString()));
        }
    }
}
