<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewStudents.aspx.cs" Inherits="StudentManagementProject.ViewStudents" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Student Records</title>

    <style>
        body {
            background: #eef2f7;
            font-family: Arial;
        }

        .container {
            width: 70%;
            margin: auto;
            margin-top: 30px;
        }

        h2 {
            text-align: center;
            color: #0a3d62;
            margin-bottom: 25px;
        }

        .search-box {
            background: #ffffff;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 0 10px #d0d0d0;
            text-align: center;
            margin-bottom: 25px;
        }

        .dropdown, .input-box {
            padding: 12px;
            width: 250px;
            border-radius: 6px;
            border: 1px solid #ccc;
            font-size: 15px;
            margin-right: 10px;
        }

        .btn-search, .btn-viewall {
            padding: 12px 25px;
            font-size: 16px;
            border-radius: 6px;
            border: none;
            cursor: pointer;
            color: white;
        }

        .btn-search { background: #007bff; }
        .btn-viewall { background: #28a745; }

        .message {
            text-align: center;
            font-size: 18px;
            margin-bottom: 15px;
        }

        .success { color: green; }
        .error { color: red; }

        .edit-panel {
            background: #f1f6ff;
            padding: 20px;
            margin-top: 25px;
            border-radius: 15px;
            display: none;
        }

        .edit-panel input, textarea {
            width: 100%;
            padding: 12px;
            border-radius: 6px;
            border: 1px solid #bbb;
            margin-bottom: 10px;
        }

        .btn-update {
            background: #0066cc;
            padding: 12px;
            width: 100%;
            border: none;
            border-radius: 6px;
            color: white;
            font-size: 17px;
        }
       
/* ----- TABLE WRAPPER ----- */
.table-container {
    width: 90%;
    margin: 25px auto;
    text-align: center;
}

/* ----- TABLE DESIGN ----- */
.pro-table {
    width: 100%;
    border-collapse: separate;
    border-spacing: 0 8px;
    font-family: Arial, sans-serif;
    text-align: center;
}

.pro-table th {
    background: #0d2040;
    color: white;
    padding: 12px 8px;
    font-size: 16px;
    border-radius: 6px 6px 0 0;
}

.pro-table td {
    background: #ffffff;
    padding: 12px 10px;
    font-size: 15px;
    border-bottom: 1px solid #d7d7d7;
}

.pro-table tr:hover td {
    background: #eef3ff;
}


.btn-edit {
    background-color: #28a745;
    color: white;
    padding: 6px 12px;
    border-radius: 5px;
    border: none;
    cursor: pointer;
    font-size: 14px;
}

.btn-edit:hover {
    background-color: #1e7e34;
}

.btn-delete {
    background-color: #dc3545;
    color: white;
    padding: 6px 12px;
    border-radius: 5px;
    border: none;
    cursor: pointer;
    font-size: 14px;
}

.btn-delete:hover {
    background-color: #b21f2d;
}

/* ----- PAGINATION ----- */
.pagination a {
    margin: 0 6px;
    padding: 6px 12px;
    background: #007bff;
    color: white !important;
    border-radius: 5px;
    text-decoration: none;
}

.pagination a:hover {
    background: #0056b3;
}
.field-label {
    font-weight: bold;
    margin-bottom: 4px;
    display: block;
    color: #0a3d62;
}

.input-edit {
    width: 100%;
    padding: 12px;
    border-radius: 5px;
    border: 1px solid #bbbbbb;
    margin-bottom: 10px;
    font-size: 15px;
}
/* ----- HOVER + FOCUS EFFECT FOR EDIT TEXTBOXES ----- */
.input-edit:hover, .edit-panel textarea:hover {
    background-color: #f2f2f2;     /* light gray */
    transition: 0.2s;
}

.input-edit:focus, .edit-panel textarea:focus {
    background-color: #e8e8e8;     /* darker gray on focus */
    border-color: #007bff;         /* blue border */
    outline: none;
    transition: 0.2s;
}
.update-success {
    background: #e9f9ee;
    border-left: 5px solid #28a745;
    padding: 12px;
    margin-bottom: 15px;
    font-size: 18px;
    color: #28a745;
    font-weight: bold;
    text-align: center;
    border-radius: 6px;
}
.success-message {
    color: #2ecc71;
    font-size: 18px;
    font-weight: bold;
    text-align: center;
    margin-bottom: 15px;
}

.error-message {
    color: #e74c3c;
    font-size: 18px;
    font-weight: bold;
    text-align: center;
    margin-bottom: 15px;
}

.btn-back {
    padding: 12px 25px;
    background: #6c757d; /* grey */
    color: white;
    border: none;
    border-radius: 6px;
    font-size: 16px;
    cursor: pointer;
    width: 200px;
}

.btn-back:hover {
    background: #5a6268;
}




    </style>
    <script>
        function scrollToEdit() {
            document.getElementById('<%= editPanel.ClientID %>').scrollIntoView({
                behavior: 'smooth',
                block: 'center'
            });
        }
    </script>

</head>

<body>

    <form id="form1" runat="server">
        <div class="container">

            <h2>Student Records</h2>

            <!-- SEARCH SECTION -->
            <div class="search-box">

    <!-- FIRST ROW -->
    <div style="display: flex; justify-content: center; gap: 15px; margin-bottom: 15px; flex-wrap: wrap;">

        <asp:DropDownList ID="ddlSearchType" runat="server" CssClass="dropdown">
            <asp:ListItem Value="">-- Select Search Type --</asp:ListItem>
            <asp:ListItem Value="Id">Search by ID</asp:ListItem>
            <asp:ListItem Value="Name">Search by Name</asp:ListItem>
            <asp:ListItem Value="Course">Search by Course</asp:ListItem>
            <asp:ListItem Value="Phone">Search by Phone</asp:ListItem>
            <asp:ListItem Value="Address">Search by Address</asp:ListItem>
        </asp:DropDownList>

        <asp:TextBox ID="txtSearchValue" runat="server"
            CssClass="input-box" placeholder="Enter value..."></asp:TextBox>

        <asp:Button ID="btnSearch" runat="server"
            Text="Search" CssClass="btn-search"
            OnClick="btnSearch_Click" />

    </div>

    <!-- SECOND ROW (View All) -->
    <div style="text-align:center;">
        <asp:Button ID="btnViewAll" runat="server"
            Text="View All" CssClass="btn-viewall"
            OnClick="btnViewAll_Click" />
    </div>

</div>

            <!-- MESSAGE -->
            <asp:Label ID="lblMessage" runat="server" CssClass="message"></asp:Label>

            <!-- GRID -->
            <div class="table-container">
    <asp:GridView ID="GridStudents" runat="server" AutoGenerateColumns="False"
        CssClass="pro-table"
        AllowPaging="True" PageSize="5"
        OnPageIndexChanging="GridStudents_PageIndexChanging"
        OnRowCommand="GridStudents_RowCommand">

        <Columns>
            <asp:BoundField DataField="Id" HeaderText="ID" />
            <asp:BoundField DataField="Name" HeaderText="Name" />
            <asp:BoundField DataField="Age" HeaderText="Age" />
            <asp:BoundField DataField="Course" HeaderText="Course" />
            <asp:BoundField DataField="Email" HeaderText="Email" />
            <asp:BoundField DataField="Phone" HeaderText="Phone" />
            <asp:BoundField DataField="Address" HeaderText="Address" />

            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <asp:LinkButton ID="btnEdit" runat="server" 
                        CssClass="btn-edit"
                        Text="Edit"
                        CommandName="EditStudent"
                        CommandArgument='<%# Eval("Id") %>' />

                    &nbsp;

                    <asp:LinkButton ID="btnDelete" runat="server"
                        CssClass="btn-delete"
                        Text="Delete"
                        CommandName="DeleteStudent"
                        CommandArgument='<%# Eval("Id") %>'
                        OnClientClick="return confirm('Are you sure you want to delete this student?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>

        <PagerSettings Mode="Numeric" />
        <PagerStyle CssClass="pagination" />
    </asp:GridView>
</div>



            <!-- EDIT PANEL -->
        
<div id="editPanel" runat="server" class="edit-panel">
    <asp:Label ID="Label1" runat="server" CssClass="update-success" Visible="false"></asp:Label>

    <h3 style="color:#0a3d62; margin-bottom:15px;">Update Student Details</h3>

    <!-- SUCCESS/ERROR MESSAGE FOR UPDATE -->
    <asp:Label ID="lblEditMessage" runat="server" CssClass="message"></asp:Label>

    <label class="field-label">Student ID</label>
    <asp:TextBox ID="txtId" runat="server" CssClass="input-edit" ReadOnly="true"></asp:TextBox>

    <label class="field-label">Name</label>
    <asp:TextBox ID="txtName" runat="server" CssClass="input-edit"></asp:TextBox>
    <asp:Label ID="lblNameError" runat="server" CssClass="error" />

    <label class="field-label">Age</label>
    <asp:TextBox ID="txtAge" runat="server" CssClass="input-edit"></asp:TextBox>
    <asp:Label ID="lblAgeError" runat="server" CssClass="error" />

    <label class="field-label">Course</label>
    <asp:TextBox ID="txtCourse" runat="server" CssClass="input-edit"></asp:TextBox>
    <asp:Label ID="lblCourseError" runat="server" CssClass="error" />

    <label class="field-label">Email</label>
    <asp:TextBox ID="txtEmail" runat="server" CssClass="input-edit"></asp:TextBox>
    <asp:Label ID="lblEmailError" runat="server" CssClass="error" />

    <label class="field-label">Phone</label>
    <asp:TextBox ID="txtPhone" runat="server" CssClass="input-edit"></asp:TextBox>
    <asp:Label ID="lblPhoneError" runat="server" CssClass="error" />

    <label class="field-label">Address</label>
    <asp:TextBox ID="txtAddress" runat="server" CssClass="input-edit" TextMode="MultiLine" Rows="3"></asp:TextBox>
    <asp:Label ID="lblAddressError" runat="server" CssClass="error" />

    <asp:Button ID="btnUpdate" runat="server" Text="Update Student" CssClass="btn-update"
        OnClick="btnUpdate_Click" />

</div>
            <div style="text-align:center; margin-top:15px;">
    <asp:Button ID="btnBack" runat="server"
        Text="⬅ Back to Dashboard"
        CssClass="btn-back"
        OnClick="btnBack_Click" />
</div>



        </div>
    </form>
 
</body>
</html>
