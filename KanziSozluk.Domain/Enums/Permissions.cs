using System.ComponentModel;

namespace KanziSozluk.Domain.Enums
{
    public enum UserPermission
    {
        [Description("Admin")]
        Admin = 0,
        [Description("Başlık Açabilir")]
        CanOpenTopic = 1,
        [Description("Yazı Girebilir")]
        CanWriteEntry = 2,
        [Description("Beğeni Yapabilir")]
        CanLike = 3,
    }
}
