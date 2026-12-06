<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="employee_1.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        body {
            font-family: Arial;
            background: linear-gradient(135deg, #dbeafe, #e0e7ff);
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            margin: 0;
        }

        .login-box {
            background: white;
            width: 320px;
            padding: 35px;
            border-radius: 12px;
            box-shadow: 0px 5px 20px rgba(0,0,0,0.15);
            text-align: center;
        }

        h2 {
            color: #2563eb;
            margin-bottom: 25px;
        }

        .input-box {
            width: 100%;
            padding: 12px;
            margin: 10px 0;
            border: 1px solid #ccc;
            border-radius: 6px;
            box-sizing: border-box;
            font-size: 15px;
        }

        .login-btn {
            width: 100%;
            padding: 12px;
            margin-top: 20px;
            background: #2563eb;
            color: white;
            border: none;
            border-radius: 6px;
            font-size: 16px;
            cursor: pointer;
        }

            .login-btn:hover {
                background: #1d4ed8;
            }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div class="login-box">

            <h2>Login</h2>

            <asp:TextBox ID="txtUsername" runat="server"
                CssClass="input-box"
                placeholder="Enter Username">
            </asp:TextBox>

            <asp:TextBox ID="txtPassword" runat="server"
                CssClass="input-box"
                TextMode="Password"
                placeholder="Enter Password">
            </asp:TextBox>

            <asp:Button ID="btnLogin" runat="server"
                Text="Login"
                CssClass="login-btn" OnClick="btnLogin_Click" />
        </div>
    </form>
</body>
</html>
