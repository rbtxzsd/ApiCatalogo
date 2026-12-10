# API Catalogo (Projeto de Estudo)

Resumo
- Projeto de estudo: API de catalogo (produtos e categorias).
- Stack: .NET 8, C# 12, Entity Framework Core (MySQL), AutoMapper.
- Padroes: Repository + UnitOfWork, servicos de aplicacao, filtros e middleware personalizados.

Estrutura principal
- `ApiCatalogo/` hospeda a API, controllers, configuracao e composicao de dependencias.
- `ApiCatalogo.App/` contem servicos, contratos de aplicacao, UnitOfWork e perfil de mapeamento.
- `ApiCatalogo.Domain/` contem entidades, DTOs, validacoes e contratos dos repositorios.
- `ApiCatalogo.Infra/` implementa os repositorios, contexto EF Core, migrations e UnitOfWork.
- `ApiCatalogo.CrossCutting/` contem filtros, middleware e logging compartilhado.

Como executar (resumo)
1. Restaurar e compilar:

```
dotnet restore
dotnet build
```

2. Configurar a string de conexao:
- `ApiCatalogo/appsettings.json` contem `DefaultConnection`.
- Configure `DbSecrets:CatalogoDbPassword` via User Secrets, variavel de ambiente ou `appsettings.Development.json`.

3. Migrations:

```
dotnet ef migrations add Initial --project ApiCatalogo.Infra --startup-project ApiCatalogo
dotnet ef database update --project ApiCatalogo.Infra --startup-project ApiCatalogo
```

4. Executar:

```
dotnet run --project ApiCatalogo
```

5. Swagger (em desenvolvimento):
- Acesse `https://localhost:{porta}/swagger`.

Pontos importantes
- AutoMapper: o perfil `ApiCatalogoMappingProfile` esta na camada App.
- Connection string: configure a senha do banco via configuracao segura.
- UnitOfWork: a aplicacao persiste as alteracoes com `SaveChangesAsync()`.
- Logging: o provedor customizado e configurado em `Program.cs`.
- Tratamento de erros: `ApiExceptionFilter` e `ConfigureExceptionHandler()` fornecem tratamento centralizado.

Endpoints (tipicos)
- `GET /api/produtos`
- `GET /api/produtos/{id}`
- `POST /api/produtos`
- `PUT /api/produtos/{id}`
- `DELETE /api/produtos/{id}`
- Mesmo formato para `categorias`.

Melhorias a serem implementadas
- Adicionar validacoes de negocio nos servicos.
- Adicionar testes unitarios e de integracao.
- Padronizar respostas de erro e documentacao Swagger mais completa.
