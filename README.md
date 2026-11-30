# UrbanDrive

Aplicação de console em C# para demonstrar os conceitos de programação orientada a objetos em um sistema de gestão de mobilidade urbana.

## Objetivo

O UrbanDrive representa veículos, motoristas, CNHs, frotas e locações. O projeto demonstra encapsulamento, composição, agregação, membros estáticos, herança, sobrescrita, sobrecarga, polimorfismo, abstração e interfaces.

## Requisitos

- SDK do .NET 9.0 ou versão compatível
- Windows, Linux ou macOS com terminal integrado
- Git opcional para obter o repositório

A versão exigida corresponde ao `TargetFramework` configurado em `src/UrbanDrive.Models/UrbanDrive.csproj`.

## Executar

Na raiz do repositório:

```powershell
dotnet run --project .\src\UrbanDrive.Models\UrbanDrive.csproj
```

Ou:

```powershell
cd .\src\UrbanDrive.Models
dotnet run
```

O comando `dotnet run` na raiz não encontra o projeto, pois o arquivo `.csproj` está em `src/UrbanDrive.Models`.

## Menu

A aplicação oferece opções para:

1. Mostrar o veículo atual
2. Criar um veículo com uma placa informada
3. Alterar a placa do veículo atual
4. Exibir os veículos da frota
5. Exibir as configurações estáticas do sistema
6. Exibir motorista e CNH
7. Testar os comportamentos da classe `Carro`
8. Comparar polimorfismo entre `Carro` e `Patinete`
9. Testar recarga e aluguel de veículos elétricos
10. Criar locações e validar CNH, veículos e quantidade de dias
0. Encerrar a aplicação

## Regras principais

- Placas, nomes, categorias e peças de manutenção não podem estar vazios.
- Quantidade de portas, autonomia e dias de locação devem ser maiores que zero.
- O nível de bateria deve estar entre 0 e 100.
- `Carro` aplica uma taxa de serviço configurada em `ConfiguradorSistema`.
- `Patinete` concede 10% de desconto para locações de três ou mais dias.
- `CarroEletrico` aplica a taxa adicional fixa de recarga de R$ 15,00.
- Locações com carro exigem CNH válida.
- `Locacao` rejeita motorista, veículo ou quantidade de dias inválidos.

## Estrutura

```text
src/
  UrbanDrive.Models/
    Entities/
    Interfaces/
docs/
  sprints/
  diagrama-classes.md
  backlog.md
```

## Compilar

```powershell
dotnet build .\src\UrbanDrive.Models\UrbanDrive.csproj
```

## Executar os testes manuais

Os testes finais podem ser executados pelas opções 7, 8, 9 e 10 do menu. Os cenários registrados estão em `docs/testes.md`.

## Documentação

- [Product Backlog](docs/backlog.md)
- [Diagrama de classes](docs/diagrama-classes.md)
- [Regras de negócio](docs/regras-de-negocio.md)
- [Registro de testes](docs/testes.md)
- [Planejamento das sprints](docs/sprints/)
- [Relatório final](docs/relatorio-final.md)
