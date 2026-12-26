# 👋 Hello developer!

This is a C# with ASP.NET Core and Razor Pages project template. Check our [tutorials for frontend development](https://www.w3schools.com/where_to_start.asp) to learn the basics of [HTML](https://www.w3schools.com/html/default.asp), [CSS](https://www.w3schools.com/css/default.asp). If you're new to Java, check out our Java tutorial [C#](https://www.w3schools.com/cs) Also, to learn more about ASP.NET Core and Razor Pages, check out the ASP.NET Core Razor Pages tutorial. 💻

## Knowledge requirements

To be able to fully understand and modify this project, you should know (or learn):

[C#](https://www.w3schools.com/cs)
[ASP.NET](https://www.w3schools.com/asp/default.asp)
[Razor](https://www.w3schools.com/asp/webpages_razor.asp)

## 🔨 How to Build and Run Locally

If the `blank` executable is locked by a running process, follow these steps in your terminal to perform a clean rebuild:

### 1. Stop any running `blank` or `dotnet` processes
```bash
pkill -9 blank; pkill -9 dotnet
```

### 2. Build the project to verify there are no errors
```bash
dotnet build
```
> **Expected output:** `Build succeeded. 0 Warning(s) 0 Error(s)`

### 3. Start the compiled application in the background using the newly built binary (reading http://0.0.0.0:3000 from launchSettings.json) and writes all logs to log.out
```bash
nohup dotnet run --no-build > log.out 2>&1 &
```

### 4. Verify the server is listening on port 3000
```bash
cat log.out
```
> **Expected output:** `Now listening on: http://localhost:3000`


## 🎨 Where to find everything?

The project is structured as follows:

Pages folder contains the Razor Pages.
wwwroot folder contains the static resources (e.g., HTML, CSS, JavaScript files).
appsettings.json contains the application properties.

### Database

Dynamic spaces can use [SQLite](https://www.sqlite.org/docs.html) database.  
The database file is called `database.db`. It is placed inside the `w3s-dynamic-storage` folder.  
SQLite connection path to the database is `w3s-dynamic-storage/database.db` which you can use to connect to the SQLite database programmatically.   

---  
**Do not change the `w3s-dynamic-storage` folder name or `database.db` file name!**  
**By changing the `w3s-dynamic-storage` folder name or `database.db` file name, you risk the space not working properly.**

## 🔨 Please note

For now, files created/uploaded or edited from within the terminal view will not be backed up or synced.
When you're in the editor, the dev server will automatically be running and any changes you make will automatically restart the app. Once you exit the editor, your app will be served by Kestrel.

## ⛑ Need support?

Join our Discord community and ask questions in the #aspnet-core-razor-pages-general channel to get your project on the next level.
Send us a ticket if you have any technical issues with the project."
