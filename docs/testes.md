# Registro de Testes - UrbanDrive

Os testes abaixo podem ser repetidos pelas opções 7, 8, 9 e 10 do menu da aplicação de console.

| ID | Cenário | Entrada ou ação | Resultado esperado | Situação |
|---|---|---|---|---|
| T01 | Placa vazia em `Veiculo`/`Carro` | Criar veículo com placa vazia | `ArgumentException` | Aprovado |
| T02 | Portas inválidas | Criar `Carro` com 0 portas | `ArgumentException` | Aprovado |
| T03 | Dias inválidos | Chamar `CalcularAluguel(0)` | `ArgumentException` | Aprovado |
| T04 | Aluguel de carro | 3 dias com diária de R$ 100,00 | R$ 330,00 | Aprovado |
| T05 | Aluguel de patinete | 3 dias com diária de R$ 30,00 | R$ 81,00 | Aprovado |
| T06 | Polimorfismo | Chamar aluguel por referência `Veiculo` | Cada tipo aplica sua própria regra | Aprovado |
| T07 | Sobrecarga de manutenção | Chamadas sem peça e com peça | Ambas executam corretamente | Aprovado |
| T08 | Recarga de carro elétrico | Bateria alterada para 20%; executar `Recarregar()` | Bateria em 100% | Aprovado |
| T09 | Recarga de patinete | Bateria alterada para 10%; executar `Recarregar()` | Bateria em 100% | Aprovado |
| T10 | Bateria inválida | Criar `CarroEletrico` com bateria 150 | `ArgumentException` | Aprovado |
| T11 | Aluguel de carro elétrico | 3 dias com diária de R$ 100,00 | R$ 345,00 | Aprovado |
| T12 | CNH vencida | Criar locação para veículo que exige CNH com validade vencida | Locação rejeitada | Aprovado |
| T13 | Patinete sem CNH | Criar locação de patinete com motorista sem CNH válida | Locação aceita conforme regra | Aprovado |
| T14 | Locação com dias inválidos | Criar locação com 0 dias | `ArgumentException` | Aprovado |
| T15 | Veículo nulo na frota | Executar `AdicionarVeiculo(null)` | `ArgumentNullException` | Aprovado |

## Evidência de execução

A evidência consiste na execução pelo console nas opções 7 a 10, com mensagens de validação e valores calculados. Os resultados correspondem às implementações atuais das classes em `src/UrbanDrive.Models/Entities`.
