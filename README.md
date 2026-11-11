# EBANX Banking Challenge

API simples para gerenciar contas bancárias com depósitos, saques e transferências.

## Requisitos

- .NET 10 SDK
- Visual Studio Code ou terminal de linha de comando

## Como executar

```bash
cd Vendas_Mais1

dotnet restore

dotnet run --project Vendas_Mais1/Vendas_Mais1.csproj
```

A API fica disponível em:

- http://localhost:5073 (ou a porta indicada no console)
- Swagger em: http://localhost:5073/swagger

## Regras principais

- Depósitos aumentam o saldo da conta.
- Saques reduzem o saldo e invalidam quando o valor excede o saldo disponível.
- Transferências atualizam origem e destino de forma consistente e atômica.
- GETs são somente de consulta e não alteram o estado interno.
- A lógica de negócio foi separada da camada HTTP em um serviço in-memory.

## Testes

```bash
cd Vendas_Mais1
dotnet test Vendas_Mais1.Tests/Vendas_Mais1.Tests.csproj --nologo
```

Os testes cobrem criação de conta, depósitos, saques, saldo insuficiente e transferências.
