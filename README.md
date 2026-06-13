# Unit Conversion API

A production-ready ASP.NET Core Web API built with .NET 8.0 that enables clients to convert numerical values between different units of measurement (e.g., length, temperature, weight/mass).

This project is structured as a professional, team-maintained solution following Clean Architecture principles, ensuring separate layers for core business logic, web host endpoints, and testing.

---

## Technical Stack & Architecture

- **Runtime & SDK**: .NET 8.0 (LTS)
- **Framework**: ASP.NET Core Web API (using Controllers)
- **Testing**: xUnit with AAA (Arrange-Act-Assert) pattern
- **OpenAPI**: Swagger/Swashbuckle integration (with automated XML documentation comments)
- **Structure**:
  - `UnitConversion.sln`: Solution orchestrator.
  - `src/UnitConversion.Core/`: Contains domain models (`Unit.cs`), custom exceptions (`Exceptions/`), interface contracts, and core implementation services (`Services/`). Contains no framework dependencies, ensuring high portability and testability.
  - `src/UnitConversion.Api/`: The entry point and API controller host. Handles routing, data annotation validations, CORS policies, global error handling via middleware, and Swagger UI configuration.
  - `tests/UnitConversion.Tests/`: Contains isolated xUnit tests validating conversion accuracy, edge-cases, validation logic, and error handling.

---

## Design Decisions & Trade-offs

### 1. Base-Unit Scaling & Offsetting Pattern (The $y = ax + b$ Formula)
- **The Problem**: A naive conversion system requires mapping rules between every unit pair. If we support $N$ units in a category, that requires $O(N^2)$ conversion combinations to be hardcoded, which becomes unmanageable as the system grows.
- **The Solution**: For each category, we define a "Base Unit" (e.g., *Meter* for Length, *Celsius* for Temperature, *Kilogram* for Weight). Every unit in a category defines its conversion parameters relative to this base unit using an affine transformation:
  $$\text{Value in Base Unit} = (\text{Value} \times \text{Scale}) + \text{Offset}$$
  
  To convert from unit $A$ to unit $B$:
  1. Convert value $A$ to the category's base unit.
  2. Convert the base unit value to unit $B$ using the inverse formula:
     $$\text{Result Value} = \frac{\text{Base Value} - \text{Offset}}{\text{Scale}}$$
  
- **Benefit**: This allows us to scale to hundreds of units in the future. To support a new unit, developers only need to define its relation to the base unit ($O(N)$ configuration space), and the system automatically gains the ability to convert it to and from all other units in that category ($O(N^2)$ functional coverage).
- **Application to Temperature**: This unified formula elegantly supports temperature offsets as well. For example, Kelvin's relation to Celsius is modeled as $\text{Scale} = 1.0, \text{Offset} = -273.15$, and Fahrenheit's as $\text{Scale} = 5/9, \text{Offset} = -160/9$.

### 2. Custom Exception-to-ProblemDetails Middleware
Instead of scattering try-catch blocks or leaking system exceptions in responses, a global `ExceptionHandlingMiddleware` intercepts errors:
- Known domain exceptions (like `UnitNotFoundException` or `MismatchedCategoryException`) are translated to appropriate HTTP status codes (e.g., `404 Not Found`, `400 Bad Request`).
- Outputs adhere to the **RFC 7807 ProblemDetails** standard format, providing clean, consistent, and structured API error responses to client applications.

### 3. XML Swagger Documentation Integration
We enabled XML documentation generation in `UnitConversion.Api.csproj`. This allows C# triple-slash comments on endpoints and request/response models to be rendered automatically inside Swagger UI, making the API self-documenting for frontend teams.

---

## Getting Started

### Prerequisites
- Install [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### 1. Clone & Build the Solution
Run the following commands in your terminal:
```bash
# Restore dependencies and build the solution
dotnet build
```

### 2. Run the Unit Tests
Execute the test suite using:
```bash
dotnet test
```
This runs 22 comprehensive test cases ensuring all calculations (temperature formulas, length mappings, weight scales, error logic) are correct.

### 3. Launch the API Server
Start the development server:
```bash
dotnet run --project src/UnitConversion.Api
```

Once started, the console will print the active ports. By default, you can open:
- **Interactive Web UI (Root)**: [http://localhost:5297/](http://localhost:5297/) (The gorgeous glassmorphism single-page application)
- **Swagger UI**: [http://localhost:5297/swagger](http://localhost:5297/swagger) (Interactive REST API documentation and query tester)

The web client runs completely client-side in the browser and calls the running backend API endpoints dynamically.

---

## API Documentation & Examples

### 1. Perform Conversion (GET)
- **Endpoint**: `/api/conversions/convert`
- **Params**:
  - `value` (double): The number to convert.
  - `from` (string): Source unit code.
  - `to` (string): Target unit code.
- **Example**: `GET http://localhost:5297/api/conversions/convert?value=10&from=m&to=ft`
- **Response** (`200 OK`):
  ```json
  {
    "sourceValue": 10,
    "from": "m",
    "to": "ft",
    "result": 32.808398950131235,
    "category": "Length"
  }
  ```

### 2. Perform Conversion (POST)
- **Endpoint**: `/api/conversions/convert`
- **Example**: `POST http://localhost:5297/api/conversions/convert`
- **Body**:
  ```json
  {
    "value": 100,
    "from": "C",
    "to": "F"
  }
  ```
- **Response** (`200 OK`):
  ```json
  {
    "sourceValue": 100,
    "from": "C",
    "to": "F",
    "result": 212,
    "category": "Temperature"
  }
  ```

### 3. Get All Supported Units
- **Endpoint**: `/api/units`
- **Response** (`200 OK`):
  ```json
  [
    {
      "code": "m",
      "name": "Meter",
      "category": "Length",
      "scale": 1,
      "offset": 0
    },
    {
      "code": "F",
      "name": "Fahrenheit",
      "category": "Temperature",
      "scale": 0.5555555555555556,
      "offset": -17.77777777777778
    }
  ]
  ```

### 4. Get All Unique Categories
- **Endpoint**: `/api/units/categories`
- **Response** (`200 OK`):
  ```json
  [
    "Length",
    "Temperature",
    "Weight"
  ]
  ```

### 5. Get Units for Category
- **Endpoint**: `/api/units/categories/{category}`
- **Example**: `GET http://localhost:5297/api/units/categories/Weight`
- **Response** (`200 OK`):
  ```json
  [
    {
      "code": "kg",
      "name": "Kilogram",
      "category": "Weight",
      "scale": 1,
      "offset": 0
    },
    {
      "code": "lb",
      "name": "Pound",
      "category": "Weight",
      "scale": 0.45359237,
      "offset": 0
    }
  ]
  ```

---

## Future Enhancements & Extensibility
If this service is scaled to support thousands of users and units:
1. **Database Integration**: Swap `UnitRegistry` with a SQL/NoSQL implementation backing the `IUnitRegistry` interface. This allows managing units dynamically without code redeployments.
2. **Caching**: Inject a caching decorator around `IUnitRegistry` to speed up unit fetching and category lists.
3. **Compound/Dimension Analysis**: Support conversions for compound units (like miles-per-hour to meters-per-second) by parsing and evaluating unit dimension formulas.
