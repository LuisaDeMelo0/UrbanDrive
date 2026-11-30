# Planejamento e Resultado - Sprint 4

## A. Identificação
* **Grupo:** UrbanDrive
* **Integrantes:** Luísa, Gustavo, Marcus, Vinicius
* **Número da sprint:** 4
* **Período:** 23/11/2026 a 29/11/2026
* **Responsável pelo acompanhamento:** Luísa de Melo

## B. Objetivo da sprint
Consolidar a arquitetura do UrbanDrive por meio de abstração e interfaces, concluindo uma versão integrada e executável do sistema, que demonstre os conceitos de POO exigidos no trabalho.

## C. Itens selecionados do Product Backlog
| ID | Requisito ou item | Prioridade | Justificativa |
|---|---|---|---|
| RF08 | Relatórios (interface `IImprimivel` com `GerarRelatorio()`) | Alta | Gerar representações textuais das entidades por meio de contrato comum. |
| RF09 | Recursos elétricos (`IEletrico`, `CarroEletrico` e recarga do `Patinete`) | Alta | Representar veículos elétricos e recarga por meio de interface comum. |
| RF10 | Consulta e apresentação (cadastro e consulta de veículos no console) | Alta | Disponibilizar operações integradas na aplicação de console. |
| - | Abstração: transformar `Veiculo` em classe abstrata | Alta | Consolidar a hierarquia de veículos. |
| - | Integração, testes finais e documentação final | Média | Concluir a versão integrada e os entregáveis da sprint. |

## D. Planejamento das tarefas
| ID | Tarefa | Item relacionado | Responsável | Estimativa de esforço |
|---|---|---|---|---|
| T17 | Criar a interface `IEletrico` com `Recarregar()` | RF09 | Luísa | 0,5h |
| T18 | Implementar `CarroEletrico`, herdando de `Carro` | RF09 | Luísa | 1h |
| T19 | Aplicar `IEletrico` ao `Patinete` | RF09 | Luísa | 0,5h |
| T20 | Adicionar ao `Program.cs` a opção 9 | RF09 | Luísa | 0,1h |
| T21 | Atualizar o diagrama com `IEletrico` e `CarroEletrico` | RF09 | Luísa | 0,5h |
| T22 | Confirmar `Veiculo` abstrata e ajustar a aplicação | Abstração | Luísa | 0,5h |
| T23 | Criar `IImprimivel` com `GerarRelatorio()` | RF08 | Grupo | 0,5h |
| T24 | Implementar `IImprimivel` nas entidades | RF08 | Grupo | 1h |
| T25 | Integrar consulta e cadastro no console | RF10 | Grupo | 1h |
| T26 | Integrar componentes e demonstrar polimorfismo | RF05, RF10 | Grupo | 1h |
| T27 | Executar testes finais e registrar evidências | Todos | Grupo | 1h |
| T28 | Atualizar o Product Backlog | Todos | Grupo | 0,5h |
| T29 | Elaborar o diagrama de classes final | Todos | Grupo | 0,5h |
| T30 | Escrever documentação de instalação e execução | Todos | Grupo | 0,5h |
| T31 | Preparar a apresentação do sistema | Todos | Grupo | 1h |
| T32 | Escrever o relatório final | Todos | Grupo | 1h |

## E. Critérios de aceitação
* `Veiculo` deve ser abstrata e não pode ser instanciada diretamente.
* `IImprimivel` deve declarar `GerarRelatorio()`, e as entidades escolhidas devem implementá-la.
* `IEletrico` deve declarar `Recarregar()`.
* `CarroEletrico` deve herdar de `Carro` e implementar `IEletrico`.
* `Patinete` deve continuar `sealed` e implementar `IEletrico`.
* O nível da bateria deve aceitar valores entre 0 e 100.
* `Recarregar()` deve levar o nível da bateria a 100%.
* O aluguel do `CarroEletrico` deve acrescentar R$ 15,00.
* Um conjunto de objetos `IEletrico` deve poder ser recarregado pelo mesmo comando.
* O console deve permitir cadastro, consulta e demonstração de cálculos polimórficos.
* O sistema deve compilar e executar, com documentação disponível.

## F. Entregáveis previstos
* Código-fonte integrado e aplicação executável.
* Diagrama de classes final.
* Product Backlog atualizado.
* Evidências de testes finais.
* Documentação de instalação e execução.
* Apresentação demonstrando o funcionamento.
* Relatório final com evolução das sprints, decisões e dificuldades.

## G. Resultado da sprint
| Item ou tarefa | Situação | Evidência | Observações |
|---|---|---|---|
| T17 | Concluída | `IEletrico.cs` | Interface integrada aos veículos elétricos. |
| T18 | Concluída | `CarroEletrico.cs` | Implementa herança de `Carro` e recarga elétrica. |
| T19 | Concluída | `Patinete.cs` | Bateria e `Recarregar()` implementados. |
| T20 | Concluída | `Program.cs` | Opção 9 implementada. |
| T21 | Concluída | `diagrama-classes.md` | Diagramas dos recursos elétricos integrados. |
| T22 | Concluída | `Veiculo.cs` | Classe declarada como abstrata. |
| T23 | Concluída | `IImprimivel.cs` | Contrato `GerarRelatorio()` criado. |
| T24 | Concluída | Entidades | Veículo, frota, motorista e locação implementam o contrato. |
| T25 | Concluída | `Program.cs` | Menu integrado com cadastro e consultas. |
| T26 | Concluída | `Locacao.cs` e `Program.cs` | Componentes integrados e polimorfismo demonstrado. |
| T27 | Concluída | `docs/testes.md` | Cenários válidos e inválidos registrados. |
| T28 | Concluída | `docs/backlog.md` | Requisitos e estados atualizados. |
| T29 | Concluída | `docs/diagrama-classes.md` | Diagrama final consolidado. |
| T30 | Concluída | `README.md` | Instalação, execução e estrutura documentadas. |
| T31 | Em preparação para apresentação | `docs/relatorio-final.md` | Utilizar os documentos e a aplicação para demonstração. |
| T32 | Concluída | `docs/relatorio-final.md` | Evolução, decisões e dificuldades registradas. |

### Testes realizados
| Teste | Resultado |
|---|---|
| Recarga do `CarroEletrico` (20% para 100%) | Aprovado |
| Recarga do `Patinete` (10% para 100%) | Aprovado |
| Aluguel de 3 dias do `CarroEletrico` (R$ 345,00) | Aprovado |
| Criação de `CarroEletrico` com bateria acima de 100 | Aprovado |
| Locação com CNH válida e vencida | Aprovado |
| Polimorfismo entre carro e patinete | Aprovado |

## H. Retrospectiva
1. **O que funcionou bem?**
    A abstração e as interfaces permitiram integrar comportamentos comuns sem duplicar implementações.

2. **Quais foram as principais dificuldades?**
    Manter os documentos sincronizados com alterações realizadas em arquivos diferentes e registrar evidências durante o desenvolvimento.

3. **O planejamento foi adequado ao esforço necessário?**
    Sim. As tarefas técnicas foram concluídas, e a documentação final consolidou os resultados das sprints anteriores.

4. **O que deverá ser melhorado na próxima sprint?**
    Criar testes automatizados, manter documentação atualizada junto a cada alteração e usar Pull Requests para todas as tarefas.
