# EBANX Banking Challenge

API em ASP.NET Core para o desafio EBANX, com o contrato IPKISS em `/balance`, `/event` e `/reset`.

## Requisitos

- .NET 10 SDK
- Python 3 (para validar com o IPKISS)

## Executar

```bash
cd Ebanx
dotnet restore
dotnet run --project Ebanx/Ebanx.csproj
```

Por padrão, a API fica em:

- HTTP: http://localhost:8080
- Swagger: http://localhost:8080/swagger

## Contrato IPKISS

### Consultar saldo

```http
GET /balance?account_id=100
```

- Conta existente: `200 OK` com o saldo em texto, por exemplo `20`
- Conta inexistente: `404 Not Found` com corpo `0`

### Enviar evento

```http
POST /event
Content-Type: application/json

{"type":"deposit", "destination":"100", "amount":10}
```

Tipos suportados:

- `deposit`: cria ou credita a conta de destino.
- `withdraw`: debita o saldo disponível da conta de origem. Se insuficiente, transfere todo o saldo disponível, seguindo o comportamento do validador.
- `transfer`: move o saldo disponível da origem para a conta de destino.

Eventos bem-sucedidos retornam `201 Created`. Conta de origem inexistente retorna `404` com corpo `0`. Eventos inválidos retornam `400` com corpo `0`.

### Resetar estado

```http
POST /reset
```

Retorna `200 OK` com corpo `OK` e limpa todas as contas em memória.

## Concorrência e consistência

O estado do ledger é protegido por um único lock, garantindo operações atômicas entre depósitos, saques e transferências no servidor em memória.

## Testes

```bash
cd Ebanx
dotnet test Ebanx.Tests/Ebanx.Tests.csproj --nologo
```

Após iniciar a API em `http://localhost:8080`, obtenha o validador oficial do repositório `ebanx/ipkiss-test-evaluation` e execute:

```bash
curl -fsSL https://raw.githubusercontent.com/ebanx/ipkiss-test-evaluation/main/ipkiss_test.py -o ipkiss_test.py
python3 ipkiss_test.py http://localhost:8080
```

O resultado esperado é `Summary: 9/9 passed`.
