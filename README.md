# ArkaPro.Customer.Api

Pessoas, usuários, clientes, perfil e sessão do app.

Parte da quebra do antigo monólito `arkapro-api`. Banco próprio `ARKAPRO_CUSTOMER`; mesmos ids e nomes de tabela do banco principal.

## Tabelas
PESSOA, ENDERECO, CONTATO, DOCUMENTO, PESSOA_ENDERECO, PESSOA_CONTATO, PESSOA_DOCUMENTO, CLIENTE (CD_EMPRESA → Business), CLIENTE_UNIDADE_OPERACIONAL (CD_UNIDADE_OPERACIONAL → Business), USUARIO.

Relações com outro domínio guardam só o `CD_` (sem FK) e são buscadas por HTTP nas rotas `internal/*` (cabeçalho `X-Api-Key`).

## Fala com
- Business (`Business:*`): unidade → empresa (com cache) e unidades do usuário.
- Recebe de Business, Order e Financial (`*:InboundApiKey`).

## Rodar local
```bash
dotnet run --project ArkaPro.Customer.Api --urls http://localhost:5220
```
A migration roda na subida (`Database:MigrateOnStartup`).

## Importação (uma vez)
Com `Import:MainConnection` apontando para o banco principal (`arkapro`), a primeira subida copia a parte deste domínio numa transação, confere as contagens de origem e destino e grava a linha em `IMPORTACAO`. Nas próximas subidas não faz nada. Se o banco já tiver dados sem a linha em `IMPORTACAO`, recusa e para.

## Produção
Imagem `guuhti/arkapro-customer-api` (`./publicar.sh customer-api`), container `arkapro-customer-api`, env em `docker/vps/.env.customer`.

## App.Api
Com `App:InboundApiKey`, o App.Api chama `POST internal/users` (cadastro da conta: pessoa, usuário, CPF e endereço), `GET internal/app/users/{id}` e `GET internal/app/documents/exists`. A sessão (`api/session`) devolve `hasOrganization: false` quando a conta ainda não tem organização.
