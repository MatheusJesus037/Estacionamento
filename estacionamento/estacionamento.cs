using System;
using System.Collections.Generic;
using System.Linq;

namespace EstacionamentoApp
{
    public class Estacionamento
    {
        private List<Veiculo> veiculos = new List<Veiculo>();
        private decimal precoHora = 5.0m; // preço base por hora

        public void AdicionarVeiculo(Veiculo veiculo)
        {
            veiculos.Add(veiculo);
            Console.WriteLine($"Veículo {veiculo.Placa} adicionado com sucesso!");
        }

        public void RemoverVeiculo(string placa)
        {
            var veiculo = veiculos.FirstOrDefault(v => v.Placa == placa);
            if (veiculo != null)
            {
                TimeSpan tempo = DateTime.Now - veiculo.HoraEntrada;
                decimal valorCobrado = (decimal)Math.Ceiling(tempo.TotalHours) * precoHora;
                Console.WriteLine($"Veículo {placa} removido. Valor cobrado: R$ {valorCobrado:F2}");
                veiculos.Remove(veiculo);
            }
            else
            {
                Console.WriteLine("Veículo não encontrado!");
            }
        }

        public void ListarVeiculos()
        {
            if (veiculos.Count == 0)
            {
                Console.WriteLine("Nenhum veículo estacionado.");
            }
            else
            {
                Console.WriteLine("Veículos estacionados:");
                foreach (var v in veiculos)
                {
                    Console.WriteLine($"Placa: {v.Placa}, Tipo: {v.Tipo}, Entrada: {v.HoraEntrada}");
                }
            }
        }
    }
}
