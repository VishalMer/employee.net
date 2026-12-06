<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="employee_1.Dashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dashboard</title>
    <style type="text/css">
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        body {
            background-color: #f4f6f9;
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
        }

        .dashboard-card {
            background-color: #ffffff;
            width: 100%;
            max-width: 460px;
            padding: 40px 35px;
            border-radius: 12px;
            box-shadow: 0 8px 24px rgba(0, 0, 0, 0.08);
            text-align: center;
        }

            .dashboard-card h1 {
                font-size: 26px;
                color: #1f2937;
                margin-bottom: 8px;
                font-weight: 600;
            }

        .subtitle {
            font-size: 14px;
            color: #6b7280;
            margin-bottom: 32px;
        }

        .btn-group {
            display: flex;
            flex-direction: column;
            gap: 14px;
        }

        .btn {
            width: 100%;
            padding: 12px 20px;
            font-size: 15px;
            font-weight: 600;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            transition: background-color 0.2s ease, transform 0.1s ease;
        }

            .btn:active {
                transform: scale(0.98);
            }

        .btn-primary {
            background-color: #2563eb;
            color: #ffffff;
        }

            .btn-primary:hover {
                background-color: #1d4ed8;
            }

        .btn-logout {
            background-color: #fee2e2;
            color: #dc2626;
        }

            .btn-logout:hover {
                background-color: #fecaca;
            }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="dashboard-card">
            <h1>Hello,
                <asp:Label ID="lblUser" runat="server" Text=""></asp:Label></h1>
            <p class="subtitle">Welcome to your dashboard</p>
            <div class="btn-group">
                <asp:Button ID="btnManageEmployees" runat="server" Text="Manage Employees" OnClick="btnManageEmployees_Click" CssClass="btn btn-primary" />
                <asp:Button ID="btnManageCompany" runat="server" Text="Manage Company" OnClick="btnManageCompany_Click" CssClass="btn btn-primary" />
                <asp:Button ID="btnManageProducts" runat="server" Text="Manage Products" OnClick="btnManageProducts_Click" CssClass="btn btn-primary" />
                <asp:Button ID="btnLogout" runat="server" Text="Logout" OnClick="btnLogout_Click" CssClass="btn btn-logout" />
            </div>
        </div>
    </form>
</body>
</html>
