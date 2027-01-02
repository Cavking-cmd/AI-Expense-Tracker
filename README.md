# FinancePlatform

A personal finance web app: people sign in, record income and expenses, and set budgets.
This is the structure only. The services start and answer a status check, but they have no features or databases yet.

## How a request travels

```text
React (finance-web) -> ApiGateway -> the right service -> that service's own database (later)
```

## What each folder is for

| Folder | What it does | Address |
| --- | --- | --- |
| `frontend/finance-web` | The React + TypeScript screens people use. It only talks to the gateway. | http://localhost:5173 |
| `Gateway/ApiGateway` | The front door. It passes each request to the right service and has no business rules. | https://localhost:7000 |
| `Services/IdentityService` | Registration, login and permissions. | https://localhost:7001 |
| `Services/AccountService` | Bank accounts, wallets and balances. | https://localhost:7002 |
| `Services/TransactionService` | Income, expenses and transfers. | https://localhost:7003 |
| `Services/BudgetService` | Spending limits and savings goals. | https://localhost:7004 |
| `Services/AIService` | Later: explains spending and suggests savings. | https://localhost:7005 |
| `Services/ReportingService` | Later: monthly reports and exports. | https://localhost:7006 |
| `Services/NotificationService` | Later: emails and alerts. | https://localhost:7007 |
| `Services/BankIntegrationService` | Later: connecting real bank accounts. | https://localhost:7008 |
| `Shared/BuildingBlocks` | Shared code the services use. It never runs by itself. | |
| `Test` | Automated tests, one project for each of the four core services. | |
| `infrastructure/docker` | Later: files that start everything in containers. | |
| `infrastructure/messaging` | Later: RabbitMQ setup, for messages between services. | |

## Inside each service

| Folder | What goes in it |
| --- | --- |
| `Controllers` | The web addresses (endpoints) the service answers. |
| `Dtos` | The shapes of data coming in and going out, such as "create expense". |
| `Models` | The things the service stores, such as a transaction. |
| `Services` | The business rules, such as "an expense must be more than zero". |
| `Data` | The database connection (Entity Framework Core). |

`TransactionService` is the first service with real code. It uses the same layout as the e-commerce and church portal projects, in place of the empty `Dtos`, `Models` and `Data` folders:

| Folder | What goes in it |
| --- | --- |
| `Controllers` | The endpoints. They call the service and choose the status code. |
| `Services` | The business rules (`Interfaces` and `Implementations`). |
| `Repositories` | The only code that queries the database (`Interfaces` and `Implementations`). |
| `DataContext` | The Entity Framework Core connection and column rules. |
| `Core/Entities` | What gets stored, such as `Transaction`. |
| `Core/Dtos` | The shapes coming in and going out, and `BaseResponse`. |
| `Migrations` | Generated steps that create the database tables. |

## Inside the frontend's `src`

| Folder | What goes in it |
| --- | --- |
| `api` | Functions that call the gateway. |
| `components` | Reusable pieces, such as a button or a table. |
| `pages` | Whole screens, such as the dashboard. |
| `types` | TypeScript shapes that match the services' data. |

The empty `.gitkeep` files only hold empty folders in place for Git. Delete one once its folder has a real file.

## Two rules

1. A service never reads another service's database. It asks through an API or a message.
2. Services can use `BuildingBlocks`, but `BuildingBlocks` never uses a service. Accounts, transactions and budgets stay in their own services.

## Run it

1. In Visual Studio, right-click the solution and choose **Configure Startup Projects**.
2. Choose **Multiple startup projects**, then set `ApiGateway` and `TransactionService` to **Start**.
3. Press F5 and open https://localhost:7000/api/transactions/status. You should see `"status":"running"`.

Before using transactions for the first time, run these in `Services/TransactionService`, with your own MySQL password. The password is stored outside the project, so it is never committed.

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=localhost;port=3306;user=root;password=YOUR_PASSWORD;database=FinanceTransactionsDb"
dotnet ef database update
```

`TransactionService.http` has ready-made requests to save and list transactions.

For the frontend, run `npm run dev` in `frontend/finance-web` and open http://localhost:5173.
