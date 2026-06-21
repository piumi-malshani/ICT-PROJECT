==================================================================
 RESIDENT MANAGEMENT SYSTEM  (C# Windows Forms + MySQL)
 Rebuilt to match the original PROJECT1
==================================================================

--------------------------------------------------
1. WHAT YOU NEED
--------------------------------------------------
- Visual Studio 2022 (with ".NET desktop development" workload)
- .NET 8 SDK (installed with the workload above)
- MySQL running locally. Easiest option: XAMPP (gives you MySQL +
  phpMyAdmin), the same setup shown in the original screenshots.

--------------------------------------------------
2. SET UP THE DATABASE (do this FIRST)
--------------------------------------------------
a) Start MySQL (e.g. start "MySQL" in the XAMPP control panel).
b) Open phpMyAdmin -> "SQL" tab.
c) Open the file  database_setup.sql , copy ALL of it, paste it in,
   and click "Go".
   This creates the "apartment_management" database with the
   "residents" and "visitors" tables plus sample data.

--------------------------------------------------
3. OPEN THE PROJECT
--------------------------------------------------
- Double-click  PROJECT1.sln  to open it in Visual Studio.
- The first time you build, Visual Studio downloads the MySql.Data
  NuGet package automatically (you need internet for this once).
  If it doesn't: right-click the project -> "Manage NuGet Packages"
  -> search "MySql.Data" -> Install.

--------------------------------------------------
4. CHECK THE DATABASE PASSWORD
--------------------------------------------------
Open  database.cs  and look at this line:

    "server=localhost;user=root;password=;database=apartment_management;"

- Default XAMPP has NO root password, so leave password empty.
- If your MySQL root has a password, put it after  password=

--------------------------------------------------
5. RUN IT  (press F5)
--------------------------------------------------
The app starts on the LOGIN page.

LOGIN ACCOUNTS
--------------
RESIDENT   : username = an apartment number you registered
             (sample account ->  username: 101   password: 1qaz2wsx)
             Goes to the Residential Dashboard.

SECURITY   : username must START WITH the letter "s"  (e.g. s1)
             password = security123
             Goes to the Security Dashboard.

MANAGEMENT : username = admin
             password = admin123
             Goes to the Management Dashboard
             (from here you can "Add New Resident").

You can change the SECURITY / MANAGEMENT passwords near the top of
LoginForm.cs.

--------------------------------------------------
6. HOW THE SCREENS CONNECT
--------------------------------------------------
LoginForm
   -> resident  -> ResidentialDashboard -> History
   -> security  -> SecurityDashboard
   -> admin     -> ManagementDashboard  -> RegisterForm

RegisterForm  -> after a successful registration goes to LoginForm.

--------------------------------------------------
7. WHERE EACH FILE GOES IN VISUAL STUDIO
--------------------------------------------------
All the files below live in the SAME project folder (next to the
.csproj). They are already organised that way in this folder, so you
don't have to move anything - just open the .sln.

  PROJECT1.sln ................ the solution file (open this)
  PROJECT1.csproj ............. the project file
  Program.cs .................. application start-up (Main)
  database.cs ................. the Database connection class
  Session.cs .................. remembers the logged-in apartment number

  RegisterForm.cs / .Designer.cs / .resx ......... Registration page
  LoginForm.cs / .Designer.cs / .resx ............ Login page
  ResidentialDashboard.cs / .Designer.cs / .resx . Resident page
  History.cs / .Designer.cs / .resx .............. Visitor history page
  SecurityDashboard.cs / .Designer.cs / .resx .... Security page
  ManagementDashboard.cs / .Designer.cs / .resx .. Management page

  database_setup.sql .......... run once in phpMyAdmin (NOT part of build)
  README.txt .................. this file

--------------------------------------------------
8. NOTES ON SMALL DIFFERENCES FROM THE ORIGINAL
--------------------------------------------------
- Apartment number: the written spec said "4 numbers", but your
  screenshots showed 3-digit numbers (101, 234) working. So the code
  accepts 3 or 4 digits. To force EXACTLY 4 digits, open RegisterForm.cs,
  find the apartment check, and change it to  Length != 4 .

- Security status update: the original had a bug ("input string TYU5678
  was not in a correct format") because it tried to read the vehicle
  number as a number. This version updates each row using a hidden
  database id instead, so changing a status to Accepted / Reject /
  Pending now saves correctly.

- The Back button was removed from the LoginForm, as the spec asked.
==================================================================
