<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="StudentManagementProject.Dashboard" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Admin Dashboard</title>

    <style>
        body {
            font-family: Arial;
            background: #f5f7ff;
        }

        .container {
            margin-left: 260px;
            padding: 30px;
        }

        .sidebar {
            position: fixed;
            top: 0;
            left: 0;
            width: 240px;
            height: 100%;
            background: #13294b;
            padding-top: 40px;
            color: white;
        }

        .sidebar h2 {
            text-align: center;
            margin-bottom: 30px;
        }

        .sidebar a {
            display: block;
            padding: 14px 25px;
            margin: 8px 0;
            color: white;
            text-decoration: none;
            font-size: 18px;
        }

        .sidebar a:hover {
            background: #0d1e36;
        }

        .card {
            background: white;
            display: inline-block;
            padding: 25px;
            width: 330px;
            height: 120px;
            margin-right: 25px;
            font-size: 22px;
            border-radius: 10px;
            box-shadow: 0px 0px 10px #ddd;
        }

        .value {
            font-size: 35px;
            font-weight: bold;
            color: #2a4d69;
        }
        .submenu {
    display: none;
    margin-left: 20px;
}

.submenu .sub {
    font-size: 16px;
    padding: 10px 20px;
    background: #17375e;
}

.submenu .sub:hover {
    background: #0d1e36;
}

    </style>
</head>

<body>
    <!-- Sidebar -->
    <div class="sidebar">
        <h2>Admin Menu</h2>

        <a href="Dashboard.aspx">Dashboard</a>

        <!-- Manage Students Dropdown -->
        <a href="#" class="menu-link" onclick="toggleMenu(); return false;">
            Manage Students ▼
        </a>

        <div id="studentSubMenu" class="submenu">
            <a href="AddStudent.aspx" class="sub">➤ Add Student</a>
            <a href="ViewStudents.aspx" class="sub">➤ View Students</a>
        </div>

        <a href="Login.aspx">Logout</a>
    </div>

    <!-- Main Content -->
    <div class="container">
        <h1>Welcome, Admin</h1>

        <div class="card">
            Total Students:
            <div class="value">
                <asp:Label ID="lblTotalStudents" runat="server" Text="0"></asp:Label>
            </div>
        </div>

        <div class="card">
            Active Courses:
            <div class="value">
                <asp:Label ID="lblActiveCourses" runat="server" Text="0"></asp:Label>
            </div>
        </div>
    </div>

    <script>
        function toggleMenu() {
            var menu = document.getElementById("studentSubMenu");
            menu.style.display = (menu.style.display === "block") ? "none" : "block";
        }
    </script>

</body>
    </html>
