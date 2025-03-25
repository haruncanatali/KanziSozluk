using KanziSozluk.Domain.Base;

namespace KanziSozluk.Domain.Entities
{
    public class EntryLike : BaseEntity
    {
        public bool IsUpvote { get; set; }

        public int EntryId { get; set; }

        public Entry Entry { get; set; }
    }
}
