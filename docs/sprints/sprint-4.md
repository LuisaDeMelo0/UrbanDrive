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
| RF08 | Relatórios (interface `IImprimivel` com `GerarRelatorio()`) | Alta | Gerar representações textuais das entidades por meio de um contrato comum de comportamento. |
| RF09 | Recursos elétricos (interface `IEletrico`, `CarroEletrico` e recarga do `Patinete`) | Alta | Representar os veículos elétricos e suas operações de recarga por meio de uma interface comum. |
| RF10 | Consulta e apresentação (cadastro e consulta de veículos no console) | Alta | Disponibilizar as operações do sistema na aplicação de console. |
| - | Abstração: transformar `Veiculo` em classe abstrata | Alta | Consolidar a hierarquia de veículos. |
| - | Integração, testes finais e documentação final | Média | Concluir a versão integrada do sistema e os entregáveis da sprint. |

## D. Planejamento das tarefas
| ID | Tarefa | Item relacionado | Responsável | Estimativa de esforço |
|---|---|---|---|---|
| T17 | Criar a interface `IEletrico` com o método `Recarregar()` | RF09 | Luísa | 0,5h |
| T18 | Implementar a classe `CarroEletrico`, herdando de `Carro` e implementando `IEletrico` | RF09 | Luísa | 1h |
| T19 | Aplicar `IEletrico` à classe `Patinete` | RF09 | Luísa | 0,5h |
| T20 | Adicionar ao `Program.cs` a opção 9 do menu (demonstração dos veículos elétricos) | RF09 | Luísa | 0,1h |
| T21 | Atualizar o diagrama de classes com `IEletrico` e `CarroEletrico` | RF09 | Luísa | 0,5h |
| T22 | Transformar `Veiculo` em classe abstrata e ajustar o `Program.cs` | Abstração | A preencher | A preencher |
| T23 | Criar a interface `IImprimivel` com o método `GerarRelatorio()` | RF08 | A preencher | A preencher |
| T24 | Implementar `IImprimivel` nas entidades escolhidas pelo grupo | RF08 | A preencher | A preencher |
| T25 | Implementar cadastro e consulta de veículos na aplicação de console | RF10 | A preencher | A preencher |
| T26 | Integrar os componentes das sprints anteriores e demonstrar os cálculos polimórficos | RF05, RF10 | A preencher | A preencher |
| T27 | Executar os testes finais e registrar as evidências | Todos | A preencher | A preencher |
| T28 | Atualizar o Product Backlog | Todos | A preencher | A preencher |
| T29 | Elaborar o diagrama de classes final | Todos | A preencher | A preencher |
| T30 | Escrever a documentação de instalação e execução | Todos | A preencher | A preencher |
| T31 | Preparar a apresentação do sistema | Todos | A preencher | A preencher |
| T32 | Escrever o relatório final (evolução das sprints, decisões e dificuldades) | Todos | A preencher | A preencher |

## E. Critérios de aceitação
* `Veiculo` deve ser abstrata e não pode ser instanciada diretamente.
* `IImprimivel` deve declarar o método `GerarRelatorio()`, e as entidades escolhidas pelo grupo devem implementá-la.
* `IEletrico` deve declarar o método `Recarregar()`.
* `CarroEletrico` deve herdar de `Carro` e implementar `IEletrico`.
* `Patinete` deve continuar `sealed` e implementar `IEletrico`.
* O nível da bateria de `CarroEletrico` e de `Patinete` deve aceitar apenas valores entre 0 e 100.
* `Recarregar()` deve levar o nível da bateria a 100%.
* O aluguel do `CarroEletrico` deve ser o aluguel do `Carro` acrescido de uma taxa fixa de recarga de R$ 15,00 (para diária de R$ 100,00 e 3 dias: R$ 345,00).
* Um conjunto de objetos `IEletrico` deve poder ser recarregado pelo mesmo comando, independentemente de ser carro ou patinete.
* O console deve permitir cadastrar e consultar veículos e demonstrar os cálculos polimórficos.
* O sistema deve compilar e executar, com a documentação de instalação e execução disponível.

## F. Entregáveis previstos
* Código-fonte integrado e aplicação executável.
* Diagrama de classes final.
* Product Backlog atualizado.
* Evidências de testes finais.
* Documentação de instalação e execução.
* Apresentação demonstrando o funcionamento do sistema.
* Relatório final com a evolução das sprints, as principais decisões e as dificuldades encontradas.

## G. Resultado da sprint
| Item ou tarefa | Situação | Evidência | Observações |
|---|---|---|---|
| T17 | Concluída | `IEletrico.cs` | Desenvolvida na branch `feature/ieletrico` e integrada à `main`. |
| T18 | Concluída | `CarroEletrico.cs` | Desenvolvida na branch `feature/ieletrico` e integrada à `main`. |
| T19 | Concluída | `Patinete.cs` | Acrescentados nível de bateria e `Recarregar()`. |
| T20 | Concluída | `Program.cs` | Opção 9 acrescentada. |
| T21 | Concluída | `diagrama-classes.md` | Diagrama atualizado. |
| T22 | A preencher | A preencher | A preencher |
| T23 | A preencher | A preencher | A preencher |
| T24 | A preencher | A preencher | A preencher |
| T25 | A preencher | A preencher | A preencher |
| T26 | A preencher | A preencher | A preencher |
| T27 | A preencher | A preencher | A preencher |
| T28 | A preencher | A preencher | A preencher |
| T29 | A preencher | A preencher | A preencher |
| T30 | A preencher | A preencher | A preencher |
| T31 | A preencher | A preencher | A preencher |
| T32 | A preencher | A preencher | A preencher |

### Testes realizados
| Teste | Resultado |
|---|---|
| Recarga do `CarroEletrico` (20% para 100%) | A confirmar |
| Recarga do `Patinete` (10% para 100%) | A confirmar |
| Aluguel de 3 dias do `CarroEletrico` (R$ 345,00) | A confirmar |
| Criação de `CarroEletrico` com bateria acima de 100 | A confirmar |

## H. Retrospectiva
1. **O que funcionou bem?**
    A preencher

2. **Quais foram as principais dificuldades?**
    A preencher

3. **O planejamento foi adequado ao esforço necessário?**
    A preencher

4. **O que deverá ser melhorado na próxima sprint?**
    A preencher
