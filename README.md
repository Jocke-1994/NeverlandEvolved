# NeverlandEvolved

**A REST API for keeping track of the games you own, the ones you're playing and what you thought of them.**

Users have a game library where each game is in the backlog, in progress or completed. They can review games with a rating and a comment, and the API calculates the average rating for each game.

This was my first ASP.NET Core Web API. The next version, with Clean Architecture, CQRS and JWT, is [NeverlandEvolved.API](https://github.com/Jocke-1994/NeverlandEvolved.API).

## Features

- **CRUD** for users, games and reviews.
- **Filtering** of games by genre and by status (`Backlog`, `InProgress`, `Completed`).
- **Average rating** per game, calculated from its reviews.
- **DTOs and AutoMapper** keep the database models out of the API contract.
- **Validation** with FluentValidation, run automatically on incoming requests.
- **Seed data** generated with Bogus, so the database has realistic users, games and reviews from the start.
- **API documentation** through OpenAPI and Scalar, plus a Postman collection.

## Endpoints

| Resource | Endpoints |
|:---|:---|
| **Games** | `GET /api/game` · `GET /api/game/{id}` · `POST` · `PUT /{id}` · `DELETE /{id}`<br>`GET /api/game/genre/{genre}` · `GET /api/game/status/{status}` · `GET /api/game/{id}/average-rating` |
| **Reviews** | `GET /api/review` · `GET /api/review/{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` |
| **Users** | `GET /api/user` · `GET /api/user/{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` |

## Data model

A user has many games and many reviews. A game belongs to one user and has many reviews. The UML diagram is in [`Docs/UML.png`](Docs/UML.png).

## Tech stack

| Part | Technology |
|:---|:---|
| **API** | C#, .NET 10, ASP.NET Core Web API, controller and service layers |
| **Data** | Entity Framework Core 10, SQL Server |
| **Mapping and validation** | AutoMapper, FluentValidation |
| **Test data** | Bogus |
| **Documentation** | OpenAPI, Scalar, Postman |

## Run locally

You need the .NET 10 SDK and SQL Server (for example SQL Server Express). The connection string is in `appsettings.Development.json`.

```bash
dotnet ef database update
dotnet run
```

In development, the API reference opens at `/scalar`. You can also import `Neverland Evolved.postman_collection.json` into Postman.

## Structure

```
NeverlandEvolved/
├── Controllers/   Game, Review and User endpoints
├── Services/      business logic behind interfaces
├── Models/        EF Core entities
├── DTOs/          request and response contracts
├── Profiles/      AutoMapper mappings
├── Validators/    FluentValidation rules
├── Data/          DbContext and seeding
└── Migrations/    EF Core migrations
```
