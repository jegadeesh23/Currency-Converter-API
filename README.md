# Currency Converter API

A simple and production-ready ASP.NET Core Web API for converting currencies using configurable exchange rates stored in a local JSON file.

---

## Technology Stack

- ASP.NET Core Web API
- .NET 8
- Serilog
- Swagger / OpenAPI
- xUnit
- Moq
- FluentAssertions

---

## Features

- Currency conversion endpoint
- Exchange rates loaded from local JSON file
- Environment variable override support
- Global exception handling middleware
- Structured logging with Serilog
- Correlation ID support
- Swagger documentation
- Unit testing support
- Dynamic configuration reload (`reloadOnChange`)

---

## Supported Currencies

- USD
- INR
- EUR

---

## Project Structure

```text
CurrencyConverterAPI
│
├── Controllers
├── Services
├── Middleware
├── Models
├── Exceptions
├── Tests
├── Program.cs
└── exchangeRates.json
```

---

## Prerequisites

Install the following before running the application:

- .NET 8 SDK

Verify installation:

```bash
dotnet --version
```

Expected output:

```bash
8.x.x
```

---

## NuGet Packages Used

| Package | Purpose |
|---|---|
| Serilog.AspNetCore | Structured logging |
| Serilog.Sinks.Console | Console logging |
| Serilog.Sinks.File | File logging |
| Swashbuckle.AspNetCore | Swagger/OpenAPI |
| xUnit | Unit testing |
| Moq | Mocking |
| FluentAssertions | Readable assertions |

---

## Running the Application

### Restore packages

```bash
dotnet restore
```

### Run the application

```bash
dotnet run
```

---

## Swagger UI

After running the application, open:

```text
https://localhost:7152/swagger/index.html
```

---

## API Endpoint

### Convert Currency

```http
GET /convert
```

### Query Parameters

| Parameter | Type | Description |
|---|---|---|
| sourceCurrency | string | Source currency code |
| targetCurrency | string | Target currency code |
| amount | decimal | Amount to convert |

---

## Example Request

```http
GET /convert?sourceCurrency=USD&targetCurrency=INR&amount=10
```

---

## Example Success Response

```json
{
  "exchangeRate": 74,
  "convertedAmount": 740
}
```

---

## Example Error Response

```json
{
  "statusCode": 400,
  "message": "Unsupported source currency: AED"
}
```

---

## Exchange Rates Configuration

Exchange rates are stored in:

```text
exchangeRates.json
```

Example:

```json
{
  "USD_TO_INR": 74.00,
  "INR_TO_USD": 0.013,
  "USD_TO_EUR": 0.85,
  "EUR_TO_USD": 1.18,
  "INR_TO_EUR": 0.011,
  "EUR_TO_INR": 88.00
}
```

---

## Environment Variable Override

Exchange rates can be overridden using environment variables.

Example:

```bash
USD_TO_INR=81
```

---

## Logging

The application uses Serilog for:

- Console logging
- File logging
- Request logging
- Correlation ID tracking

Log files are generated inside:

```text
Logs/
```

---

## Running Unit Tests

```bash
dotnet test
```

---

## Error Handling

The API includes centralized exception handling middleware for:

- Invalid input validation
- Unsupported currencies
- Unhandled exceptions

Returns consistent JSON error responses with appropriate HTTP status codes.