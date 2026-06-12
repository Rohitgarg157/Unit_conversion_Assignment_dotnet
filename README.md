# Unit Conversion API

ASP.NET Core Web API that converts numeric values between units of measurement. Supported categories are **length**, **temperature**, **weight/mass**, and **currency**.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or the SDK version targeted in `Unit_Conversion_Api.csproj`)

## Run locally

```bash
cd Unit_Conversion_Api
dotnet restore
dotnet run
```

The API listens on **http://localhost:5226** by default (see `Properties/launchSettings.json`).

In Development, **Swagger UI** is served at the root URL (`http://localhost:5226`). The OpenAPI document is at `/swagger/v1/swagger.json`.

## API endpoints

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/api/units` | List all supported units and aliases |
| `GET` | `/api/conversion?value={n}&fromUnit={unit}&toUnit={unit}` | Convert using query parameters |
| `POST` | `/api/conversion` | Convert using a JSON body |

### Example: convert meters to feet

```http
GET http://localhost:5226/api/conversion?value=1&fromUnit=meter&toUnit=foot
```

```json
{
  "inputValue": 1,
  "fromUnit": "meter",
  "toUnit": "foot",
  "category": "Length",
  "result": 3.280839895
}
```

### Example: convert Celsius to Fahrenheit

```http
POST http://localhost:5226/api/conversion
Content-Type: application/json

{
  "value": 100,
  "fromUnit": "celsius",
  "toUnit": "fahrenheit"
}
```

Unit names are case-insensitive and support common aliases (for example `m`, `ft`, `kg`, `lb`, `usd`, `gbp`, `inr`).

### Example: convert US dollars to Indian rupees

```http
POST http://localhost:5226/api/conversion
Content-Type: application/json

{
  "value": 100,
  "fromUnit": "dollar",
  "toUnit": "rupee"
}
```

> **Note:** Weight/mass uses `pound` (`lb`). British pound currency uses `gbp`, `sterling`, or `pound-sterling`. Currency exchange rates are hardcoded static values, not live market rates.

## Project structure

```
Controllers/     HTTP endpoints
Domain/          Unit categories and definitions
Models/          Request/response DTOs
Services/        Conversion logic and unit registry
```

## Design decisions

**Registry + base-unit conversion.** Each unit defines how to convert to and from a category base unit (meter, kilogram, celsius, US dollar). Linear units use a multiplier; temperature uses formulas. Adding a new unit means registering one `UnitDefinition` without changing the conversion service.

**Separation of catalog and logic.** `UnitRegistry` owns the hardcoded unit data. `UnitConversionService` only orchestrates lookup and conversion. This keeps the API ready for a future data source (database, config file, or external service) when the catalog grows.

**Singleton registry, scoped service.** The unit catalog is immutable at runtime and registered as a singleton. The conversion service is scoped for consistency with typical ASP.NET Core patterns if request-scoped dependencies are added later.

**GET and POST conversion.** `GET` supports quick testing and simple clients; `POST` is better for structured integration and larger payloads.

## Supported units

| Category | Units |
|----------|-------|
| Length | meter, kilometer, centimeter, millimeter, mile, yard, foot, inch |
| Temperature | celsius, fahrenheit, kelvin |
| Weight | kilogram, gram, milligram, pound, ounce, ton (metric) |
| Currency | dollar (USD), pound-sterling (GBP), rupee (INR) |
