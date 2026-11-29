using System;
using UrbanDrive.Interfaces;

namespace UrbanDrive.Entities
{
    public sealed class Patinete : Veiculo, IEletrico
    {
        private int _autonomiaBateria;
        private int _nivelBateria = 100;

        public int AutonomiaBateria
        {
            get { return _autonomiaBateria; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("A autonomia da bateria deve ser maior que zero.");
                }
                _autonomiaBateria = value;
            }
        }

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

        public Patinete(int identificador, string placa, string modelo, decimal valorBaseDiaria, int autonomiaBateria)
            : base(identificador, placa, modelo, valorBaseDiaria)
        {
            AutonomiaBateria = autonomiaBateria;
        }

        public void Recarregar()
        {
            NivelBateria = 100;
            Console.WriteLine($"Patinete {Modelo} recarregado: bateria em {NivelBateria}%.");
        }

        public override decimal CalcularAluguel(int dias)
        {
            decimal subtotal = base.CalcularAluguel(dias);
            if (dias >= 3)
            {
                subtotal -= subtotal * 0.10m;
            }
            return subtotal;
        }

        public override void ExibirInformacoes()
        {
            base.ExibirInformacoes();
            Console.WriteLine($"Autonomia da bateria: {AutonomiaBateria} km | Nível: {NivelBateria}%");
        }
    }
}