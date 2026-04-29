# Banking System API

A comprehensive .NET 8 Web API for managing banking operations including accounts, transactions, deposits, withdrawals, transfers, and holds.

## Features

- **Account Management**: Create and manage bank accounts
- **Deposits**: Add funds to accounts
- **Withdrawals**: Remove funds from accounts
- **Transfers**: Transfer funds between accounts
- **Holds**: Place and release holds on account funds
- **Transaction History**: Track all account transactions
- **Balance Management**: Separate actual balance and available balance (considering holds)

## Project Structure

```
BankingSystem/
├── BankingSystem.Api/          # Web API project
│   ├── Controllers/            # API controllers
│   └── Program.cs             # Application entry point
├── BankingSystem.Core/         # Core business logic
│   ├── DTOs/                  # Data Transfer Objects
│   ├── Enums/                 # Enumerations
│   ├── Interfaces/            # Service and repository interfaces
│   ├── Models/                # Domain models
│   ├── Repositories/          # In-memory repository implementations
│   └── Services/              # Business logic services
└── BankingSystem.sln          # Solution file
```

## Technologies

- .NET 8
- ASP.NET Core Web API
- Swagger/OpenAPI
- In-memory data storage

## Getting Started

### Prerequisites

- .NET 8 SDK

### Running the Application

1. Clone the repository
2. Navigate to the project directory
3. Run the application:

```bash
dotnet run --project BankingSystem.Api
```

4. Open your browser and navigate to `https://localhost:7xxx/swagger` (port may vary)

## API Endpoints

### Accounts

- `POST /api/accounts` - Create a new account
- `GET /api/accounts` - Get all accounts
- `GET /api/accounts/{id}` - Get account by ID
- `GET /api/accounts/number/{accountNumber}` - Get account by account number

### Transactions

- `POST /api/accounts/{id}/deposit` - Deposit funds
- `POST /api/accounts/{id}/withdraw` - Withdraw funds
- `POST /api/accounts/{id}/transfer` - Transfer funds to another account
- `GET /api/accounts/{id}/transactions` - Get transaction history

### Holds

- `POST /api/accounts/{id}/holds` - Place a hold on funds
- `POST /api/accounts/{id}/holds/{holdId}/release` - Release a hold
- `GET /api/accounts/{id}/holds` - Get active holds

## Example Requests

### Create Account

```json
POST /api/accounts
{
  "accountHolderName": "John Doe",
  "initialDeposit": 1000.00
}
```

### Deposit

```json
POST /api/accounts/{id}/deposit
{
  "amount": 500.00,
  "description": "Salary deposit"
}
```

### Withdraw

```json
POST /api/accounts/{id}/withdraw
{
  "amount": 200.00,
  "description": "ATM withdrawal"
}
```

### Transfer

```json
POST /api/accounts/{id}/transfer
{
  "amount": 300.00,
  "toAccountNumber": "ACC20260429010000001234",
  "description": "Payment to friend"
}
```

### Place Hold

```json
POST /api/accounts/{id}/holds
{
  "amount": 100.00,
  "reason": "Pending transaction",
  "expiresAt": "2026-05-01T00:00:00Z"
}
```

## Domain Models

### Account
- Unique ID and account number
- Account holder name
- Balance (actual balance)
- Available balance (balance minus active holds)
- Account status (Active, Inactive, Frozen, Closed)
- Creation and update timestamps

### Transaction
- Transaction type (Credit, Debit, Withdrawal, Deposit, Transfer, Hold, ReleaseHold)
- Amount
- Description
- Reference number (for transfers)
- Balance after transaction
- Transaction date

### Hold
- Amount held
- Reason for hold
- Status (Active, Released, Expired)
- Optional expiration date
- Creation and release timestamps

## Business Rules

1. **Deposits**: Can only be made to active accounts
2. **Withdrawals**: Require sufficient available balance
3. **Transfers**: Both accounts must be active, source must have sufficient available balance
4. **Holds**: Reduce available balance but not actual balance
5. **Account Numbers**: Auto-generated in format `ACCYYYYMMDDHHMMSSxxxx`

## License

MIT License