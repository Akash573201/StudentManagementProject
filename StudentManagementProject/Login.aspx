<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="StudentManagementProject.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Admin Login</title>

    <style>
        body {
            background: #f4f6ff;

            font-family: Arial;
        }

        .login-box {
            width: 380px;
            background: #fff;
            padding: 30px;
            margin: 40px auto;
            border-radius: 12px;
            box-shadow: 0 0 20px rgba(0,0,0,0.1);
        }

        h2 {
            text-align: center;
            margin-bottom: 25px;
            font-size: 26px;
            color: #222;
        }

        .textbox {
            width: 96%;
            padding: 12px 15px;
            margin-bottom: 15px;
            border-radius: 6px;
            border: 1px solid #ccc;
            font-size: 16px;
        }

        .btn {
            width: 100%;
            padding: 12px;
            background: #0059d6;
            color: white;
            border: none;
            font-size: 18px;
            border-radius: 6px;
            cursor: pointer;
        }

        .btn:hover {
            background: #0041a8;
        }

        .error {
            color: red;
            text-align: center;
            margin-top: 10px;
            font-size: 15px;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="login-box">
            <h2>Admin Login</h2>

            <asp:TextBox ID="txtUsername" runat="server" CssClass="textbox" placeholder="Enter Username"></asp:TextBox>

            <asp:TextBox ID="txtPassword" runat="server" CssClass="textbox" TextMode="Password" placeholder="Enter Password"></asp:TextBox>

            <asp:Button ID="btnLogin" runat="server" CssClass="btn" Text="Login" OnClick="btnLogin_Click" />

            <asp:Label ID="lblMessage" runat="server" CssClass="error" Visible="false"></asp:Label>
        </div>
    </form>
</body>
</html>

