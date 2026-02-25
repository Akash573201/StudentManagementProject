<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddStudent.aspx.cs" Inherits="StudentManagementProject.AddStudent" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Add Student</title>

    <style>
        body {
            font-family: Arial;
            background: #f5f7ff;
            margin: 0;
            padding: 0;
        }

        .container {
            width: 520px;
            margin: 50px auto;
            padding: 30px;
            background: white;
            border-radius: 10px;
            box-shadow: 0px 0px 15px #ddd;
        }

        h2 {
            text-align: center;
            color: #2a4d69;
        }

        .message {
            background: #e3f2fd;
            padding: 12px;
            color: #0d47a1;
            text-align: center;
            font-size: 16px;
            border-radius: 6px;
            margin-bottom: 15px;
        }

        label {
            font-size: 16px;
            display: block;
            margin-top: 12px;
        }

        input, textarea {
            width: 100%;
            padding: 10px;
            border-radius: 5px;
            border: 1px solid #b0bec5;
            font-size: 15px;
        }

        .error {
            color: red;
            font-size: 14px;
        }

        .btn {
            width: 48%;
            padding: 12px;
            font-size: 16px;
            border: none;
            color: white;
            background: #2a4d69;
            margin-top: 20px;
            border-radius: 6px;
            cursor: pointer;
        }

        .btn:hover {
            background: #1f3a52;
        }

        .btn-view {
            background: #4caf50;
        }

        .btn-view:hover {
            background: #3b8d40;
        }
        .btn-back {
    padding: 12px 25px;
    background: #6c757d;     /* Grey color */
    color: white;
    border: none;
    border-radius: 6px;
    font-size: 16px;
    cursor: pointer;
    width: 200px;
    display: block;
    margin: 10px auto;
}

.btn-back:hover {
    background: #5a6268;
}

    </style>
</head>

<body>
    <form id="form1" runat="server">

        <div class="container">

            <h2>Add New Student</h2>

            <div class="message">
                Now you can add a new student into the system.
            </div>

            <!-- Student ID -->
            <label>Student ID</label>
            <asp:TextBox ID="txtId" runat="server" ></asp:TextBox>
            <asp:Label ID="lblIdError" runat="server" CssClass="error"></asp:Label>

            <!-- Name -->
            <label>Name</label>
            <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
            <asp:Label ID="lblNameError" runat="server" CssClass="error"></asp:Label>

            <!-- Age -->
            <label>Age</label>
            <asp:TextBox ID="txtAge" runat="server"></asp:TextBox>
            <asp:Label ID="lblAgeError" runat="server" CssClass="error"></asp:Label>

            <!-- Course -->
            <label>Course</label>
            <asp:TextBox ID="txtCourse" runat="server"></asp:TextBox>
            <asp:Label ID="lblCourseError" runat="server" CssClass="error"></asp:Label>

            <!-- Email -->
            <label>Email</label>
            <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
            <asp:Label ID="lblEmailError" runat="server" CssClass="error"></asp:Label>

            <!-- Phone -->
            <label>Phone</label>
            <asp:TextBox ID="txtPhone" runat="server"></asp:TextBox>
            <asp:Label ID="lblPhoneError" runat="server" CssClass="error"></asp:Label>

            <!-- Address -->
            <label>Address</label>
            <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="3"></asp:TextBox>
            <asp:Label ID="lblAddressError" runat="server" CssClass="error"></asp:Label>

            <!-- Success Message -->
            <asp:Label ID="lblResult" runat="server" Font-Size="16px"></asp:Label>

            <!-- Buttons -->
            <div style="margin-top: 10px;">
                <asp:Button ID="btnAdd" runat="server" Text="Add Student" CssClass="btn" OnClick="btnAdd_Click" />
                <asp:Button ID="btnView" runat="server" Text="View Students" CssClass="btn btn-view" OnClick="btnView_Click" />
                <br /><br />

<asp:Button ID="btnBack" runat="server" 
    Text="⬅ Back to Dashboard" 
    CssClass="btn-back" 
    OnClick="btnBack_Click" />



            </div>

        </div>

    </form>
</body>
</html>
