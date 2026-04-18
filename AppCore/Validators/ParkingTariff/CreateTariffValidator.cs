using AppCore.DTOs;
using FluentValidation;

public class CreateTariffValidator : AbstractValidator<CreateTariffDto>
{
    public CreateTariffValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nazwa taryfy jest wymagana.")
            .MaximumLength(50).WithMessage("Nazwa taryfy nie może przekraczać 50 znaków.")
            .Matches(@"^[\p{L}0-9\s\-]+$").WithMessage("Nazwa taryfy zawiera niedozwolone znaki.");

        RuleFor(x => x.FreeParkingDuration)
            .GreaterThanOrEqualTo(TimeSpan.Zero).WithMessage("Czas darmowego parkowania nie może być ujemny.")
            .LessThan(TimeSpan.FromHours(24)).WithMessage("Czas darmowego parkowania musi być krótszy niż 24 godziny.");

        RuleFor(x => x.HourlyRate)
            .GreaterThan(0m).WithMessage("Stawka godzinowa musi być większa od zera.")
            .LessThanOrEqualTo(10_000m).WithMessage("Stawka godzinowa nie może przekraczać 10 000.");

        RuleFor(x => x.DailyMaxRate)
            .GreaterThan(0m).WithMessage("Maksymalna stawka dzienna musi być większa od zera.")
            .GreaterThanOrEqualTo(x => x.HourlyRate).WithMessage("Maksymalna stawka dzienna nie może być niższa od stawki godzinowej.")
            .LessThanOrEqualTo(100_000m).WithMessage("Maksymalna stawka dzienna nie może przekraczać 100 000.");
    }
}
