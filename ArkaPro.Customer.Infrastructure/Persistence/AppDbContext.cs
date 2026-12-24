using Microsoft.EntityFrameworkCore;
using ArkaPro.Customer.Domain.Entity.Address;
using ArkaPro.Customer.Domain.Entity.Client;
using ArkaPro.Customer.Domain.Entity.Contact;
using ArkaPro.Customer.Domain.Entity.Document;
using ArkaPro.Customer.Domain.Entity.Person;
using ArkaPro.Customer.Infrastructure.Persistence.Import;

using UserEntity = ArkaPro.Customer.Domain.Entity.User.User;

namespace ArkaPro.Customer.Infrastructure.Persistence;

/// <summary>Banco ARKAPRO_CUSTOMER: pessoas, usuários, clientes e os endereços, contatos e documentos deles.</summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Person> Persons => Set<Person>();
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<ClientOperationalUnit> ClientOperationalUnits => Set<ClientOperationalUnit>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<PersonAddress> PersonAddresses => Set<PersonAddress>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<PersonContact> PersonContacts => Set<PersonContact>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<PersonDocument> PersonDocuments => Set<PersonDocument>();
    public DbSet<ImportRun> ImportRuns => Set<ImportRun>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Nomes de tabelas/colunas em pt-BR (MAIÚSCULAS) — ver DatabaseNames.cs.
        DatabaseNames.Apply(modelBuilder);
    }
}
