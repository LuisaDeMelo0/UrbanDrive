using System;
using UrbanDrive.Entities;
using UrbanDrive.Interfaces;
using System.Linq;

namespace UrbanDrive
{
    internal class Program
    {
        static void Main()
        {
            Veiculo veiculo = new Carro(1, "ABC1D23", "Fiat Uno", 120.00m, 4);
            Frota frota = new Frota();
            frota.AdicionarVeiculo(veiculo);

            Motorista motorista = new Motorista(1, "Motorista Teste", "12345678900", "B", new DateOnly(2030, 12, 31));

            while (true)
            {
                Console.WriteLine("\n=== UrbanDrive — Sprint 1 ===");
                Console.WriteLine("1 - Mostrar veículo atual");
                Console.WriteLine("2 - Criar veículo com uma placa digitada");
                Console.WriteLine("3 - Alterar a placa do veículo atual");
                Console.WriteLine("4 - Exibir veículos da frota");
                Console.WriteLine("5 - Exibir configurações do sistema");
                Console.WriteLine("6 - Exibir motorista e CNH");
                Console.WriteLine("7 - Testar Carro");
                Console.WriteLine("8 - Comparar aluguel de Carro e Patinete");
                Console.WriteLine("9 - Testar veículos elétricos");
                Console.WriteLine("10 - Testar locação");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine() ?? "0";

                if (opcao == "0")
                    break;

                try
                {
                    switch (opcao)
                    {
                        case "1":
                            veiculo.ExibirInformacoes();
                            break;

                        case "2":
                            Console.Write("Digite a placa do novo veículo: ");
                            string placaNovoVeiculo = Console.ReadLine() ?? "";
                            veiculo = new Carro(2, placaNovoVeiculo, "Modelo teste", 80.00m, 4);
                            Console.WriteLine("Veículo criado com sucesso.");
                            veiculo.ExibirInformacoes();
                            break;

                        case "3":
                            Console.Write("Digite a nova placa: ");
                            string novaPlaca = Console.ReadLine() ?? "";
                            veiculo.Placa = novaPlaca;
                            Console.WriteLine("Placa alterada com sucesso.");
                            veiculo.ExibirInformacoes();
                            break;

                        case "4":
                            frota.ExibirVeiculos();
                            break;

                        case "5":
                            ConfiguradorSistema.ExibirConfiguracoes();
                            break;

                        case "6":
                            Console.WriteLine(motorista.GerarRelatorio());
                            break;

                        case "7":
                            TestarCarro();
                            break;

                        case "8":
                            TestarPolimorfismo();
                            break;

                        case "9":
                            TestarEletricos();
                            break;

                        case "10":
                            TestarLocacao();
                            break;

                        default:
                            Console.WriteLine("Opção inválida.");
                            break;
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Valor inválido: {ex.Message}");
                }
            }
        }

        static void TestarCarro()
        {
            Console.WriteLine("\n=== Teste do Carro ===");

            Carro carroTeste = new Carro(1, "ABC-1234", "Gol", 100m, 4);
            carroTeste.ExibirInformacoes();
            Console.WriteLine($"Aluguel de 3 dias: R$ {carroTeste.CalcularAluguel(3):F2}");

            Veiculo veiculoTeste = carroTeste;
            Console.WriteLine($"Polimorfismo (via Veiculo): R$ {veiculoTeste.CalcularAluguel(3):F2}");

            carroTeste.RealizarManutencao();
            carroTeste.RealizarManutencao("Pastilha de freio");

            try { new Carro(2, "", "Uno", 80m, 4); }
            catch (ArgumentException ex) { Console.WriteLine("Placa inválida: " + ex.Message); }

            try { new Carro(3, "XYZ-9999", "Uno", 80m, 0); }
            catch (ArgumentException ex) { Console.WriteLine("Portas inválidas: " + ex.Message); }

            try { carroTeste.CalcularAluguel(0); }
            catch (ArgumentException ex) { Console.WriteLine("Dias inválidos: " + ex.Message); }
        }

        static void TestarPolimorfismo()
        {
            Console.Clear();
            Console.WriteLine("=== Polimorfismo: Carro x Patinete ===");

            Veiculo[] veiculos =
            {
        new Carro(10, "CAR-0001", "Gol", 100m, 4),
        new Patinete(11, "PAT-0001", "Patinete X", 30m, 25)
    };

            foreach (Veiculo v in veiculos)
            {
                v.ExibirInformacoes();
                Console.WriteLine($"Aluguel de 3 dias: R$ {v.CalcularAluguel(3):F2}\n");
            }

            try { new Patinete(12, "PAT-0002", "Patinete Y", 30m, 0); }
            catch (ArgumentException ex) { Console.WriteLine("Autonomia inválida: " + ex.Message); }

            Console.WriteLine("\nPressione Enter para voltar ao menu...");
            Console.ReadLine();
        }

        static void TestarEletricos()
        {
            Console.Clear();
            Console.WriteLine("=== Veículos elétricos ===");

            CarroEletrico carroEletrico = new CarroEletrico(20, "ELE-0001", "Dolphin", 100m, 4, 20);
            Patinete patinete = new Patinete(21, "PAT-0003", "Patinete Z", 30m, 25);
            patinete.NivelBateria = 10;

            Console.WriteLine($"Antes da recarga -> Carro elétrico: {carroEletrico.NivelBateria}% | Patinete: {patinete.NivelBateria}%");

            IEletrico[] eletricos = { carroEletrico, patinete };
            foreach (IEletrico eletrico in eletricos)
            {
                eletrico.Recarregar();
            }

            Console.WriteLine($"Depois da recarga -> Carro elétrico: {carroEletrico.NivelBateria}% | Patinete: {patinete.NivelBateria}%");

            Veiculo veiculo = carroEletrico;
            Console.WriteLine($"Aluguel de 3 dias do carro elétrico (via Veiculo): R$ {veiculo.CalcularAluguel(3):F2}");

            try { new CarroEletrico(22, "ELE-0002", "Dolphin", 100m, 4, 150); }
            catch (ArgumentException ex) { Console.WriteLine("Bateria inválida: " + ex.Message); }

            Console.WriteLine("\nPressione Enter para voltar ao menu...");
            Console.ReadLine();
        }

        static void TestarLocacao()
        {
            Console.WriteLine("\n=== Locação ===");

            Motorista motorista = new Motorista(1, "Maria", "123456", "B", new DateOnly(2030, 12, 31));
            Motorista vencido = new Motorista(2, "João", "654321", "B", new DateOnly(2020, 1, 1));
            Veiculo carro = new Carro(30, "LOC-0001", "Onix", 100m, 4);
            Veiculo patinete = new Patinete(31, "LOC-0002", "Patinete W", 30m, 25);

            Console.WriteLine(new Locacao(motorista, carro, 3).GerarRelatorio());
            Console.WriteLine(new Locacao(motorista, patinete, 3).GerarRelatorio());
            Console.WriteLine(new Locacao(vencido, patinete, 3).GerarRelatorio());

            try { new Locacao(vencido, carro, 3); }
            catch (ArgumentException ex) { Console.WriteLine("Locação recusada: " + ex.Message); }

            try { new Locacao(motorista, carro, 0); }
            catch (ArgumentException ex) { Console.WriteLine("Locação recusada: " + ex.Message); }
        }
    }
}