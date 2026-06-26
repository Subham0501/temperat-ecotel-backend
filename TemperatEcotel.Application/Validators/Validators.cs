using FluentValidation;
using TemperatEcotel.Application.DTOs;

namespace TemperatEcotel.Application.Validators
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Full Name is required.");
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("A valid Email is required.");
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6).WithMessage("Password must be at least 6 characters.");
        }
    }

    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("A valid Email is required.");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required.");
        }
    }

    public class CreateBookingDtoValidator : AbstractValidator<CreateBookingDto>
    {
        public CreateBookingDtoValidator()
        {
            RuleFor(x => x.CheckInDate).NotEmpty().WithMessage("Check-in date is required.");
            RuleFor(x => x.CheckOutDate).NotEmpty().WithMessage("Check-out date is required.");
            RuleFor(x => x.GuestName).NotEmpty().WithMessage("Guest Name is required.");
            RuleFor(x => x.GuestEmail).NotEmpty().EmailAddress().WithMessage("A valid Guest Email is required.");
            RuleFor(x => x.RoomIds).NotEmpty().WithMessage("At least one Room must be selected.");
        }
    }
}
