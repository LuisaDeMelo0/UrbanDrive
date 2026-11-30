# Regras de Negócio - UrbanDrive

## Veículos

- Todo veículo possui identificador, placa, modelo e valor-base da diária.
- A placa não pode ser nula ou vazia.
- A quantidade de dias deve ser maior que zero.
- A manutenção pode ser registrada sem informar uma peça ou informando uma peça substituída.
- Uma peça substituída não pode ser vazia.

## Carro

- A quantidade de portas deve ser maior que zero.
- O aluguel utiliza o valor-base multiplicado pelos dias e acrescenta a taxa de serviço do `ConfiguradorSistema`.

## Patinete

- A autonomia deve ser maior que zero.
- O nível da bateria deve estar entre 0 e 100.
- Locações de três ou mais dias recebem 10% de desconto.
- Pode ser recarregado por meio da interface `IEletrico`.
- Não exige CNH em uma locação.

## Carro elétrico

- Herda as regras de `Carro`.
- O nível da bateria deve estar entre 0 e 100.
- `Recarregar()` altera o nível da bateria para 100.
- O valor do aluguel acrescenta uma taxa fixa de recarga de R$ 15,00 ao cálculo de `Carro`.

## Motorista e CNH

- O nome do motorista não pode ser vazio.
- O número e a categoria da CNH não podem ser vazios.
- A CNH é criada exclusivamente pelo construtor de `Motorista`, representando composição.

## Locação

- Motorista e veículo são obrigatórios.
- O número de dias deve ser maior que zero.
- A CNH do motorista deve estar válida para locações de carros e carros elétricos.
- Patinetes não exigem CNH.
- O valor total é calculado pelo polimorfismo de `Veiculo.CalcularAluguel(dias)`.

## Frota e sistema

- Não é permitido adicionar veículo nulo à frota.
- A frota mantém uma coleção somente leitura dos veículos cadastrados.
- `ConfiguradorSistema` concentra nome do sistema, taxa de serviço e contador de veículos criados.
