# UI Layer

This folder is the **UI Layer** of the payroll module, as defined in the assessment architecture:

```
UI Layer (HTML / JS)
        ↓
API Controllers
        ↓
Service Layer
        ↓
Repository Layer
        ↓
Stored Procedures
        ↓
SQL Server Database
```

## Files

| File | Purpose |
|------|---------|
| `index.html` | HR payroll page — month selection, run payroll, results table |
| `app.js` | API calls, loading/error states, pagination, payslip modal |
| `styles.css` | Page layout and print-friendly payslip styles |

## How it connects

The UI Layer calls the REST API via `fetch`:

- `GET /api/employees`
- `POST /api/payroll/run`
- `GET /api/payroll/{month}/{year}`
- `GET /api/payroll/{runId}/slip/{employeeId}`

When the API is running, open **http://localhost:5044** to use this UI.
