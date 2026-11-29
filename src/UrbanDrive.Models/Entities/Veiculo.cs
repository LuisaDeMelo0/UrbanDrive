using System;
using UrbanDrive.Interfaces;

namespace UrbanDrive.Entities
{
    public abstract class Veiculo : IImprimivel
    {
        private string _placa = string.Empty;
        public int Identificador { get; set; }
        public string Modelo { get; set; }
        public decimal ValorBaseDiaria { get; set; }

        public string Placa
        {
            get { return _placa; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("A placa do veículo não pode ser nula ou vazia.");
                }
                _placa = value;
            }
        }

        public Veiculo(int identificador, string placa, string modelo, decimal valorBaseDiaria)
        {
            Identificador = identificador;
            Placa = placa;
            Modelo = modelo;
            ValorBaseDiaria = valorBaseDiaria;
            ConfiguradorSistema.RegistrarVeiculoCriado();
        }

        public virtual string GerarRelatorio()
        {
            return $"ID: {Identificador} | Modelo: {Modelo} | Placa: {Placa} | Diária: R$ {ValorBaseDiaria:F2}";
        }

        public virtual void ExibirInformacoes()
        {
            Console.WriteLine(GerarRelatorio());
        }

        public virtual decimal CalcularAluguel(int dias)
        {
            if (dias <= 0)
            {
                throw new ArgumentException("A quantidade de dias deve ser maior que zero.");
            }
            return ValorBaseDiaria * dias;
        }

        public virtual void RealizarManutencao()
        {
            Console.WriteLine($"Manutenção realizada no veículo {Modelo} ({Placa}).");
        }

        public virtual void RealizarManutencao(string pecaSubstituida)
        {
            if (string.IsNullOrWhiteSpace(pecaSubstituida))
            {
                throw new ArgumentException("A peça substituída não pode ser nula ou vazia.");
            }
            Console.WriteLine($"Manutenção realizada no veículo {Modelo} ({Placa}). Peça substituída: {pecaSubstituida}.");
        }
    }
}