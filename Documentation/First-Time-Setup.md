# PISMS First-Time Setup and Demonstration Guide

## Start the application

1. Start SQL Server LocalDB.
2. Open Visual Studio Terminal in the project directory.
3. Run:

```powershell
dotnet restore .\PISMS_Project.csproj
dotnet build .\PISMS_Project.csproj
dotnet ef database update --project .\PISMS_Project.csproj
dotnet run --project .\PISMS_Project.csproj --launch-profile http
```

4. Open `http://localhost:5297`.

## Development accounts

| Role | Username | Password |
|---|---|---|
| Administrator | `admin` | `Admin1234` |
| Cashier | `cashier` | `Cashier123!` |
| Pharmacist | `pharmacist` | `Pharmacist123!` |

These credentials are for local development only.

## Recommended data-entry order

### Administrator

1. Create insurers, for example:
   - `Employer Full Coverage` — `100%`
   - `RSSB` — enter the approved policy percentage.
2. Create users if additional accounts are required.
3. Confirm that the administrator account remains active.

### Pharmacist

1. Create a supplier:
   - Name: `Kigali Medical Suppliers`
   - Phone: `+250788123456`
   - Address: `Kigali, Rwanda`
2. Create medicines:
   - `Paracetamol`, category `Painkiller`, price `500`, quantity `0`.
   - `Amoxicillin`, category `Antibiotic`, price `1200`, quantity `0`, prescription-only enabled.
3. Receive stock:
   - Paracetamol: quantity `100`, unit cost `300`.
   - Amoxicillin: quantity `50`, unit cost `800`.
4. Use a future expiry date.
5. Create a customer and record a prescription for prescription-only medicines.

### Cashier

1. Register or select a customer.
2. Add medicines to the cart.
3. Enter a prescription number for prescription-only medicines.
4. Select an insurer if applicable.
5. Enter payment.
6. Confirm the sale.
7. Print the receipt.

## Demonstration calculation

- Paracetamol: `3 × 500 = 1,500 RWF`
- Amoxicillin: `2 × 1,200 = 2,400 RWF`
- Total: `3,900 RWF`
- Amount paid: `5,000 RWF`
- Expected change without insurance: `1,100 RWF`

For 100% insurance coverage:

- Insurance pays: `3,900 RWF`
- Patient amount: `0 RWF`

## Database connection test

After administrator login, open:

```text
http://localhost:5297/Database/TestConnection
```

A successful response confirms that the application can reach `PISMSystem` through SQL Server LocalDB.

## Phone format

Use the Rwanda international format:

```text
+250788123456
```

The application requires `+250` followed by exactly nine digits.
