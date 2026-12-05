MINISTOREINVENTORY - SQL SERVER ADDITION

This ZIP keeps the original model, ui, repo, and service source files unchanged.
It adds a shared DbConnection.cs and separate *RepoDB.cs files, following the lecturer's RepoDB pattern.

IMPORTANT: These database repository classes are added alongside the existing file-based repositories.
The current service/UI code still calls the original file repositories, so the running console app will continue using .txt files until the service layer is deliberately changed to call the corresponding RepoDB class. This was left unchanged to preserve the code you have memorized.

SETUP
1. Open SSMS and connect to localhost using Windows Authentication.
2. Open database/CreateMiniStoreInventoryTables.sql and press Execute.
3. The script creates the MiniStoreInventory database if needed, then creates Category, Customer, Product, and Supplier tables.
4. DbConnection.cs uses: Server=localhost;Database=MiniStoreInventory;Trusted_Connection=True;TrustServerCertificate=True;
5. The project needs the Microsoft.Data.SqlClient NuGet package. The csproj includes it. Restore NuGet packages before building.

NOTE
The lecturer's slides add an Id property to the model and use Id for Update/Delete. To avoid changing your existing memorized model files or constructors, these RepoDB additions use Name as the matching field for Update/Delete. If duplicate names are allowed, more than one matching row may be affected. For the lecturer's exact Id-based implementation, the models and service layer would need a planned change.
