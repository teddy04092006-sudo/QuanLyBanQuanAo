# Clothing Store Management System (Quản Lý Bán Quần Áo)

A **.NET** desktop/web clothing store management application (`QuanLyBanQuanAo.slnx`) with SQL database scripts (`Database/`).

## Architecture Overview

- `QuanLyBanQuanAo/`: Main application solution, UI, and business logic.
- `Database/`: SQL schema and seed scripts for products, inventory, orders, and customers.

## Local Setup

1. Initialize the database using the scripts in `Database/`.
2. Open `QuanLyBanQuanAo.slnx` in Visual Studio or run:
```bash
dotnet restore
dotnet build
```
