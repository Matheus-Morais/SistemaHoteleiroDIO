# Hotel DIO - Sistema de Reservas

Sistema de hospedagem em console para realizar reservas em hotel. Desafio da trilha **.NET - Explorando a linguagem** (Digital Innovation One).

## Objetivo

- **Pessoa**: representa o hóspede.
- **Suite**: representa o tipo, a **capacidade** e o valor da diária.
- **Reserva**: relaciona hóspedes e suíte, calcula valor (método `CalcularValorDiaria`) e aplica **10% de desconto** para reservas **iguais ou maiores** que 10 dias.

## Regras e validações (desafio DIO)

1. **Capacidade**: não é possível realizar reserva em suíte com capacidade menor que a quantidade de hóspedes → lança `CapacidadeExcedidaException`.
2. **ObterQuantidadeHospedes**: retorna a quantidade total de hóspedes.
3. **CalcularValorDiaria**: retorna o valor (dias reservados × valor da diária da suíte).
4. **Desconto**: reserva com período **igual ou maior que 10 dias** recebe **10% de desconto**.

## Melhorias adicionais (.NET)

- **Testes unitários (xUnit)**: projeto `HotelDIO.Tests` com testes para quantidade de hóspedes, dias, valor com e sem desconto, exceção de capacidade, período inválido e parâmetros negativos da suíte.
- **Exceção customizada**: `CapacidadeExcedidaException` (herda `ArgumentException`) com propriedades `Capacidade` e `QuantidadeHospedes` para tratamento e logs.
- **Validações**: check-out deve ser posterior ao check-in; capacidade e valor da diária da suíte não podem ser negativos.

## Pré-requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) (projeto usa .NET 9)
- IDE com suporte a C# (VS Code, Visual Studio, Rider, etc.)

## Como executar

```bash
cd HotelDIO
dotnet run
```

## Como rodar os testes

```bash
dotnet test
```

## Estrutura do projeto

```
HotelDIO/
├── HotelDIO.sln                   # Solução (console + testes)
├── Program.cs                     # Exemplo de uso no console
├── Pessoa.cs                      # Hóspede (Nome, Sobrenome)
├── Suite.cs                       # Suíte (TipoSuite, Capacidade, ValorDiaria)
├── Reserva.cs                     # ObterQuantidadeHospedes, ObterQuantidadeDias, CalcularValorDiaria
├── CapacidadeExcedidaException.cs # Exceção quando hóspedes > capacidade
├── HotelDIO.csproj
├── README.md
└── tests/
    └── HotelDIO.Tests/
        ├── ReservaTests.cs         # 9 testes unitários (xUnit)
        └── HotelDIO.Tests.csproj
```

## Referências

- [Repositório do curso - trilha-net-explorando-desafio](https://github.com/digitalinnovationone/trilha-net-explorando-desafio)
