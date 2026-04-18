using AppCore.DTOs;
using FluentValidation;

public class CameraCaptureValidator : AbstractValidator<CameraCaptureDto>
{
    public CameraCaptureValidator()
    {
        RuleFor(x => x.LicensePlate)
            .NotEmpty().WithMessage("Numer rejestracyjny jest wymagany.")
            .Length(4, 10).WithMessage("Numer rejestracyjny musi mieć od 4 do 10 znaków.")
            .Matches(@"^[A-Z0-9\s\-]+$").WithMessage("Numer rejestracyjny może zawierać tylko wielkie litery, cyfry, spacje i myślniki.");

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("Marka pojazdu jest wymagana.")
            .MaximumLength(50).WithMessage("Marka nie może przekraczać 50 znaków.")
            .Matches(@"^[\p{L}0-9\s\-]+$").WithMessage("Marka zawiera niedozwolone znaki.");

        RuleFor(x => x.Color)
            .NotEmpty().WithMessage("Kolor pojazdu jest wymagany.")
            .MaximumLength(30).WithMessage("Kolor nie może przekraczać 30 znaków.")
            .Matches(@"^[\p{L}\s\-]+$").WithMessage("Kolor zawiera niedozwolone znaki.");

        RuleFor(x => x.GateName)
            .NotEmpty().WithMessage("Nazwa bramki jest wymagana.")
            .MaximumLength(20).WithMessage("Nazwa bramki nie może przekraczać 20 znaków.")
            .Matches(@"^[\p{L}\s\-]+$").WithMessage("Nazwa bramki zawiera niedozwolone znaki.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Typ przejazdu musi być jedną z wartości: Entry, Exit.");

        When(x => x.ImagePath is not null, () =>
        {
            RuleFor(x => x.ImagePath!)
                .NotEmpty().WithMessage("Ścieżka do obrazu nie może być pustym ciągiem znaków.")
                .MaximumLength(260).WithMessage("Ścieżka do obrazu nie może przekraczać 260 znaków.");
        });
    }
}
