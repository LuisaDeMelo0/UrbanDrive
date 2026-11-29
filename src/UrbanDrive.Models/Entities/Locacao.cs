using System;
using UrbanDrive.Interfaces;

namespace UrbanDrive.Entities
{
    public class Locacao : IImprimivel
    {
        public Motorista Motorista { get; }
        public Veiculo Veiculo { get; }
        public int Dias { get; }
        public decimal ValorTotal { get; }

        public Locacao(Motorista motorista, Veiculo veiculo, int dias)
        {
            if (motorista == null)
                throw new ArgumentNullException(nameof(motorista), "O motorista não pode ser nulo.");
            if (veiculo == null)
                throw new ArgumentNullException(nameof(veiculo), "O veículo não pode ser nulo.");
            if (dias <= 0)
                throw new ArgumentException("A quantidade de dias deve ser maior que zero.");

            bool exigeCnh = veiculo is not Patinete;
            if (exigeCnh && motorista.CNH.DataValidade < DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("A CNH do motorista está vencida.");

            Motorista = motorista;
            Veiculo = veiculo;
            Dias = dias;
            ValorTotal = veiculo.CalcularAluguel(dias);
        }

        public string GerarRelatorio()
        {
            return $"Locação: {Motorista.Nome} -> {Veiculo.Modelo} ({Veiculo.Placa}) | {Dias} dia(s) | Total: R$ {ValorTotal:F2}";
        }
    }
}