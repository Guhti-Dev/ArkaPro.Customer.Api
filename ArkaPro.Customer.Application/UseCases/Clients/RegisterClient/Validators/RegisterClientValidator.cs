using FluentValidation;
using ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Contracts;

namespace ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Validators;

public class RegisterClientValidator : AbstractValidator<RegisterClientCommand>
{
    public RegisterClientValidator()
    {
        RuleFor(x => x.BusinessId)
            .NotEmpty().WithMessage("BusinessId é obrigatório");

        RuleFor(x => x.OperationalUnitId)
            .NotEmpty().WithMessage("OperationalUnitId é obrigatório");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MaximumLength(200);

        RuleForEach(x => x.Documents)
            .ChildRules(doc =>
            {
                doc.RuleFor(d => d.Number).NotEmpty().WithMessage("Número do documento é obrigatório");
            });

        RuleForEach(x => x.Contacts)
            .ChildRules(contact =>
            {
                contact.RuleFor(c => c.Value).NotEmpty().WithMessage("Valor do contato é obrigatório");
            });
    }
}
