using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KanziSozluk.Application.Common.Enums
{
    public enum DomainEnums
    {
        [Description("Dosya Dizinleri")]
        FileRoot = 1,
        [Description("Cinsiyetler")]
        Gender,
        [Description("Kullanıcı İzinleri")]
        UserPermissions,
        [Description("Başlık Durumu")]
        TopicStatus,
        [Description("Yazı Durumu")]
        EntryStatus,
        [Description("Başlık Kategorisi Durumu")]
        TopicCategoryStatus,
    }
}
