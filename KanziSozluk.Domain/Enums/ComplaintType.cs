namespace KanziSozluk.Domain.Enums
{
    using System.ComponentModel;

    public enum ComplaintType
    {
        [Description("Spam veya Sahte İçerik")]
        SpamOrFakeContent = 1,
        [Description("Taciz veya Zorbalık")]
        HarassmentOrBullying = 2,
        [Description("Nefret Söylemi veya Ayrımcılık")]
        HateSpeechOrDiscrimination = 3,
        [Description("Müstehcen veya Uygunsuz İçerik")]
        ExplicitOrInappropriateContent = 4,
        [Description("Şiddet veya Tehdit")]
        ViolenceOrThreat = 5,
        [Description("Telif Hakkı İhlali")]
        CopyrightInfringement = 6,
        [Description("Gizlilik İhlali")]
        PrivacyViolation = 7,
        [Description("Kişisel Bilgilerin Yayılması")]
        PersonalInformationLeak = 8,
        [Description("Dolandırıcılık veya Aldatma")]
        FraudOrScam = 9,
        [Description("Kimlik Taklidi veya Sahte Hesap")]
        ImpersonationOrFakeAccount = 10,
        [Description("Kendine Zarar Verme veya İntihar Tehdidi")]
        SelfHarmOrSuicideThreat = 11,
        [Description("Uyuşturucu veya Yasaklı Maddeler")]
        DrugsOrIllegalSubstances = 12,
        [Description("Şiddet İçeren veya Zararlı Paylaşım")]
        HarmfulOrViolentContent = 13,
        [Description("Uygunsuz Reklam veya Tanıtım")]
        InappropriateAdvertisement = 14,
        [Description("Diğer")]
        Other = 15
    }

}
