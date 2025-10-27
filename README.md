# Realmart E-Commerce Application

A scalable e-commerce application with ASP.NET Core Web API backend and Angular frontend.

## Features

### Backend (ASP.NET Core)
- ✅ 24+ mock products with realistic data
- ✅ Search by product name and description
- ✅ Filter by category and price range
- ✅ Pagination support
- ✅ Related products endpoint
- ✅ Categories endpoint
- ✅ CORS enabled for frontend integration

### Frontend (Angular)
- ✅ Modern Material Design UI
- ✅ Product listing with grid layout
- ✅ Search functionality
- ✅ Category dropdown filter
- ✅ Price range sliders
- ✅ Pagination with customizable page sizes
- ✅ Product details page with expandable sections
- ✅ Related products carousel
- ✅ Responsive design for mobile and desktop
- ✅ Loading states and error handling

## Quick Setup

### Backend Setup
```bash
cd backend/Realmart.Api
dotnet run
```
Backend will be available at: `https://localhost:7000`

### Frontend Setup
```bash
cd frontend/realmart_frontend
npm start
```
Frontend will be available at: `http://localhost:4200`

## API Endpoints

- `GET /api/products` - Search and filter products
- `GET /api/products/{id}` - Get product by ID
- `GET /api/products/{id}/related` - Get related products
- `GET /api/products/categories` - Get all categories

## Tech Stack

- **Backend**: ASP.NET Core 8.0, Entity Framework (in-memory), Swagger
- **Frontend**: Angular 20, Angular Material, TypeScript, SCSS
- **Features**: Search, Filtering, Pagination, Responsive Design

## Project Structure

```
Realmart/
├── backend/
│   └── Realmart.Api/
│       ├── Controllers/
│       ├── Models/
│       ├── Services/
│       └── Program.cs
└── frontend/
    └── realmart_frontend/
        ├── src/app/
        │   ├── components/
        │   ├── services/
        │   ├── models/
        │   └── app.routes.ts
        └── package.json
```

## Development Notes

- Backend uses in-memory data for simplicity
- Frontend includes comprehensive error handling
- All components are fully responsive
- Material Design components provide consistent UI
- Code is structured for easy modification and extension