using System;

namespace UrbanDrive.Entities
{
    public sealed class Patinete : Veiculo
    {
        private int _autonomiaBateria;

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

        public Patinete(int identificador, string placa, string modelo, decimal valorBaseDiaria, int autonomiaBateria)
            : base(identificador, placa, modelo, valorBaseDiaria)
        {
            AutonomiaBateria = autonomiaBateria;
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
            Console.WriteLine($"Autonomia da bateria: {AutonomiaBateria} km");
        }
    }
}