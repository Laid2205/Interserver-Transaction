# Interserver Transaction

Minimal implementation of the test task with three services:

- `ServiceA` starts the transaction through `POST /transactions`, calls services A and B asynchronously through RabbitMQ/MassTransit, then calls ServiceC synchronously through gRPC and returns the result.
- `ServiceB` is a MassTransit worker that responds to RabbitMQ requests.
- `ServiceC` is a gRPC service that performs the final validation.
- `Transaction.Contracts` contains shared RabbitMQ contracts and the gRPC proto.

## Run

Start RabbitMQ:

```powershell
docker compose up -d rabbitmq
```

Run the services in three terminals:

```powershell
dotnet run --project src\ServiceC
dotnet run --project src\ServiceB
dotnet run --project src\ServiceA --urls http://localhost:5000
```

Start a transaction:

```powershell
curl -X POST http://localhost:5000/transactions
```

Expected response:

```json
{
  "transactionId": "generated-guid",
  "serviceAOk": true,
  "serviceBOk": true,
  "serviceCOk": true,
  "success": true,
  "message": "Transaction completed through services A, B and C"
}
```
