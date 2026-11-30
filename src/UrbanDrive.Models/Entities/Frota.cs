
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

            ValidarPlacaDisponivel(veiculo.Placa);
            _veiculos.Add(veiculo);
        }

        public Veiculo? BuscarPorPlaca(string? placa)
        {
            if (string.IsNullOrWhiteSpace(placa))
            {
                return null;
            }

            string placaConsultada = placa.Trim();
            return _veiculos.Find(veiculo =>
                string.Equals(veiculo.Placa.Trim(), placaConsultada, StringComparison.OrdinalIgnoreCase));
        }

        public void AlterarPlaca(Veiculo veiculo, string novaPlaca)
        {
            if (!_veiculos.Contains(veiculo))
            {
                throw new ArgumentException("O veículo não está cadastrado na frota.", nameof(veiculo));
            }

            ValidarPlacaDisponivel(novaPlaca, veiculo);
            veiculo.Placa = novaPlaca.Trim();
        }

        internal void ValidarPlacaDisponivel(string placa, Veiculo? veiculoAtual = null)
        {
            if (string.IsNullOrWhiteSpace(placa))
            {
                throw new ArgumentException("A placa do veículo não pode ser nula ou vazia.", nameof(placa));
            }

            Veiculo? cadastrado = BuscarPorPlaca(placa);
            if (cadastrado != null && !ReferenceEquals(cadastrado, veiculoAtual))
            {
                throw new ArgumentException("Já existe um veículo cadastrado com essa placa.", nameof(placa));
            }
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
