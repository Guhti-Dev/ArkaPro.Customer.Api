using FluentValidation;
using ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Contracts;
using ArkaPro.Customer.Domain.Interfaces;

namespace ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Validators;

public class RegisterClientValidator : AbstractValidator<RegisterClientCommand>
{
    public const string DuplicatedMessage = "Já existe um cliente com este documento nesta empresa";

    public RegisterClientValidator(IDocumentRepository documents)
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

        // Cliente único por empresa (o mesmo CPF pode ser cliente de outra empresa, ou ser usuário)
        RuleForEach(x => x.Documents)
            .MustAsync(async (command, doc, ct) => string.IsNullOrWhiteSpace(doc.Number)
                || !await documents.ClientDocumentExistsAsync(command.BusinessId, doc.Number, null, ct))
            .WithMessage(DuplicatedMessage);

        RuleForEach(x => x.Contacts)
            .ChildRules(contact =>
            {
                contact.RuleFor(c => c.Value).NotEmpty().WithMessage("Valor do contato é obrigatório");
            });
    }
}
