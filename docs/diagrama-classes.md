# Diagrama de Classes - UrbanDrive

```mermaid
classDiagram

    class IImprimivel {
        <<interface>>
        +GerarRelatorio() string
    }

    class IEletrico {
        <<interface>>
        +Recarregar()
    }

    class Veiculo {
        <<abstract>>
        -string _placa
        +int Identificador
        +string Modelo
        +decimal ValorBaseDiaria
        +string Placa
        +GerarRelatorio() string
        +ExibirInformacoes()
        +CalcularAluguel(int dias)* decimal
        +RealizarManutencao()
        +RealizarManutencao(string pecaSubstituida)
    }

    class Carro {
        -int _quantidadePortas
        +int QuantidadePortas
        +CalcularAluguel(int dias) decimal
        +GerarRelatorio() string
    }

    class CarroEletrico {
        -const decimal TaxaRecarga
        -int _nivelBateria
        +int NivelBateria
        +Recarregar()
        +CalcularAluguel(int dias) decimal
        +GerarRelatorio() string
    }

    class Patinete {
        <<sealed>>
        -int _autonomiaBateria
        -int _nivelBateria
        +int AutonomiaBateria
        +int NivelBateria
        +Recarregar()
        +CalcularAluguel(int dias) decimal
        +GerarRelatorio() string
    }

    class Frota {
        -List~Veiculo~ _veiculos
        +IReadOnlyCollection~Veiculo~ Veiculos
        +AdicionarVeiculo(Veiculo veiculo)
        +GerarRelatorio() string
        +ExibirVeiculos()
    }

    class Motorista {
        -string _nome
        +int Identificador
        +string Nome
        +CNH CNH
        +GerarRelatorio() string
    }

    class CNH {
        +string Numero
        +string Categoria
        +DateOnly DataValidade
    }

    class ConfiguradorSistema {
        +static string NomeSistema
        +static decimal TaxaServico
        +static int TotalVeiculos
        +static ExibirConfiguracoes()
        +static RegistrarVeiculoCriado()
    }

    class Locacao {
        +Motorista Motorista
        +Veiculo Veiculo
        +int Dias
        +decimal ValorTotal
        +GerarRelatorio() string
    }

    IImprimivel <|.. Veiculo : implementa
    IImprimivel <|.. Frota : implementa
    IImprimivel <|.. Motorista : implementa
    IImprimivel <|.. Locacao : implementa

    Veiculo <|-- Carro : herda
    Veiculo <|-- Patinete : herda
    Carro <|-- CarroEletrico : herda

    IEletrico <|.. CarroEletrico : implementa
    IEletrico <|.. Patinete : implementa

    Frota o-- "0..*" Veiculo : agrega
    Motorista *-- "1" CNH : compoe
    Locacao --> "1" Motorista : associa
    Locacao --> "1" Veiculo : associa
    Veiculo ..> ConfiguradorSistema : usa
```
