using KanziSozluk.Domain.Base;

namespace KanziSozluk.Domain.Entities
{
    public class EntryLike : BaseEntity
    {
        public bool IsUpvote { get; set; }

        public long EntryId { get; set; }

        public Entry Entry { get; set; }
    }
}
