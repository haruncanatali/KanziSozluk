using System.ComponentModel;

namespace KanziSozluk.Domain.Enums
{
    public enum UserStatus
    {
        [Description("Aktif")]
        Active = 1,
        [Description("Pasif")]
        Passive
    }

    public enum EntryStatus
    {
        [Description("Aktif")]
        Active = 1,
        [Description("Pasif")]
        Passive
    }

    public enum TopicStatus
    {
        [Description("Aktif")]
        Active = 1,
        [Description("Pasif")]
        Passive
    }

    public enum TopicCategoryStatus
    {
        [Description("Aktif")]
        Active = 1,
        [Description("Pasif")]
        Passive
    }

    public enum ComplaintStatus
    {
        [Description("Beklemede")]
        Pending = 1,
        [Description("Çözüldü")]
        Solved
    }
}
