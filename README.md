# 📘 Student Management System  
A web-based student data management application built using **ASP.NET WebForms**, **C#**, **ADO.NET**, and **SQL Server**.  
This project implements complete **CRUD operations**, **search functionality**, **form validation**, and **role-based authentication** for admin users. 

---
## 📝 Overview  
The **Student Management System** is designed to simplify the process of managing student information within an institute.  
It provides a structured and secure platform where admin users can:

- Add new students  
- View and search student records  
- Edit and update student details  
- Delete records  
- Access dashboards with real-time statistics  

The system uses **stored procedures** for all database operations, ensuring security, performance, and data integrity.

---

## ⭐ Features

### 🔐 **Authentication**
- Admin login with credential verification  
- Session-based access control  
- Unauthorized access prevention  

### 📊 **Dashboard**
- Displays total number of students  
- Displays total active courses  
- Data fetched dynamically using stored procedures  

### 🧾 **Add Student**
- Form with validation for ID, Name, Age, Course, Email, Phone & Address  
- Duplicate check for:
  - Student ID  
  - Email  
  - Phone number  
- Validation using **Regular Expressions**  
- User-friendly success/error messages  

### 🔍 **View & Search Students**
- GridView display with:
  - Pagination  
  - Sorting  
  - Filtering  
- Search by:
  - ID  
  - Name  
  - Course  
  - Phone  
  - Address  
- Smooth UI interaction using JavaScript for edit panel scroll  

### ✏ **Update Student**
- Pre-filled edit panel  
- Validation for all fields  
- Duplicate Email/Phone check (handled by stored procedures)  
- Secure update functionality using ADO.NET  

### ❌ **Delete Student**
- Delete with confirmation  
- Clean removal using stored procedure  

---

## 🛠️ Technologies Used

### 🎨 **Frontend**
- ASP.NET WebForms  
- HTML5, CSS3  
- JavaScript  
- AJAX  
- Master Pages  
- User Controls  

### ⚙️ **Backend**
- C# (.NET Framework)  
- ADO.NET  
- SQL Server 2019  
- Stored Procedures  

### 🧱 **ADO.NET Components**
- `SqlConnection`  
- `SqlCommand`  
- `SqlDataAdapter`  
- `SqlDataReader`  
- `DataTable`  
- `ViewState`  
- `Session`  

---

## 🗄️ Database Structure

### **Table: Students**

| Column     | Type           | Description               |
|------------|----------------|---------------------------|
| Id         | INT (Primary)  | Unique Student ID         |
| Name       | NVARCHAR(100)  | Student name              |
| Age        | INT            | Student age               |
| Course     | NVARCHAR(100)  | Course enrolled           |
| Email      | NVARCHAR(100)  | Unique email address      |
| Phone      | NVARCHAR(20)   | Unique phone number       |
| Address    | NVARCHAR(200)  | Residential address       |

---

## 🧩 Stored Procedures Included

- `SP_InsertStudent`  
- `SP_UpdateStudent`  
- `SP_DeleteStudent`  
- `SP_GetStudents`  
- `SP_GetStudentById`  
- `SP_SearchStudent`  
- `SP_CheckDuplicateId`  
- `SP_CheckDuplicateEmail`  
- `SP_CheckDuplicatePhone`  

Stored procedures ensure:
- SQL Injection prevention  
- Faster execution  
- Clear separation of logic  

---

## 📂 Project Structure
StudentManagementProject/
│
├── AddStudent.aspx
├── AddStudent.aspx.cs
├── ViewStudents.aspx
├── ViewStudents.aspx.cs
├── Dashboard.aspx
├── Login.aspx
│
├── App_Data/
├── Scripts/
├── Content/
├── Site.Master
│
└── Web.config

### How to Run the Project

1️⃣ Clone the repository
```bash
git clone https://github.com/<your-username>/StudentManagementProject.git
2️⃣ Open in Visual Studio
* Open .sln file
* Restore NuGet packages (if required)
3️⃣ Configure Database
* Create a new SQL Server database
* Run the SQL scripts (tables + stored procedures)
4️⃣ Update Web.config
* Add your connection string:
      <connectionStrings>
         <add name="con"
              connectionString="Data Source=YOUR-SERVER;Initial Catalog=YOUR-DATABASE;Integrated Security=True"
              providerName="System.Data.SqlClient" />
      </connectionStrings>
5️⃣ Run the application
* Press F5 or click Start in Visual Studio.
--------------------------------------------------------------
## 🧪Testing Scenarios
     - Add student with valid and invalid data
     - Search students by multiple filters
     - Try to add duplicate Email/Phone → Should show error
     - Update an existing student
     - Delete a student and confirm record removal
     - Check session handling by directly accessing dashboard
--------------------------------------------------------------
🤝 Contributing
       Contributions, issues, and feature requests are welcome.Feel free to open an issue or submit a pull request.
📄 License
       This project is licensed under the MIT License.
👤 Author
      Akash
      Developer | C# | ASP.NET | SQL Server
-------------------------------------------------------------
-------------------------------------------------------------

