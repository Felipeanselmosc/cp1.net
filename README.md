# RestSystem 🍽️

Sistema de gerenciamento para restaurantes desenvolvido em C# .NET 8.0.

## 📋 Descrição

O RestSystem é uma aplicação console que permite gerenciar clientes, garçons e reservas em um restaurante. O sistema oferece diferentes tipos de clientes com benefícios específicos e controle completo de reservas.

## 🏗️ Arquitetura

O projeto está dividido em duas partes principais:

- **Rest.Lib**: Biblioteca de classes com toda a lógica de negócio
- **Rest.Console**: Aplicação console com interface de usuário

### Estrutura do Projeto
```
Rest/
├── Rest.Console/          # Aplicação console
│   ├── Program.cs         # Programa principal
│   └── Rest.Console.csproj
├── Rest.Lib/              # Biblioteca de classes
│   ├── Classes.cs         # Classes do domínio
│   └── Rest.Lib.csproj
├── Rest.sln              # Arquivo de solução
├── .gitignore            # Arquivos ignorados pelo Git
├── .gitattributes        # Configurações do Git
└── README.md             # Este arquivo
```

## 👥 Tipos de Clientes

### 🌟 Cliente VIP
- **Desconto**: Personalizável (0-50%)
- **Benefícios**: Atendimento preferencial
- **Campos**: Nome, CPF, Telefone, Idade, % Desconto

### 👤 Cliente Regular
- **Desconto**: Nenhum
- **Benefícios**: Cadastro de preferências culinárias
- **Campos**: Nome, CPF, Idade, Preferências

### 🏢 Cliente Eventos
- **Desconto**: 10% fixo para eventos corporativos
- **Benefícios**: Reservas para grupos empresariais
- **Campos**: Nome, CPF, Idade, Empresa

## 👨‍🍳 Funcionários

### 🍽️ Garçom
- **Turnos**: Manhã, Tarde ou Noite
- **Experiência**: Controle de anos de experiência
- **Campos**: Nome, CPF, Matrícula, Turno, Anos de Experiência

## 📅 Sistema de Reservas

- **Horário de funcionamento**: 11:00 às 23:00
- **Capacidade**: 1 a 20 pessoas por reserva
- **Informações**: Data, horário, número de pessoas, cliente, garçom
- **Desconto automático**: Aplicado conforme tipo de cliente

## 🚀 Funcionalidades

1. **Cadastro de Clientes**
   - Cliente VIP
   - Cliente Regular  
   - Cliente Eventos

2. **Cadastro de Funcionários**
   - Garçons com turnos específicos

3. **Sistema de Reservas**
   - Agendamento com data e horário
   - Seleção de cliente e garçom
   - Controle de número de pessoas

4. **Relatórios**
   - Lista de clientes com descontos
   - Lista de garçons por turno
   - Lista completa de reservas

## 🛠️ Tecnologias

- **Framework**: .NET 8.0
- **Linguagem**: C# 12
- **Paradigma**: Programação Orientada a Objetos
- **Conceitos**: Herança, Polimorfismo, Abstração, Encapsulamento

## ⚡ Como Executar

### Pré-requisitos
- .NET 8.0 SDK instalado
- Visual Studio 2022 ou VS Code (opcional)

### Executando o projeto

1. **Clone o repositório:**
```bash
git clone <url-do-repositorio>
cd Rest
```

2. **Restaurar dependências:**
```bash
dotnet restore
```

3. **Executar o projeto:**
```bash
dotnet run --project Rest.Console
```

### Compilar a solução completa
```bash
dotnet build Rest.sln
```

## 📝 Uso do Sistema

Ao executar o programa, você verá o menu principal:

```
========================================
           SISTEMA RESTSYSTEM
========================================
1 - Cadastrar Cliente VIP
2 - Cadastrar Cliente Regular
3 - Cadastrar Cliente Eventos
4 - Cadastrar Garçom
5 - Fazer Reserva
6 - Listar Clientes
7 - Listar Garçons
8 - Listar Reservas
0 - Sair
========================================
```

### Fluxo de Uso Recomendado

1. **Cadastre garçons** (opção 4) para diferentes turnos
2. **Cadastre clientes** (opções 1, 2 ou 3) conforme o perfil
3. **Faça reservas** (opção 5) selecionando cliente e garçom
4. **Consulte relatórios** (opções 6, 7, 8) para acompanhar o negócio

## 🎯 Exemplos de Uso

### Cliente VIP com 15% de desconto
```
=== CADASTRO CLIENTE VIP ===
Nome: João Silva
CPF: 123.456.789-01
Telefone: (11) 99999-9999
Idade: 45
Desconto VIP (%): 15
```

### Reserva para 4 pessoas
```
=== FAZER RESERVA ===
Cliente: João Silva (Cliente VIP)
Garçom: Ana Costa (Turno: Noite)
Data da reserva: 15/09/2025
Horário: 19:30
Número de pessoas: 4
Desconto aplicado: 15%
```

## 🤝 Contribuição

1. Faça um fork do projeto
2. Crie uma branch para sua feature (`git checkout -b feature/nova-feature`)
3. Commit suas mudanças (`git commit -am 'Adiciona nova feature'`)
4. Push para a branch (`git push origin feature/nova-feature`)
5. Abra um Pull Request

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo `LICENSE` para mais detalhes.

## 📧 Contato

Para dúvidas ou sugestões, entre em contato através dos issues do GitHub.

---

**RestSystem** - Desenvolvido com ❤️ para facilitar o gerenciamento de restaurantes.