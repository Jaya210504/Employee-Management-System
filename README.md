Employee Management Module
--Overview--
The Employee Management Module provides CRUD (Create, Read, Update, Delete) and search operations for managing employees and their assigned roles. It follows clean coding conventions, uses stored procedures for all database operations, and ensures validation rules are applied.

---Architecture & Conventions----
Three-Tier Architecture

Presentation Layer – UI (HTML, CSS, JS / ASP.NET / any frontend)

Business Logic Layer (BLL) – Application logic calling stored procedures

Data Access Layer (DAL) – Handles all DB calls via stored procedures

Coding Conventions

PascalCase → Stored Procedure names, table names, primary keys

camelCase → Variables in application code

Meaningful, descriptive names for all identifiers

Indentation, spacing, and inline comments for clarity

SQL standards followed (ANSI SQL)

--- Database Structure----
1. Employee Table
sql
Copy
Edit
CREATE TABLE Employee (
    EmpId INT PRIMARY KEY IDENTITY,
    EmpName VARCHAR(100) NOT NULL,
    LoginId VARCHAR(50) NOT NULL,
    ContactNo VARCHAR(15) NOT NULL,
    Gender VARCHAR(10) CHECK (Gender IN ('Male', 'Female')),
    Email VARCHAR(100) NOT NULL,
    Status VARCHAR(10) CHECK (Status IN ('Active', 'InActive')),
    ResignDate DATE NULL
);
2. RoleMaster Table
sql
Copy
Edit
CREATE TABLE RoleMaster (
    RoleId INT PRIMARY KEY IDENTITY,
    RoleName VARCHAR(50) NOT NULL,
    RoleDesc VARCHAR(200) NULL,
    IsActive BIT NOT NULL
);
3. EmployeeRoleMapping Table
sql
Copy
Edit
CREATE TABLE EmployeeRoleMapping (
    Id INT PRIMARY KEY IDENTITY,
    EmpId INT FOREIGN KEY REFERENCES Employee(EmpId),
    RoleId INT FOREIGN KEY REFERENCES RoleMaster(RoleId)
);
   ---Stored Procedures---
Insert/Update Employee with Roles
sp_InsertOrUpdateEmployeeWithRoles

Inserts a new employee with multiple roles

Updates an existing employee & resets roles

Checks for duplicate EmpName or LoginId

Get All Employees with Roles
sp_GetAllEmployees

Returns employee list with comma-separated role names

Status converted to "A" / "I" for display

Get Employee by ID
sp_GetEmployeeById

Returns single employee details with comma-separated role IDs for role checkbox pre-selection

Delete Employee
sp_DeleteEmployee

Deletes role mappings first, then the employee

--- Validation Rules--
EmpName – Required, unique

LoginId – Required, unique

ContactNo – Required, valid format (10 digits for India)

Gender – Required, Male/Female

Email – Required, valid format

Roles Allocated – At least one required

Status – Required, Active/InActive

ResignDate – Required if status is InActive

--UI Guidelines--
EmpName → Textbox (required)

LoginId → Textbox (required)

ContactNo → Textbox (required, numeric validation)

Gender → Dropdown (Male/Female)

Email → Textbox (required, regex validation)

Roles Allocated → Checkbox list populated from RoleMaster where IsActive = 1

Status → Dropdown (Active/InActive)

ResignDate → Datepicker (required when status is InActive)

-- Steps to Run--
Create a new database in SQL Server.

Run the table creation scripts.

Insert default roles into RoleMaster.

Run all stored procedure scripts.

Connect your application’s DAL to call these stored procedures.

