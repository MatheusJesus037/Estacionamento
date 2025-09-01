using System;

namespace EstacionamentoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Estacionamento estacionamento = new Estacionamento();
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("\n--- Estacionamento ---");
                Console.WriteLine("1 - Adicionar veículo");
                Console.WriteLine("2 - Remover veículo");
                Console.WriteLine("3 - Listar veículos");
                Console.WriteLine("4 - Sair");
                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Console.Write("Digite a placa: ");
                        string placa = Console.ReadLine();
                        Console.Write("Digite o tipo (carro/moto): ");
                        string tipo = Console.ReadLine();
                        estacionamento.AdicionarVeiculo(new Veiculo(placa, tipo));
                        break;

                    case "2":
                        Console.Write("Digite a placa: ");
                        string placaRemover = Console.ReadLine();
                        estacionamento.RemoverVeiculo(placaRemover);
                        break;

                    case "3":
                        estacionamento.ListarVeiculos();
                        break;

                    case "4":
                        continuar = false;
                        Console.WriteLine("Saindo...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }
    }
}
