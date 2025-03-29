using FluentValidation;

namespace KanziSozluk.Application.Complaints.Commands.Update
{
    public class UpdateComplaintCommandValidator : AbstractValidator<UpdateComplaintCommand>
    {
        public UpdateComplaintCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotNull()
                .WithMessage("Şikayet seçilmelidir.");
            RuleFor(c => c.ComplaintStatus)
                .NotNull()
                .WithMessage("Şikayet durumu girilmelidir.");
            RuleFor(c => c.ComplaintType)
                .NotNull()
                .WithMessage("Şikayet türü girilmelidir.");
            RuleFor(c => c.Content)
                .NotEmpty()
                .WithMessage("Şikayet açıklaması girilmelidir.")
                .Length(1, 500)
                .WithMessage("Şikayet açıklaması 1-500 karakter aralığında olmalıdır.");
            RuleFor(c => c.Name)
                .NotEmpty()
                .WithMessage("Ad girilmelidir.")
                .Length(1, 75)
                .WithMessage("Ad 1-75 karakter aralığında olmalıdır.");
            RuleFor(c => c.Surname)
                .NotEmpty()
                .WithMessage("Soyad girilmelidir.")
                .Length(1, 75)
                .WithMessage("Soyad 1-75 karakter aralığında olmalıdır.");
            RuleFor(c => c.PhoneNumber)
                .NotEmpty()
                .WithMessage("Telefon girilmelidir.")
                .Length(10, 15)
                .WithMessage("Telefon 10-15 karakter aralığında olmalıdır.");
            RuleFor(c => c.Email)
                .NotEmpty()
                .WithMessage("E-Posta girilmelidir.")
                .Length(1, 100)
                .WithMessage("E-Posta 1-100 karakter aralığında olmalıdır.");
        }
    }
}
