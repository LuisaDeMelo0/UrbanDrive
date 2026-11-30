# Product Backlog - UrbanDrive

Lista priorizada de requisitos e funcionalidades previstas para o desenvolvimento do sistema de gestão de frota e locação/uso de veículos.

## Requisitos Funcionais

| ID | Requisito / Funcionalidade | Descrição | Prioridade | Sprint Prevista | Status |
|---|---|---|---|---|---|
| **RF01** | Gerenciamento de Veículos | Cadastro e validação básica de veículos (identificador, placa, modelo e valor-base da diária) com encapsulamento. | Alta | Sprint 1 | Concluído |
| **RF02** | Interface de Console Inicial | Menu básico em linha de comando para demonstrar a criação e validação de veículos. | Alta | Sprint 1 | Concluído |
| **RF03** | Gerenciamento de Motoristas e CNH | Cadastro de motoristas vinculados obrigatoriamente a uma CNH (composição). | Alta | Sprint 2 | Concluído |
| **RF04** | Gerenciamento de Frotas | Criação de frotas capazes de agrupar e gerenciar uma coleção de veículos (agregação). | Alta | Sprint 2 | Concluído |
| **RF05** | Configuração Global do Sistema | Componente com membros estáticos para armazenar taxas, parâmetros e contadores compartilhados. | Média | Sprint 2 | Concluído |
| **RF06** | Tipos Específicos de Veículos | Especialização em `Carro`, `Patinete` e `CarroEletrico`, com herança e polimorfismo no cálculo de diárias. | Média | Sprints 3 e 4 | Concluído |
| **RF07** | Registro de Locações | Associação entre motorista, veículo e período de uso, com validação de CNH e cálculo do valor final. | Média | Sprint 3 | Concluído |
| **RF08** | Relatórios e Consultas | Exibição de relatórios da frota, motorista, veículo e locação por meio da interface `IImprimivel`. | Baixa | Sprint 4 | Concluído |
| **RF09** | Recursos Elétricos | Interface `IEletrico`, recarga de veículos elétricos e cálculo da taxa fixa do carro elétrico. | Alta | Sprint 4 | Concluído |
| **RF10** | Consulta e Apresentação no Console | Menu integrado para cadastrar, consultar e demonstrar os comportamentos dos veículos e locações. | Alta | Sprint 4 | Concluído |

## Evidências da evolução

- **Sprint 1:** implementação de `Veiculo`, validação da placa e demonstração pelo console.
- **Sprint 2:** implementação de composição, agregação e membros estáticos.
- **Sprint 3:** implementação de herança, sobrecarga, sobrescrita e polimorfismo.
- **Sprint 4:** implementação de abstração, interfaces `IImprimivel` e `IEletrico`, veículo elétrico e locação.

## Observações de Priorização

- **Alta:** funcionalidades essenciais para o funcionamento e a modelagem dos relacionamentos principais de POO.
- **Média:** regras de negócio complementares e extensões de comportamento.
- **Baixa:** recursos de visualização consolidada e refinamentos finais.
