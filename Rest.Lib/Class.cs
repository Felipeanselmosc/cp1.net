using System;
using System.Collections.Generic;

namespace Rest.Lib
{
    public abstract class Pessoa
    {
        // 1. public
        public string Nome = string.Empty;
        public string CPF = string.Empty;

        // 2. private
        private int idade;

        // 3. protected
        protected string codigo = string.Empty;

        // 4. internal
        internal string observacoes = string.Empty;

        // 5. protected internal
        protected internal void MostrarInfo()
        {
            Console.WriteLine($"Nome: {Nome}, CPF: {CPF}");
        }

        // 6. private protected
        private protected void ProcessarDados()
        {
            codigo = "PES" + DateTime.Now.Year;
        }

        // 7. private static
        private static bool ValidarCPFInterno(string cpf)
        {
            return !string.IsNullOrEmpty(cpf);
        }

        public abstract decimal CalcularDesconto();

        public virtual string GetTipo()
        {
            return "Pessoa";
        }

        public void SetIdade(int novaIdade)
        {
            if (novaIdade > 0)
                idade = novaIdade;
        }

        public int GetIdade()
        {
            return idade;
        }

        public static bool ValidarCPF(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf)) return false;
            cpf = cpf.Replace(".", "").Replace("-", "").Replace(" ", "");

            if (cpf.Length != 11) return false;

            for (int i = 0; i < cpf.Length; i++)
            {
                if (!char.IsDigit(cpf[i]))
                    return false;
            }

            return ValidarCPFInterno(cpf);
        }
    }

    public class ClienteVip : Pessoa
    {
        public string telefone = string.Empty;
        public int descontoVip = 0; // percentual de desconto

        public override decimal CalcularDesconto()
        {
            return descontoVip;
        }

        public override string GetTipo()
        {
            return "Cliente VIP";
        }

        public static bool ValidarTelefone(string telefone)
        {
            if (string.IsNullOrWhiteSpace(telefone)) return false;

            string apenasNumeros = "";
            for (int i = 0; i < telefone.Length; i++)
            {
                if (char.IsDigit(telefone[i]))
                    apenasNumeros += telefone[i];
            }

            return apenasNumeros.Length >= 10 && apenasNumeros.Length <= 11;
        }
    }

    public class ClienteRegular : Pessoa
    {
        public string preferencias = string.Empty;

        public override decimal CalcularDesconto()
        {
            return 0.00m; // sem desconto
        }

        public override string GetTipo()
        {
            return "Cliente Regular";
        }
    }

    public class ClienteEventos : Pessoa
    {
        public string empresa = string.Empty;

        public override decimal CalcularDesconto()
        {
            return 10.00m; // 10% desconto para eventos corporativos
        }

        public override string GetTipo()
        {
            return "Cliente Eventos";
        }
    }

    public abstract class Funcionario : Pessoa
    {
        public string matricula = string.Empty;

        public abstract void Trabalhar();
    }

    public class Garcom : Funcionario
    {
        public string turno = string.Empty; // manhã, tarde, noite
        public int anosExperiencia = 0;

        public override decimal CalcularDesconto()
        {
            return 0.00m;
        }

        public override string GetTipo()
        {
            return "Garçom";
        }

        public override void Trabalhar()
        {
            Console.WriteLine($"{Nome} está atendendo no turno da {turno} ({anosExperiencia} anos de experiência)");
        }
    }

    public class Reserva
    {
        public int id;
        public Pessoa cliente = null!;
        public Garcom garcom = null!;
        public string data = string.Empty;
        public string horario = string.Empty;
        public int numeroPessoas = 1;
        public decimal desconto;

        public void MostrarReserva()
        {
            Console.WriteLine($"\nReserva {id}: {cliente.Nome} atendido por {garcom.Nome}");
            Console.WriteLine($"Data: {data} às {horario} - {numeroPessoas} pessoas");
            Console.WriteLine($"Desconto aplicado: {desconto}%");
        }

        public static bool ValidarData(string dataStr)
        {
            if (DateTime.TryParseExact(dataStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime resultado))
            {
                return resultado.Date >= DateTime.Now.Date;
            }
            return false;
        }

        public static bool ValidarHorario(string horarioStr)
        {
            if (TimeSpan.TryParseExact(horarioStr, @"hh\:mm", null, out TimeSpan resultado))
            {
                // Horário de funcionamento: 11:00 às 23:00
                return resultado >= new TimeSpan(11, 0, 0) && resultado <= new TimeSpan(23, 0, 0);
            }
            return false;
        }
    }

    public class Restaurante
    {
        public List<Pessoa> pessoas = new List<Pessoa>();
        public List<Reserva> reservas = new List<Reserva>();
        private int proximoId = 1;

        public void AdicionarPessoa(Pessoa pessoa)
        {
            pessoas.Add(pessoa);
            Console.WriteLine($"{pessoa.GetTipo()} {pessoa.Nome} cadastrado!");
        }

        public void CriarReserva(Pessoa cliente, Garcom garcom, string data, string horario, int numeroPessoas)
        {
            Reserva reserva = new Reserva();
            reserva.id = proximoId++;
            reserva.cliente = cliente;
            reserva.garcom = garcom;
            reserva.data = data;
            reserva.horario = horario;
            reserva.numeroPessoas = numeroPessoas;
            reserva.desconto = cliente.CalcularDesconto();

            reservas.Add(reserva);
            Console.WriteLine($"Reserva confirmada! Desconto aplicado: {reserva.desconto}%");
        }

        public void ListarClientes()
        {
            Console.WriteLine("\n=== CLIENTES ===");
            foreach (Pessoa pessoa in pessoas)
            {
                if (!(pessoa is Funcionario))
                {
                    Console.WriteLine($"- {pessoa.Nome} ({pessoa.GetTipo()}) - Desconto: {pessoa.CalcularDesconto()}%");
                }
            }
        }

        public void ListarGarcons()
        {
            Console.WriteLine("\n=== GARÇONS ===");
            foreach (Pessoa pessoa in pessoas)
            {
                if (pessoa is Garcom)
                {
                    Garcom garcom = (Garcom)pessoa;
                    Console.WriteLine($"- {garcom.Nome} - Turno: {garcom.turno}");
                    garcom.Trabalhar();
                }
            }
        }

        public void ListarReservas()
        {
            Console.WriteLine("\n=== RESERVAS ===");
            foreach (Reserva reserva in reservas)
            {
                reserva.MostrarReserva();
            }
        }

        public List<Pessoa> ObterClientes()
        {
            List<Pessoa> clientes = new List<Pessoa>();
            foreach (Pessoa pessoa in pessoas)
            {
                if (!(pessoa is Funcionario))
                    clientes.Add(pessoa);
            }
            return clientes;
        }

        public List<Garcom> ObterGarcons()
        {
            List<Garcom> garcons = new List<Garcom>();
            foreach (Pessoa pessoa in pessoas)
            {
                if (pessoa is Garcom)
                    garcons.Add((Garcom)pessoa);
            }
            return garcons;
        }
    }
}