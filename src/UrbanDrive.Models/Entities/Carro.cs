using System;

namespace UrbanDrive.Entities
{
    public class Carro : Veiculo
    {
        private int _quantidadePortas;

        public int QuantidadePortas
        {
            get { return _quantidadePortas; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("A quantidade de portas deve ser maior que zero.");
                }
                _quantidadePortas = value;
            }
        }

        public Carro(int identificador, string placa, string modelo, decimal valorBaseDiaria, int quantidadePortas)
            : base(identificador, placa, modelo, valorBaseDiaria)
        {
            QuantidadePortas = quantidadePortas;
        }

        public override decimal CalcularAluguel(int dias)
        {
            decimal subtotal = base.CalcularAluguel(dias);
            return subtotal + (subtotal * ConfiguradorSistema.TaxaServico);
        }

        public override void ExibirInformacoes()
        {
            base.ExibirInformacoes();
            Console.WriteLine($"Portas: {QuantidadePortas}");
        }
    }
}