using System.Globalization;
using UrbanDrive.Entities;

namespace UrbanDrive.Services
{
    internal class CadastroConsole
    {
        private readonly Frota _frota;

        public CadastroConsole(Frota frota)
        {
            _frota = frota;
        }

        public Veiculo CadastrarVeiculo()
        {
            Console.WriteLine("1 - Carro | 2 - Patinete | 3 - Carro elétrico");
            string tipo = LerTexto("Tipo de veículo");
            if (tipo is not ("1" or "2" or "3"))
            {
                throw new ArgumentException("Selecione um tipo de veículo válido.");
            }

            string placa = LerTexto("Placa");
            _frota.ValidarPlacaDisponivel(placa);

            string modelo = LerTexto("Modelo");
            decimal diaria = LerDiaria();
            int identificador = _frota.Veiculos.Select(veiculo => veiculo.Identificador).DefaultIfEmpty().Max() + 1;

            Veiculo veiculo = tipo switch
            {
                "1" => new Carro(identificador, placa, modelo, diaria, LerInteiroPositivo("Quantidade de portas")),
                "2" => new Patinete(identificador, placa, modelo, diaria, LerInteiroPositivo("Autonomia da bateria (km)")),
                _ => new CarroEletrico(identificador, placa, modelo, diaria, LerInteiroPositivo("Quantidade de portas"))
            };

            _frota.AdicionarVeiculo(veiculo);
            Console.WriteLine("Veículo cadastrado com sucesso.");
            veiculo.ExibirInformacoes();
            return veiculo;
        }

        public void ConsultarPorPlaca()
        {
            string placa = LerTexto("Placa para consulta");
            Veiculo? veiculo = _frota.BuscarPorPlaca(placa);
            Console.WriteLine(veiculo?.GerarRelatorio() ?? "Veículo não encontrado.");
        }

        private static string LerTexto(string campo)
        {
            Console.Write($"{campo}: ");
            string? entrada = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(entrada))
            {
                throw new ArgumentException($"{campo} deve ser preenchido.");
            }

            return entrada;
        }

        private static int LerInteiroPositivo(string campo)
        {
            if (!int.TryParse(LerTexto(campo), out int valor) || valor <= 0)
            {
                throw new ArgumentException($"{campo} deve ser um número inteiro maior que zero.");
            }

            return valor;
        }

        private static decimal LerDiaria()
        {
            string entrada = LerTexto("Valor da diária (R$)");
            if (!decimal.TryParse(entrada, NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out decimal diaria)
                || diaria <= 0)
            {
                throw new ArgumentException("O valor da diária deve ser um número maior que zero.");
            }

            return diaria;
        }
    }
}
