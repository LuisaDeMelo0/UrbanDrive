
using System;
using System.Collections.Generic;
using UrbanDrive.Interfaces;

namespace UrbanDrive.Entities
{
    public class Frota : IImprimivel
    {
        private readonly List<Veiculo> _veiculos = new List<Veiculo>();

        public IReadOnlyCollection<Veiculo> Veiculos
        {
            get { return _veiculos.AsReadOnly(); }
        }

        public void AdicionarVeiculo(Veiculo veiculo)
        {
            if (veiculo == null)
            {
                throw new ArgumentNullException(nameof(veiculo),
                    "O veículo não pode ser nulo.");
            }

            _veiculos.Add(veiculo);
        }

        public string GerarRelatorio()
        {
            if (_veiculos.Count == 0)
            {
                return "A frota não possui veículos cadastrados.";
            }

            return "=== Veículos da Frota ===\n" +
                   string.Join("\n", _veiculos.Select(v => v.GerarRelatorio()));
        }

        public void ExibirVeiculos()
        {
            Console.WriteLine(GerarRelatorio());
        }
    }
}
