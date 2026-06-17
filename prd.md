# Stationery Shop Manager (Retail & Inventory) — PRD

Status: Draft
Version: 0.2
Date: 2026-05-22
Owner: <name>
Reviewers: <name>

## 1) Summary

WinForms desktop app for stationery shop CRUD workflows. Must follow course syllabus Weeks 1–8 only. Two-project solution: App.Core and App.WindowsApp.

## 2) Goals

- Manage products, customers, and orders via WinForms UI.
- Use syllabus patterns: event-driven UI, shell + content panel, UserControl views, mode-driven forms, BindingSource grids, service interfaces.
- Persist data with SQLite (local file), no ORM.

## 3) Non-goals

- No web, mobile, cloud, or multi-user.
- No auth/roles, payments, printers, barcode, or external integrations.
- No advanced analytics beyond grid views.

## 4) Users

- Owner: maintain catalog and view orders.
- Clerk: add/edit day-to-day data.

## 5) Scope (Functional Requirements)

FR-1 Products

- Add, Edit, View, Delete.
- Fields: Id (Guid), Name, Category (enum), Price (decimal), StockQty (int).
- Optional filter by Category (nullable enum).

FR-2 Customers

- Add, Edit, View, Delete.
- Fields: Id (Guid), Name, Phone, Email.

FR-3 Orders

- Create order: select Customer, add OrderItems.
- Fields: Id (Guid), Status (enum), Date.
- OrderItem: Product, Qty, UnitPrice, LineTotal.
- Delete with confirm dialog.

FR-4 Navigation Shell + Views

- MainForm = shell with side navigation buttons.
- Content panel swaps views at runtime.
- Views: DashboardView, ProductsView, CustomersView, OrdersView.
- View caching with Dictionary<Type, UserControl> and ShowView<T>(Func<T> factory).

FR-5 Mode-driven Forms

- Add/Edit/View modes via enum passed in constructor.
- View mode: fields ReadOnly, Save hidden.
- Edit mode: Save enabled, fields editable.

FR-6 Validation & Errors

- No required fields (user request). Saving allowed even if empty.
- Soft validation: use MessageBox to warn on empty/invalid values, but allow save.
- Use try/catch around service calls; show ex.Message.
- Confirm-before-delete pattern.

FR-7 Data Binding

- BindingSource used per grid.
- Grid refresh after Add/Edit/Delete.
- Selected row from \_bindingSource.Current.

## 6) UI/UX Requirements

- Controls: TextBox, Label, Button, ComboBox, NumericUpDown, DataGridView, ToolStrip, Panel, FlowLayoutPanel, TableLayoutPanel.
- ComboBox binds enums via Enum.GetValues.
- NumericUpDown Maximum set appropriately.
- DataGridView uses FullRowSelect and defined columns.

## 7) Data Model (App.Core)

- Product: Id, Name, Category, Price, StockQty.
- Customer: Id, Name, Phone, Email.
- Order: Id, Customer/CustomerId, Status, Date, Items.
- OrderItem: Id, Product/ProductId, Qty, UnitPrice.
- Enums: ProductCategoryEnum, OrderStatusEnum.

## 8) Services (App.Core)

- Interfaces: IProductService, ICustomerService, IOrderService.
- Methods: Add, GetAll, GetById, Update, Delete.
- Filtering by nullable enum for products.
- Seeding allowed for initial demo data.

## 9) Storage

- SQLite local file only, no ORM.
- Simple CRUD via ADO.NET or raw SQL commands.
- One local DB file stored alongside app or in user app data.
- Default DB path: LocalApplicationData/StationeryShopManager/app.db

## 10) Architecture

- App.Core: models, enums, interfaces, services, data access.
- App.WindowsApp: WinForms UI, views, forms, navigation shell.
- UI depends on Core; Core has no UI dependency.

## 11) Acceptance Criteria

- All views load without exceptions on Form_Load.
- CRUD works for Products/Customers/Orders.
- Grids refresh after CRUD.
- Confirm-before-delete enforced.
- Add/Edit/View modes behave as specified.
- Data persists via SQLite between app runs.

## 12) Milestones

- M1: Core models, enums, interfaces.
- M2: SQLite data access + services.
- M3: MainForm shell + navigation + view caching.
- M4: Products + Customers views/forms.
- M5: Orders view/form + DashboardView.
- M6: QA pass and fixes.

## 13) Decisions

- DB file: LocalApplicationData/StationeryShopManager/app.db
- DashboardView: counts for Products, Customers, Orders only
- ProductCategoryEnum: Pens, Pencils, Notebooks, Paper, ArtSupplies, OfficeSupplies, Accessories
- OrderStatusEnum: Pending, Processing, Completed, Cancelled
- OrderItem UI: OrderForm with items grid + add/remove panel
- Seeding: sample products/customers + one sample order if DB empty

## 14) Remaining TODOs

- None
