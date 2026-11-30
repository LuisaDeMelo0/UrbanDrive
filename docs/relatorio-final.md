# Relatório Final - UrbanDrive

## 1. Visão geral

O UrbanDrive é uma aplicação de console desenvolvida em C# para representar um sistema de gestão de mobilidade urbana. Durante quatro sprints, o projeto evoluiu de uma entidade básica até uma hierarquia integrada de veículos, locações, interfaces e demonstrações polimórficas.

## 2. Evolução das sprints

### Sprint 1 - Modelagem inicial e encapsulamento

Foi criado o projeto C#, a classe base `Veiculo`, propriedades públicas, atributos privados e validação da placa. Também foi implementada a demonstração inicial pelo console.

### Sprint 2 - Relacionamentos e membros estáticos

Foram implementadas as classes `Motorista`, `CNH`, `Frota` e `ConfiguradorSistema`. A relação Motorista-CNH representa composição, enquanto Frota-Veículo representa agregação. O configurador utiliza membros estáticos para compartilhamento de dados.

### Sprint 3 - Herança, sobrescrita e polimorfismo

Foram implementadas `Carro` e `Patinete`, sobrescrita de `CalcularAluguel`, sobrecarga de manutenção e regras específicas de aluguel. Foi demonstrado o uso da mesma referência `Veiculo` para comportamentos diferentes.

### Sprint 4 - Abstração e interfaces

`Veiculo` passou a ser abstrata. Foi criada `IImprimivel` para relatórios textuais e `IEletrico` para recarga. `CarroEletrico` e `Patinete` implementaram os comportamentos elétricos. A aplicação foi integrada para consultar veículos, testar recargas e criar locações.

## 3. Decisões técnicas

- A classe `Veiculo` concentra dados e comportamentos comuns.
- Classes específicas sobrescrevem regras de aluguel.
- `IImprimivel` padroniza relatórios das entidades.
- `IEletrico` permite tratar carros elétricos e patinetes por meio de um contrato comum.
- `Locacao` mantém a associação com motorista e veículo e calcula o valor total usando polimorfismo.
- Exceções `ArgumentException` e `ArgumentNullException` informam dados inválidos.

## 4. Dificuldades

As principais dificuldades foram alinhar trabalho direto na branch principal, manter documentação sincronizada com o código e registrar evidências durante as primeiras sprints. Essas dificuldades foram reduzidas pela atualização final do backlog, diagramas e documentação.

## 5. Conclusão

A implementação atende aos requisitos funcionais propostos e demonstra os principais conceitos de POO definidos no trabalho: encapsulamento, relacionamentos, membros estáticos, herança, sobrecarga, sobrescrita, polimorfismo, abstração e interfaces.

## 6. Trabalho dos integrantes

Os registros históricos e a divisão de responsabilidades estão disponíveis nos documentos das sprints. Cada integrante deve apresentar na demonstração as partes pelas quais foi responsável e justificar suas decisões.
