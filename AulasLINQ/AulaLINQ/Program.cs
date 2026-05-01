using System.Runtime.CompilerServices;
using System.Text.Json;
 
namespace Estudo
{
    #region Classes
    public class Endereco
    {
        public int Id { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
    }

    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public Endereco Endereco { get; set; }
    }

    public class Conta
    {
        public int Id { get; set; }
        public string Numero { get; set; }
        public decimal Saldo { get; set; }
        public Cliente Cliente { get; set; }
    }
    #endregion
    class Program
    {
        static void Main(string[] args)
        {
            var contas = new List<Conta>
            {
                new Conta { Id = 1, Numero = "1001", Saldo = 1500.50m, Cliente = new Cliente { Id = 1, Nome = "Ana", Endereco = new Endereco { Id = 1, Cidade = "São Paulo", Estado = "SP" } } },
                new Conta { Id = 2, Numero = "1002", Saldo = 250.00m, Cliente = new Cliente { Id = 2, Nome = "Bruno", Endereco = new Endereco { Id = 2, Cidade = "Campinas", Estado = "SP" } } },
                new Conta { Id = 3, Numero = "1003", Saldo = 8900.00m, Cliente = new Cliente { Id = 3, Nome = "Carlos", Endereco = new Endereco { Id = 3, Cidade = "Curitiba", Estado = "PR" } } }
            };

            // # A. Encontrando um objeto específico:
            #region EncontreObjetoEspecifico
            Conta? contaEncontrada = null;

            foreach (var c in contas)
            {
                //Console.WriteLine($"ID: {c.Id}, Numero: {c.Numero}, Nome: {c.Cliente.Nome}, Cidade: {c.Cliente.Endereco.Cidade}");
                if (c.Numero == "1002")
                {
                    contaEncontrada = c;
                    break; // encerra o loop ao encontrar a conta
                }
            }

            contaEncontrada = contas.FirstOrDefault(c => c.Numero == "1002");
            #endregion

            // # B. Filtrando e Mapeando
            #region FilterMap
            // Usando um foreach, busque apenas os 'nomes' dos clientes que 
            // moram no estado de "SP"

            List<string> clientesSP = new();

            foreach (var c in contas)
            {
                if (c.Cliente.Endereco.Estado == "SP")
                    clientesSP.Add(c.Cliente.Nome);
            }

            var nomesSp = contas
                .Where(c => c.Cliente.Endereco.Estado == "SP")
                .Select(c => c.Cliente.Nome)
                .ToList();

            /*
            SELECT Cliente.Nome FROM Conta
	        INNER JOIN Cliente ON Cliente.Id = ClienteId
	        INNER JOIN Endereco ON EnderecoId = Endereco.Id
	        WHERE Estado = 'SP';
             */
            #endregion

            // # C. Agregações
            #region Agregacoes
            decimal saldoTotal = 0;

            foreach (var c in contas)
                saldoTotal += c.Saldo;

            // usando linq:
            saldoTotal = contas.Sum(c => c.Saldo);

            // A soma das contas dos clientes do estado de SP
            // Buscar todos os clientes de São Paulo, e somar suas contas
            var contasSPSaldo = contas
                .Where(c => c.Cliente.Endereco.Estado == "SP")
                .Sum(csp => csp.Saldo);

            //Console.WriteLine($"Todas as contas: {saldoTotal}, em SP:{contasSPSaldo}, contas restantes: {saldoTotal - contasSPSaldo}");
            #endregion

            // D. Ordernar as contas por saldo
            #region Ordenacao
            // Ordernar os nomes dos clientes por saldo

            /* SELECT * FROM Conta
            ORDER BY Saldo DESC; */

            List<Conta> contasOrdenadas = new();

            var contasOrdenadaSDescendente = contas
                .OrderByDescending(c => c.Saldo)
                .ToList();

            //ImprimirJson(contasOrdenadaSDescendente);

            //foreach (var c in contasOrdenadaSDescendente)
            //{
            //    Console.WriteLine($"Numero: {c.Numero}, Saldo: {c.Saldo}");
            //}


            // Ordenar os nomes dos clientes por saldo

            var clientesOrdenadosPorSaldo = contas
                .OrderBy(cont => cont.Saldo)
                .Select(c => c.Cliente.Nome); //o select serve para especificar o que queremos retornar, nesse caso, apenas os nomes dos clientes

            //ImprimirJson(clientesOrdenadosPorSaldo);

            // Voce encontrou esse codigo em C# e deseja refatorar

            //Conta? contaNegativa = null;
            //foreach (var c in contas)
            //{
            //    if (c.Saldo < 0)
            //    {
            //        contaNegativa = c;
            //        break;
            //    }
            //}

            //Refatorado usando LINQ;
            Conta? contaNegativa = contas.FirstOrDefault(c => c.Saldo < 0);
            ImprimirJson(contaNegativa);

            // Voce encontrou esse codigo em C# e deseja refatorar
            bool temContaNegativa = contas.Any(c => c.Saldo < 0); // retorna true se houver pelo menos uma conta com saldo negativo, caso contrário, retorna false

            #endregion
        }



        public static void ImprimirJson(object obj)
        {
            Console.WriteLine(JsonSerializer.Serialize(obj,
                new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}