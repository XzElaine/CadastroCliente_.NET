using System;
using System.Runtime.ConstrainedExecution;

namespace cadastroCliente 
{
    class Program
    {
        static List<ClienteModel> clientes = new List<ClienteModel>();
        static void Main(string[] args)
        {
            bool executar = true;

            while (executar)
            {
                Console.Clear();

                Console.WriteLine("----------- CADASTRO DE CLIENTE -----------");
                Console.WriteLine("Digite a opção que deseja executar: ");
                Console.WriteLine("[1] - Adicionar Cliente: ");
                Console.WriteLine("[2] - Visualizar Cliente: ");
                Console.WriteLine("[3] - Editar Cliente: ");
                Console.WriteLine("[4] - Excluir Cliente: ");
                Console.WriteLine("[0] - Sair");

                int opcao = Convert.ToInt32(Console.ReadLine());

                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("Você escolheu a opção 'Sair'.");
                        executar = false;
                        break;
                    case 1:
                        AdicionarCliente();
                        break;
                    case 2:
                        VisualizarCliente();
                        break;
                    case 3:
                        EditarCliente();
                        break;
                    case 4:
                        ExcluirCliente();
                        break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }

        static void AdicionarCliente()
        {
            Console.WriteLine("Digite o nome do cliente: ");
            string nome = Console.ReadLine();

            Console.WriteLine("Digite a data de nascimento do cliente: ");
            DateTime dataNascimento = Convert.ToDateTime(Console.ReadLine());

            Console.WriteLine("Digite apenas os números do cpf do cliente: ");
            long cpf = Convert.ToInt64(Console.ReadLine());

            Console.WriteLine("Digite o cep do cliente: ");
            int cep = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o nome da rua do cliente: ");
            string rua = Console.ReadLine();

            Console.WriteLine("Digite o número da casa do cliente: ");
            int numero = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o bairro do cliente: ");
            string bairro = Console.ReadLine();

            Console.WriteLine("Digite o estado onde o cliente mora: ");
            string estado = Console.ReadLine();

            Console.WriteLine("Digite o número de contato do cliente, inclua o DDD: ");
            long telefone = Convert.ToInt64(Console.ReadLine());

            Console.WriteLine("Digite o e-mail do cliente: ");
            string email = Console.ReadLine();

            ClienteModel cliente = new ClienteModel(nome, dataNascimento, cpf, cep, rua, numero, bairro, estado, telefone, email);
            clientes.Add(cliente);

            Console.WriteLine("Cliente adicionado com sucesso.");
        }

        static void VisualizarCliente()
        {
            Console.Clear();

            foreach (var cliente in clientes)
            {
                Console.WriteLine("Informações do Cliente: ");
                Console.WriteLine($"Cliente: {cliente.nome}");
                Console.WriteLine($"Data de nacimento: {cliente.dataNascimento}");
                Console.WriteLine($"CPF: {cliente.cpf}");
                Console.WriteLine("--------------------------------------------");
                Console.WriteLine("Endereço: ");
                Console.WriteLine($"Rua: {cliente.rua}");
                Console.WriteLine($"Numero: {cliente.numero}");
                Console.WriteLine($"Bairro: {cliente.bairro}");
                Console.WriteLine($"Estado: {cliente.estado}");
                Console.WriteLine("--------------------------------------------");
                Console.WriteLine("Contato: ");
                Console.WriteLine($"Telefone: {cliente.telefone}");
                Console.WriteLine($"Email: {cliente.email}");
            }

            Console.Clear();
        }

        static void EditarCliente()
        {
            Console.WriteLine("Digite o nome do cliente que deseja editar: ");
            string nome = Console.ReadLine();

            ClienteModel cliente = clientes.Find(c => c.nome == nome);

            Console.WriteLine("ATENÇÃO: Você só poderar alterar os campos: cep, rua, numero, bairro, estado, telefone e e-mail do cliente. ");

            if (cliente != null)
            {
                Console.WriteLine("Digite o cep do cliente: ");
                int novoCep = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Digite o nome da rua do cliente: ");
                string novaRua = Console.ReadLine();

                Console.WriteLine("Digite o número da casa do cliente: ");
                int novoNumero = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Digite o bairro do cliente: ");
                string novoBairro = Console.ReadLine();

                Console.WriteLine("Digite o estado onde o cliente mora: ");
                string novoEstado = Console.ReadLine();

                Console.WriteLine("Digite o número de contato do cliente, inclua o DDD: ");
                long novoTelefone = Convert.ToInt64(Console.ReadLine());

                Console.WriteLine("Digite o e-mail do cliente: ");
                string novoEmail = Console.ReadLine();

                cliente.cep = novoCep;
                cliente.rua = novaRua;
                cliente.numero = novoNumero;
                cliente.bairro = novoBairro;
                cliente.telefone = novoTelefone;
                cliente.email = novoEmail;

                Console.WriteLine("Cliente editado com sucesso.");
            }
            else
            {
                Console.WriteLine("Cliente não encontrado.");
            }

            Console.Clear();
        }

        static void ExcluirCliente()
        {
            Console.WriteLine("Digite o nome do cliente que deseja excluir: ");
            string nome = Console.ReadLine();

            ClienteModel cliente = clientes.Find(c => c.nome == nome);

            if (cliente != null)
            {
                clientes.Remove(cliente);
                Console.WriteLine("Cliente excluído com sucesso.");
            }
            else
            {
                Console.WriteLine("Cliente não encontrado.");
            }
        }
    }
}

