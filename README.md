# MealPlan.Ingredients.Api

Minimal API built on .NET 10 using Clean Architecture.

## Projects

- `MealPlan.Ingredients.Domain` — entities, no dependencies
- `MealPlan.Ingredients.Application` — repository interface and DTOs, depends on Domain
- `MealPlan.Ingredients.Infrastructure` — EF Core (in-memory) `DbContext` and JSON seed data, depends on Application
- `MealPlan.Ingredients.Repository` — `IIngredientRepository` implementation over the `DbContext`, depends on Application and Infrastructure
- `MealPlan.Ingredients.Api` — minimal API host, depends on Application, Infrastructure, and Repository

## Run

```
dotnet run --project src/MealPlan.Ingredients.Api
```

## Endpoints

All under `/ingredients`:

| Method   | Path    | Answers                                                    |
| -------- | ------- | ---------------------------------------------------------- |
| `GET`    | `/`     | 200 with every ingredient                                  |
| `GET`    | `/{id}` | 200 with the ingredient, or 204 when there is none         |
| `POST`   | `/`     | 201 with the new ingredient, 400, or 401                   |
| `PUT`    | `/{id}` | 200 with the updated ingredient, 400, 401, or 404          |
| `DELETE` | `/{id}` | 204, 401, or 404                                           |

## Ingredient fields

| Field                | Rule                                                                     |
| -------------------- | ------------------------------------------------------------------------ |
| `name`               | Required, max 100                                                        |
| `category`           | Required, max 50 (for example `protein`, `vegetable`, `grain`, `sauce`)  |
| `allergens`          | Required, max 20 entries, each max 50 characters                         |
| `default_serving_g`  | Grams in one person's serving, 1 to 1000                                 |
| `prep_minutes`       | Minutes to prepare, 0 to 1440                                            |
| `cook_minutes`       | Minutes to cook, 0 to 1440                                               |
| `cooking_step`       | Required, max 500. One sentence on how it is cooked. `{amount}` is replaced by the client with the amount in grams |
| `nutrition_per_100g` | Required: `calories` 0 to 1000, `carbs_g`, `protein_g`, `fat_g` 0 to 100 |

The starter cooking times, portions and nutrition values in the seed file are estimates.

## Sign-in

Reading is open to everyone. `POST`, `PUT` and `DELETE` need a signed-in user and answer 401
otherwise.

This API has no sign-in of its own: it accepts the `mealplan.auth` cookie issued by
`MealPlan.MealPlan.Api`. For that to work both APIs must read the same data-protection keys.
By default each uses `%LOCALAPPDATA%\MealPlan\DataProtectionKeys`; set `DataProtection:KeysPath`
to the same folder in both to use another location (required when they run as different
users or on different machines). See `Auth/AuthenticationExtensions.cs`.
