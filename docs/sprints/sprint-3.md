# Planejamento e Resultado - Sprint 3

## A. Identificação
* **Grupo:** UrbanDrive
* **Integrantes:** Luísa, Gustavo, Marcus, Vinicius
* **Número da sprint:** 3
* **Período:** 15/11/2026 a 22/11/2026
* **Responsável pelo acompanhamento:** Luísa de Melo

## B. Objetivo da sprint
Implementar diferentes comportamentos para as categorias de veículos por meio de herança, sobrescrita, sobrecarga e polimorfismo, evitando duplicação de código e permitindo demonstrar que carros e patinetes calculam o aluguel de formas distintas a partir de uma mesma referência `Veiculo`.

## C. Itens selecionados do Product Backlog
| ID | Requisito ou item | Prioridade | Justificativa |
|---|---|---|---|
| RF02 | Especialização de veículos (`Carro` e `Patinete`) | Alta | Base da hierarquia; as demais funcionalidades da sprint dependem dessas classes. |
| RF05 | Cálculo de locação por tipo de veículo | Alta | Permite demonstrar sobrescrita e polimorfismo, o ponto central da sprint. |
| RF06 | Manutenção de veículos (sobrecarga) | Média | Aplica sobrecarga de métodos com `RealizarManutencao()` e `RealizarManutencao(string pecaSubstituida)`. |
| RF10 | Consulta e apresentação no console | Média | Necessário para demonstrar os comportamentos e gerar evidências de teste. |

## D. Planejamento das tarefas
| ID | Tarefa | Item relacionado | Responsável | Estimativa de esforço |
|---|---|---|---|---|
| T10 | Adicionar `CalcularAluguel(int dias)` e as duas versões de `RealizarManutencao` como métodos `virtual` em `Veiculo` | RF05, RF06 | Luísa | 1h |
| T11 | Implementar classe `Carro` (portas, `base(...)`, sobrescrita de `CalcularAluguel`) | RF02, RF05 | Luísa | 0,5h |
| T12 | Implementar classe `Patinete` como `sealed` (autonomia da bateria, cálculo próprio de aluguel) | RF02, RF05 | Luísa | 0,5h |
| T13 | Adicionar ao `Program.cs` as opções 7 (teste do Carro) e 8 (comparação Carro x Patinete) | RF10 | Luísa | 1h |
| T14 | Atualizar o diagrama de classes com `Carro` e `Patinete` | RF02 | A definir | xh |
| T15 | Atualizar o Product Backlog | Todos | A definir | xh |
| T16 | Criar testes automatizados na pasta `tests/` | RF05, RF06 | A definir | xh |

> Unidade de estimativa: horas, mantida a mesma das sprints anteriores.

## E. Critérios de aceitação
* `Carro` e `Patinete` devem herdar de `Veiculo` e inicializar a classe-base por meio de `base(...)`.
* `Patinete` deve ser declarada como `sealed`.
* `Carro` deve rejeitar quantidade de portas menor ou igual a zero, e `Patinete` deve rejeitar autonomia menor ou igual a zero.
* O mesmo comando `CalcularAluguel(3)`, chamado por uma referência `Veiculo`, deve retornar valores diferentes para `Carro` e `Patinete`.
* Para diária de R$ 100,00, o aluguel de 3 dias de um `Carro` deve ser R$ 330,00 (diária × dias + taxa de serviço de 10% do `ConfiguradorSistema`).
* Para diária de R$ 30,00, o aluguel de 3 dias de um `Patinete` deve ser R$ 81,00 (diária × dias com 10% de desconto a partir de 3 dias).
* `CalcularAluguel` deve rejeitar quantidade de dias menor ou igual a zero.
* As duas sobrecargas de `RealizarManutencao` devem funcionar, e a versão com peça deve rejeitar texto vazio.
* O console deve demonstrar os cálculos e as validações.

## F. Entregáveis previstos
* Código-fonte das classes `Carro.cs` e `Patinete.cs` e atualização de `Veiculo.cs`.
* Atualização do `Program.cs` com as opções 7 e 8 do menu.
* Diagrama de classes atualizado com a hierarquia de veículos.
* Product Backlog atualizado.
* Evidências de testes (prints da execução das opções 7 e 8).
* Registro do resultado da sprint e da retrospectiva.

## G. Resultado da sprint
| Item ou tarefa | Situação | Evidência | Observações |
|---|---|---|---|
| T10 | Concluída | `Veiculo.cs` | Métodos `virtual` adicionados. A alteração foi enviada diretamente à `main`, sem branch própria. |
| T11 | Concluída | `Carro.cs` | Enviado diretamente à `main`, sem branch própria. Aluguel reaproveita `base.CalcularAluguel` e soma a taxa do `ConfiguradorSistema`. |
| T12 | Concluída | `Patinete.cs` | Desenvolvida na branch `feature/patinete` e integrada à `main` por Pull Request. |
| T13 | Concluída | `Program.cs` | Opções 7 e 8 implementadas, com limpeza de tela e pausa para registrar evidências. |
| T14 | Concluída | `diagrama-classes.md` | Diagrama atualizado com `Carro`, `Patinete` e suas relações. |
| T15 | Concluída | `backlog.md` | Backlog atualizado com os requisitos da sprint. |
| T16 | Concluída no formato manual | `docs/testes.md` | Testes automatizados não foram criados; os cenários são executados pelo console e registrados no documento de testes. |

### Testes realizados
| Teste | Resultado |
|---|---|
| Criação de `Carro` com placa vazia | Aprovado |
| Criação de `Carro` com 0 portas | Aprovado |
| Aluguel de `Carro` por 0 dias | Aprovado |
| Aluguel de `Carro` por 3 dias (R$ 330,00) | Aprovado |
| Aluguel via referência `Veiculo` (polimorfismo) | Aprovado |
| `RealizarManutencao()` e `RealizarManutencao("Pastilha de freio")` | Aprovado |
| Criação de `Patinete` com autonomia 0 | Aprovado |
| Aluguel de `Patinete` por 3 dias (R$ 81,00) | Aprovado |

## H. Retrospectiva
1. **O que funcionou bem?**
    A hierarquia de veículos funcionou e as opções 7 e 8 do menu demonstram o polimorfismo.

2. **Quais foram as principais dificuldades?**
    Parte do trabalho foi feita direto na `main`, e houve erros de ambiente (versão do .NET).

3. **O planejamento foi adequado ao esforço necessário?**
    Parcialmente: o código foi concluído, mas diagrama, backlog e testes automatizados ficaram pendentes.

4. **O que deverá ser melhorado na próxima sprint?**
    Usar uma branch por tarefa com Pull Request e registrar as evidências durante o desenvolvimento.
