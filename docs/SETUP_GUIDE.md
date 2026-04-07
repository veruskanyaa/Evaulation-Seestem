# Setup and Installation Guide

**BSIT Performance Rating System**
Prepared by: John Roque Batobalunos, Dianne Oloden, Yasmin G. Alimoren, Avriel Comodas, Jezzel Alfajando

---

## What You Need Before Starting

- A Windows 10 or 11 computer
- Internet connection (for downloading .NET SDK)
- The project folder (this folder you are reading from)

---

## Step 1: Install .NET 8 SDK

- Open your browser and go to: https://dotnet.microsoft.com/en-us/download/dotnet/8.0
- Under **SDK**, click the **Windows x64** installer
- Run the downloaded `.exe` file
- Click **Install**, then **Close** when done
- To verify it installed:
  - Press `Win + R`, type `cmd`, press Enter
  - Type `dotnet --version` and press Enter
  - You should see something like `8.0.xxx`
  - If you see an error, restart your computer and try again

---

## Step 2: Get the Project

**Option A: Clone with Git (recommended)**
- Install Git from: https://git-scm.com/download/win
- Open Command Prompt or Terminal
- Run:
```
git clone https://github.com/veruskanyaa/Evaulation-Seestem.git
```
- A folder called `Evaulation-Seestem` will be created

**Option B: Download as ZIP**
- Go to: https://github.com/veruskanyaa/Evaulation-Seestem
- Click the green **Code** button
- Click **Download ZIP**
- Extract the ZIP file to a folder on your computer

---

## Step 3: Open the Project Folder

- Open the downloaded/cloned folder
- The folder should contain files like:
  - `Program.cs`
  - `Evaluation-System.csproj`
  - A `Controllers/` folder
  - A `Views/` folder
  - A `Models/` folder

---

## Step 4: Open a Terminal in the Project Folder

**Option A: Using File Explorer**
- Open the project folder in File Explorer
- Click the address bar at the top
- Type `cmd` and press Enter
- A command prompt will open in that folder

**Option B: Using Windows Terminal**
- Right-click inside the project folder
- Select "Open in Terminal"

---

## Step 5: Restore Dependencies

- In the terminal, type:
```
dotnet restore
```
- This downloads all required packages
- Wait until you see "Restore completed"

---

## Step 6: Run the Application

- In the same terminal, type:
```
dotnet run
```
- Wait for the message: `Now listening on: http://localhost:5000`
- If it says a different port (like `http://localhost:5xxx`), use that URL instead

---

## Step 7: Open in Browser

- Open any browser (Chrome, Edge, Firefox)
- Go to: **http://localhost:5000**
- You should see the login page with the school logo

---

## Step 8: Stop the Application

- Go back to the terminal
- Press `Ctrl + C` to stop the server
- The application is now stopped

---

## Troubleshooting

| Problem | Solution |
|---------|----------|
| `dotnet` is not recognized | Restart your PC after installing .NET SDK |
| Port already in use | Close other running applications, or use `dotnet run --urls "http://localhost:5001"` |
| Database errors | Delete the `evaluation.db` file in the project folder, then run `dotnet run` again (this resets all data) |
| Build errors | Run `dotnet restore` first, then `dotnet run` |
| Page not loading | Make sure the terminal still shows "Now listening on..." |

---

## Quick Reference Commands

| Action | Command |
|--------|---------|
| Install packages | `dotnet restore` |
| Build without running | `dotnet build` |
| Run the app | `dotnet run` |
| Stop the app | `Ctrl + C` in terminal |
| Reset database | Delete `evaluation.db`, then `dotnet run` |

---

## Notes

- The database file (`evaluation.db`) is created automatically the first time you run the app
- Pre-loaded data includes 3 teachers, 4 subjects, and 3 sample students
- No need to install a separate database server -- SQLite runs as a file
