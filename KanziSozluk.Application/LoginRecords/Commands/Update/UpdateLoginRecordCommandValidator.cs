using FluentValidation;

namespace KanziSozluk.Application.LoginRecords.Commands.Update
{
    public class UpdateLoginRecordCommandValidator : AbstractValidator<UpdateLoginRecordCommand>
    {
        public UpdateLoginRecordCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotNull()
                .WithMessage("Güncellenecek giriş kaydı seçilmelidir.");
            RuleFor(c => c.IpAddress)
                .NotEmpty()
                .WithMessage("IP Adresi boş olamaz.")
                .Length(1, 45)
                .WithMessage("IP adresi [1-45] karakter aralığından oluşmak zorundadır.");
            RuleFor(c => c.Country)
                .MaximumLength(500)
                .WithMessage("Ülke max [500] karakter aralığından oluşmak zorundadır.");
            RuleFor(c => c.CountryCode)
                .MaximumLength(50)
                .WithMessage("Ülke kodu max [50] karakter aralığından oluşmak zorundadır.");
            RuleFor(c => c.Region)
                .MaximumLength(500)
                .WithMessage("Bölge max [500] karakter aralığından oluşmak zorundadır.");
            RuleFor(c => c.RegionName)
                .MaximumLength(500)
                .WithMessage("Bölge adı max [500] karakter aralığından oluşmak zorundadır.");
            RuleFor(c => c.City)
                .MaximumLength(500)
                .WithMessage("Şehir max [500] karakter aralığından oluşmak zorundadır.");
            RuleFor(c => c.Zip)
                .MaximumLength(70)
                .WithMessage("Posta kodu max [70] karakter aralığından oluşmak zorundadır.");
            RuleFor(x => x.Lat)
                .Must(value => IsValidPrecision(value, 10, 6))
                .WithMessage("Enlem değeri virgülden önce 10, virgülden sonra 6 basamak alabilir.");
            RuleFor(x => x.Lon)
                .Must(value => IsValidPrecision(value, 10, 6))
                .WithMessage("Boylam değeri virgülden önce 10, virgülden sonra 6 basamak alabilir.");
            RuleFor(c => c.Timezone)
                .MaximumLength(500)
                .WithMessage("Zaman dilimi alanı max [500] karakter aralığından oluşmak zorundadır.");
            RuleFor(c => c.Isp)
                .MaximumLength(500)
                .WithMessage("İnternet servis sağlayıcısı alanı max [500] karakter aralığından oluşmak zorundadır.");
            RuleFor(c => c.Org)
                .MaximumLength(500)
                .WithMessage("Alt servis sağlayıcısı alanı max [500] karakter aralığından oluşmak zorundadır.");
            RuleFor(c => c.As)
                .MaximumLength(500)
                .WithMessage("Otonom sistem alanı max [500] karakter aralığından oluşmak zorundadır.");
            RuleFor(c => c.OperatingSystem)
                .MaximumLength(500)
                .WithMessage("İşletim sistemi alanı max [100] karakter aralığından oluşmak zorundadır.");
            RuleFor(c => c.Message)
                .MaximumLength(100)
                .WithMessage("Mesaj alanı max [500] karakter aralığından oluşmak zorundadır.");
        }

        private bool IsValidPrecision(double value, int totalDigits, int decimalPlaces)
        {
            var str = value.ToString("G17", System.Globalization.CultureInfo.InvariantCulture);

            var parts = str.Split('.');
            var integerLength = parts[0].Replace("-", "").Length;
            var decimalLength = parts.Length > 1 ? parts[1].Length : 0;

            return (integerLength + decimalLength) <= totalDigits && decimalLength <= decimalPlaces;
        }
    }
}
