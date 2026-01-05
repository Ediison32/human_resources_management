TalentoPlus Employee Management System – .NET Module
Overview

TalentoPlus S.A.S. is a fictional company modernizing its Human Resources department. Previously, employee data was managed through Excel files sent by email, often outdated or incomplete. The HR team had to manually search and prepare documents for each employee.

This project provides a centralized solution with a web application and a REST API using ASP.NET Core and PostgreSQL, automating employee management and reducing manual work.

Features
1. Web Application (HR Administrator)

Employee Management: Create, edit, list, and delete employees. Assign employees to departments.

Excel Import: Upload an Excel file, validate, and process employee data to register or update records.

PDF Resume Generation: Generate a simple resume (PDF) with personal data, job info, education, department, and contact details.

2. Dashboard with AI

Statistics Cards: View key metrics like total employees, employees on vacation, or other custom metrics.

AI Queries: Ask questions in natural language (e.g., "How many employees are inactive?") and get answers based on the database.

3. REST API

Public Endpoints: List departments, accessible without authentication.

Protected Endpoints: Require JWT to access personal employee data or modify records.

Technologies & Libraries

.NET 9 / ASP.NET Core

Entity Framework Core – ORM for database access

PostgreSQL – Database

ASP.NET Core Identity – Authentication

EPPlus – Excel file processing

iTextSharp / QuestPDF – PDF generation

Swagger – API documentation

Optional AI Integration – Gemini, ChatGPT, or similar for natural language queries

How to Run

Clone the repository:

git clone <repository-url>


Configure the database connection in appsettings.json.

Apply migrations to create the database:

dotnet ef database update


Run the web application:

dotnet run --project WebApp


Run the API:

dotnet run --project Api


Access the web app in your browser (usually https://localhost:5001/swagger) and log in as an HR administrator.