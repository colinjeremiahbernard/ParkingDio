namespace Fundamentando.Models
{
    public class Estacionamento
    {
        private readonly decimal precoInicial;
        private readonly decimal precoPorHora;
        private readonly HashSet<string> veiculosEstacionados = new();

        public Estacionamento(decimal precoInicial, decimal precoPorHora)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
        }

        public void AdicionarVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para estacionar:");
            var placa = Console.ReadLine()?.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(placa))
            {
                Console.WriteLine("Placa inválida.");
                return;
            }

            if (veiculosEstacionados.Contains(placa))
            {
                Console.WriteLine("Esse veículo já está estacionado.");
            }
            else
            {
                veiculosEstacionados.Add(placa);
                Console.WriteLine("Veículo cadastrado com sucesso.");
            }
        }

        public void RemoverVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para remover:");
            var placa = Console.ReadLine()?.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(placa))
            {
                Console.WriteLine("Placa inválida.");
                return;
            }

            if (veiculosEstacionados.Contains(placa))
            {
                Console.WriteLine("Digite a quantidade de horas que o veículo permaneceu estacionado:");

                if (int.TryParse(Console.ReadLine(), out int horas))
                {
                    decimal valorTotal = precoInicial + (precoPorHora * horas);
                    veiculosEstacionados.Remove(placa);
                    Console.WriteLine($"O veículo {placa} foi removido. Total a pagar: {valorTotal:C}");
                }
                else
                {
                    Console.WriteLine("Tempo inválido. Remoção cancelada.");
                }
            }
            else
            {
                Console.WriteLine("Desculpe, esse veículo não está estacionado aqui. Confira se digitou a placa corretamente.");
            }
        }

        public void ListarVeiculos()
        {
            if (veiculosEstacionados.Count == 0)
            {
                Console.WriteLine("Não há veículos estacionados.");
            }
            else
            {
                Console.WriteLine("Os veículos estacionados são:");
                foreach (var placa in veiculosEstacionados)
                {
                    Console.WriteLine($"- {placa}");
                }
            }
        }
    }
}