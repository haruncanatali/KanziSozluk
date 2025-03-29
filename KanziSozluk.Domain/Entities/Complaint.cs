using KanziSozluk.Domain.Base;
using KanziSozluk.Domain.Enums;

namespace KanziSozluk.Domain.Entities
{
    public class Complaint : BaseEntity
    {
        public ComplaintStatus ComplaintStatus { get; set; }
        public ComplaintType ComplaintType { get; set; }
        public string Content { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public long? UserId { get; set; }
        public long? EntryId { get; set; }
    }
}
