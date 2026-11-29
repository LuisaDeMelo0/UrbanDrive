using System;
using UrbanDrive.Interfaces;

namespace UrbanDrive.Entities
{
    public class CarroEletrico : Carro, IEletrico
    {
        private const decimal TaxaRecarga = 15.00m;
        private int _nivelBateria;

        public int NivelBateria
        {
            get { return _nivelBateria; }
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentException("O nível da bateria deve estar entre 0 e 100.");
                }
                _nivelBateria = value;
            }
        }

        public CarroEletrico(int identificador, string placa, string modelo, decimal valorBaseDiaria, int quantidadePortas, int nivelBateria = 100)
            : base(identificador, placa, modelo, valorBaseDiaria, quantidadePortas)
        {
            NivelBateria = nivelBateria;
        }

        public void Recarregar()
        {
            NivelBateria = 100;
            Console.WriteLine($"Carro elétrico {Modelo} recarregado: bateria em {NivelBateria}%.");
        }

        public override decimal CalcularAluguel(int dias)
        {
            return base.CalcularAluguel(dias) + TaxaRecarga;
        }

        public override void ExibirInformacoes()
        {
            base.ExibirInformacoes();
            Console.WriteLine($"Bateria: {NivelBateria}%");
        }
    }
}