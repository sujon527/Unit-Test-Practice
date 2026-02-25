# Unit Test Practice

This repository contains a collection of C# classes and their corresponding unit tests, demonstrating best practices in unit testing and software design. The project is built using .NET 9.

## Table of Contents
- [Project Overview](#project-overview)
- [Project Structure](#project-structure)
- [Features](#features)
- [Technologies Used](#technologies-used)
- [How to Run Tests](#how-to-run-tests)
- [Best Practices](#best-practices)

## Project Overview
The `Unit-Test-Practice` project is a learning resource for implementing and testing core business logic in C#. It includes several domain models with common operations and a comprehensive suite of unit tests to ensure correctness and stability.

## Project Structure
- **DevCode**: Contains the core logic and domain models.
  - `BankAccount.cs`: Simple bank account management (Deposit, Withdraw).
  - `ParkingLot.cs`: Logic for managing vehicle parking spots.
  - `Product.cs`: Represents a product in a store.
  - `Store.cs`: Manages a collection of products.
- **DevCode.Tests**: Contains the unit tests using xUnit.
  - Test classes for each domain model in the `DevCode` project.

## Features
- **BankAccount**: Track balance, deposit funds, and withdraw with validation (insufficient funds, negative amounts).
- **ParkingLot**: Manage total and occupied spots, with logic to prevent over-parking or removing vehicles from an empty lot.
- **Store & Product**: Manage an inventory of products, ensuring data integrity (SKU uniqueness, price/quantity validation).

## Technologies Used
- **Language**: C# 13
- **Framework**: .NET 9
- **Testing Framework**: [xUnit](https://xunit.net/)
- **Assertion Library**: Built-in xUnit assertions

## How to Run Tests
To run the tests, ensure you have the .NET SDK installed. Navigate to the project root and run:

```bash
dotnet test
```

This command will restore dependencies, build the project, and execute all tests in the `DevCode.Tests` project.

## Best Practices
This project follows several industry-standard best practices:
- **Clean Architecture Principles**: Separation of concerns between domain logic and testing.
- **DRY (Don't Repeat Yourself)**: Reusable logic and test helper patterns.
- **Error Handling**: Robust validation and exception throwing for invalid state transitions.
- **Unit Testing**: 
  - Meaningful test names following the `Action_Should_Result` pattern (e.g., `Withdraw_Amount_DecreasesBalance`).
  - Isolated tests with no dependencies on external systems (DB, API, etc.).
  - Testing both happy paths and edge cases (e.g., negative amounts, full parking lots).
