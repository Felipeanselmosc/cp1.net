using System;
using Rest.Lib;

namespace Rest.Console
{
    class Program
    {
        static Restaurante restaurante = new Restaurante();

        static void Main(string[] args)
        {
            CriarDadosTeste();

            bool continuar = true;
            while (continuar)
            {
                MostrarMenu();
                string opcao = System.Console.ReadLine()?.Trim() ?? "";

                switch (opcao)
                {
                    case "1":
                        CadastrarClienteVip();
                        break;
                    case "2":
                        CadastrarClienteRegular();
                        break;
                    case "3":
                        CadastrarClienteEventos();
                        break;
                    case "4":
                        CadastrarGarcom();
                        break;
                    case "5":
                        FazerReserva();
                        break;
                    case "6":
                        restaurante.ListarClientes();
                        break;
                    case "7":
                        restaurante.ListarGarcons();
                        break;
                    case "8":
                        restaurante.ListarReservas();
                        break;
                    case "0":
                        continuar = false;
                        break;
                    default:
                        System.Console.WriteLine("Opção inválida!");
                        break;
                }

                if (continuar)
                {
                    System.Console.WriteLine("\nPressione Enter para continuar...");
                    System.Console.ReadLine();
                }
            }

            System.Console.WriteLine("Obrigado por usar o RestSystem!");
        }

        static void MostrarMenu()
        {
            System.Console.Clear();
            System.Console.WriteLine("========================================");
            System.Console.WriteLine("           SISTEMA RESTSYSTEM");
            System.Console.WriteLine("========================================");
            System.Console.WriteLine("1 - Cadastrar Cliente VIP");
            System.Console.WriteLine("2 - Cadastrar Cliente Regular");
            System.Console.WriteLine("3 - Cadastrar Cliente Eventos");
            System.Console.WriteLine("4 - Cadastrar Garçom");
            System.Console.WriteLine("5 - Fazer Reserva");
            System.Console.WriteLine("6 - Listar Clientes");
            System.Console.WriteLine("7 - Listar Garçons");
            System.Console.WriteLine("8 - Listar Reservas");
            System.Console.WriteLine("0 - Sair");
            System.Console.WriteLine("========================================");
            System.Console.Write("Digite sua opção: ");
        }

        static string LerTexto(string campo)
        {
            string texto;
            do
            {
                System.Console.Write($"{campo}: ");
                texto = System.Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(texto))
                {
                    System.Console.WriteLine($"{campo} é obrigatório!");
                }
            } while (string.IsNullOrWhiteSpace(texto));
            return texto;
        }

        static int LerIdade()
        {
            int idade;
            do
            {
                System.Console.Write("Idade: ");
                if (int.TryParse(System.Console.ReadLine(), out idade) && idade > 0 && idade <= 120)
                {
                    break;
                }
                System.Console.WriteLine("Idade deve ser entre 1 e 120!");
            } while (true);
            return idade;
        }

        static string LerCPF()
        {
            string cpf;
            do
            {
                cpf = LerTexto("CPF");
                if (Pessoa.ValidarCPF(cpf))
                {
                    break;
                }
                System.Console.WriteLine("CPF inválido!");
            } while (true);
            return cpf;
        }

        static void CadastrarClienteVip()
        {
            System.Console.WriteLine("\n=== CADASTRO CLIENTE VIP ===");

            ClienteVip cliente = new ClienteVip();
            cliente.Nome = LerTexto("Nome");
            cliente.CPF = LerCPF();

            string telefone;
            do
            {
                telefone = LerTexto("Telefone");
                if (ClienteVip.ValidarTelefone(telefone))
                {
                    break;
                }
                System.Console.WriteLine("Telefone deve ter entre 10 e 11 números!");
            } while (true);

            cliente.telefone = telefone;
            cliente.SetIdade(LerIdade());

            int desconto;
            do
            {
                System.Console.Write("Desconto VIP (%): ");
                if (int.TryParse(System.Console.ReadLine(), out desconto) && desconto >= 0 && desconto <= 50)
                {
                    break;
                }
                System.Console.WriteLine("Desconto deve ser entre 0 e 50%!");
            } while (true);

            cliente.descontoVip = desconto;

            restaurante.AdicionarPessoa(cliente);
        }

        static void CadastrarClienteRegular()
        {
            System.Console.WriteLine("\n=== CADASTRO CLIENTE REGULAR ===");

            ClienteRegular cliente = new ClienteRegular();
            cliente.Nome = LerTexto("Nome");
            cliente.CPF = LerCPF();
            cliente.SetIdade(LerIdade());

            System.Console.WriteLine("Preferências culinárias (opcional):");
            cliente.preferencias = System.Console.ReadLine()?.Trim() ?? "";

            restaurante.AdicionarPessoa(cliente);
        }

        static void CadastrarClienteEventos()
        {
            System.Console.WriteLine("\n=== CADASTRO CLIENTE EVENTOS ===");

            ClienteEventos cliente = new ClienteEventos();
            cliente.Nome = LerTexto("Nome");
            cliente.CPF = LerCPF();
            cliente.empresa = LerTexto("Empresa");
            cliente.SetIdade(LerIdade());

            restaurante.AdicionarPessoa(cliente);
        }

        static void CadastrarGarcom()
        {
            System.Console.WriteLine("\n=== CADASTRO GARÇOM ===");

            Garcom garcom = new Garcom();
            garcom.Nome = LerTexto("Nome");
            garcom.CPF = LerCPF();
            garcom.matricula = LerTexto("Matrícula");

            System.Console.WriteLine("Turno de trabalho:");
            System.Console.WriteLine("1 - Manhã");
            System.Console.WriteLine("2 - Tarde");
            System.Console.WriteLine("3 - Noite");
            
            int turno;
            do
            {
                System.Console.Write("Escolha o turno (1-3): ");
                if (int.TryParse(System.Console.ReadLine(), out turno) && turno >= 1 && turno <= 3)
                {
                    break;
                }
                System.Console.WriteLine("Digite 1, 2 ou 3!");
            } while (true);

            switch (turno)
            {
                case 1: garcom.turno = "Manhã"; break;
                case 2: garcom.turno = "Tarde"; break;
                case 3: garcom.turno = "Noite"; break;
            }

            int anosExperiencia;
            do
            {
                System.Console.Write("Anos de experiência: ");
                if (int.TryParse(System.Console.ReadLine(), out anosExperiencia) && anosExperiencia >= 0)
                {
                    break;
                }
                System.Console.WriteLine("Anos de experiência deve ser maior ou igual a 0!");
            } while (true);

            garcom.anosExperiencia = anosExperiencia;

            restaurante.AdicionarPessoa(garcom);
        }

        static void FazerReserva()
        {
            System.Console.WriteLine("\n=== FAZER RESERVA ===");

            var clientes = restaurante.ObterClientes();
            var garcons = restaurante.ObterGarcons();

            if (clientes.Count == 0)
            {
                System.Console.WriteLine("Nenhum cliente cadastrado!");
                return;
            }

            if (garcons.Count == 0)
            {
                System.Console.WriteLine("Nenhum garçom cadastrado!");
                return;
            }

            System.Console.WriteLine("\nClientes:");
            for (int i = 0; i < clientes.Count; i++)
            {
                System.Console.WriteLine($"{i + 1} - {clientes[i].Nome} ({clientes[i].GetTipo()})");
            }

            int numCliente;
            do
            {
                System.Console.Write("Escolha o cliente: ");
                if (int.TryParse(System.Console.ReadLine(), out numCliente) && numCliente >= 1 && numCliente <= clientes.Count)
                {
                    break;
                }
                System.Console.WriteLine($"Digite um número entre 1 e {clientes.Count}!");
            } while (true);

            System.Console.WriteLine("\nGarçons:");
            for (int i = 0; i < garcons.Count; i++)
            {
                System.Console.WriteLine($"{i + 1} - {garcons[i].Nome} (Turno: {garcons[i].turno})");
            }

            int numGarcom;
            do
            {
                System.Console.Write("Escolha o garçom: ");
                if (int.TryParse(System.Console.ReadLine(), out numGarcom) && numGarcom >= 1 && numGarcom <= garcons.Count)
                {
                    break;
                }
                System.Console.WriteLine($"Digite um número entre 1 e {garcons.Count}!");
            } while (true);

            string data;
            do
            {
                System.Console.Write("Data da reserva (dd/mm/aaaa): ");
                data = System.Console.ReadLine()?.Trim() ?? "";
                if (Reserva.ValidarData(data))
                {
                    break;
                }
                System.Console.WriteLine("Data inválida! Use formato dd/mm/aaaa no futuro.");
            } while (true);

            string horario;
            do
            {
                System.Console.Write("Horário (HH:mm): ");
                horario = System.Console.ReadLine()?.Trim() ?? "";
                if (Reserva.ValidarHorario(horario))
                {
                    break;
                }
                System.Console.WriteLine("Horário inválido! Use formato HH:mm.");
            } while (true);

            int numeroPessoas;
            do
            {
                System.Console.Write("Número de pessoas: ");
                if (int.TryParse(System.Console.ReadLine(), out numeroPessoas) && numeroPessoas > 0 && numeroPessoas <= 20)
                {
                    break;
                }
                System.Console.WriteLine("Número de pessoas deve ser entre 1 e 20!");
            } while (true);

            restaurante.CriarReserva(clientes[numCliente - 1], garcons[numGarcom - 1], data, horario, numeroPessoas);
        }

        static void CriarDadosTeste()
        {
            ClienteVip c1 = new ClienteVip();
            c1.Nome = "João Silva";
            c1.CPF = "12345678901";
            c1.telefone = "(11) 99999-9999";
            c1.SetIdade(45);
            c1.descontoVip = 15;

            ClienteRegular c2 = new ClienteRegular();
            c2.Nome = "Maria Santos";
            c2.CPF = "98765432100";
            c2.SetIdade(32);
            c2.preferencias = "Comida italiana";

            ClienteEventos c3 = new ClienteEventos();
            c3.Nome = "Pedro Oliveira";
            c3.CPF = "11122233344";
            c3.empresa = "Tech Solutions Ltd";
            c3.SetIdade(38);

            Garcom g1 = new Garcom();
            g1.Nome = "Ana Costa";
            g1.CPF = "45678912300";
            g1.matricula = "GAR001";
            g1.turno = "Noite";
            g1.anosExperiencia = 5;

            Garcom g2 = new Garcom();
            g2.Nome = "Roberto Lima";
            g2.CPF = "33344455566";
            g2.matricula = "GAR002";
            g2.turno = "Tarde";
            g2.anosExperiencia = 3;

            restaurante.AdicionarPessoa(c1);
            restaurante.AdicionarPessoa(c2);
            restaurante.AdicionarPessoa(c3);
            restaurante.AdicionarPessoa(g1);
            restaurante.AdicionarPessoa(g2);
        }
    }
}