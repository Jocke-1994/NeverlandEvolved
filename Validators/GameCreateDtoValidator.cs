using FluentValidation;
using NeverlandEvolved.DTOs;

namespace NeverlandEvolved.Validators
{
    public class GameCreateDtoValidator : AbstractValidator<GameCreateDto>
    {
        public GameCreateDtoValidator() 
        {
            RuleFor(g => g.Title)
                .NotEmpty().WithMessage("Titeln får inte vara tom.")
                .MaximumLength(100).WithMessage("Titeln får inte vara längre än 100 tecken.");

            RuleFor(g => g.Genre)
                .NotEmpty().WithMessage("Genre måste fyllas i.");
            RuleFor(g => g.Status)
                .IsInEnum().WithMessage("Ogiltig status.");


        }
    }
}
