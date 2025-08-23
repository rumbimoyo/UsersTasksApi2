# UsersTasksApi
This is a simple Web API project made with ASP.NET Core. It helps manage users and their tasks. You can add, view, update, or delete users and tasks.
## What’s Done So Far
### Part 1: Starting the Project
- I created the project using ASP.NET Core Web API.
- I added folders for Models, Repositories, and Controllers.
- The database connection was set in the `appsettings.json` file.
### Part 2: Creating Models and Database Context
- I made two models: `User` and `UserTask`.
- A user can have many tasks (one-to-many relationship).
- I added a `DbContext` class (AppDbContext) and set it up to connect to SQL Server.
### Part 3: CRUD Operations
- I made controller files to:
  - Add, get, update, and delete users.
  - Add, get, update, and delete tasks.
- I used repositories to handle the database actions.
### Part 4: Swagger and Filtering Tasks
- I added Swagger to the project so that I can test and document all the API endpoints.
- When you run the project, go to https://localhost:5268/swagger to see and try out all the endpoints.
- I also added filters to get tasks based on:
  - Keywords
  - Due date
  - Task status (active, expired)
  - Tasks by user
## How to Run This Project
1. Open the project in Visual Studio or VS Code.
2. Make sure SQL Server is running (or update the connection string).
3. Open the terminal in the project folder and type:

https://localhost:5268/swagger
5. Use Swagger to test the API.

## Tools Used
- ASP.NET Core
- Entity Framework Core
- SQL Server
- Swagger (for testing the API)
## Note
- I tried parts of part 5, however did not complete it 
