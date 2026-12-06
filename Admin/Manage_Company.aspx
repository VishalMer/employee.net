<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Manage_Company.aspx.cs" Inherits="employee_1.Admin.Manage_Company" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Add Company</title>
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
            padding: 32px 20px;
            color: #1f2937;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .card {
            background-color: #ffffff;
            width: 100%;
            max-width: 560px;
            padding: 32px;
            border-radius: 12px;
            box-shadow: 0 8px 24px rgba(0, 0, 0, 0.08);
        }

        .page-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 24px;
            padding-bottom: 12px;
            border-bottom: 1px solid #e5e7eb;
        }

            .page-header h2 {
                font-size: 24px;
                font-weight: 600;
                color: #1f2937;
                margin: 0;
            }

        .form-group {
            margin-bottom: 16px;
        }

        .form-label {
            display: block;
            font-size: 14px;
            font-weight: 600;
            color: #374151;
            margin-bottom: 6px;
        }

        .form-control {
            width: 100%;
            padding: 10px 12px;
            font-size: 14px;
            border: 1px solid #d1d5db;
            border-radius: 8px;
            outline: none;
            transition: border-color 0.2s ease, box-shadow 0.2s ease;
        }

            .form-control:focus {
                border-color: #2563eb;
                box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.15);
            }

        .btn-primary {
            width: 100%;
            background-color: #2563eb;
            color: #ffffff;
            padding: 12px 24px;
            font-size: 15px;
            font-weight: 600;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            margin-top: 8px;
            transition: background-color 0.2s ease, transform 0.1s ease;
        }

            .btn-primary:hover {
                background-color: #1d4ed8;
            }

            .btn-primary:active {
                transform: scale(0.98);
            }

        .btn-secondary {
            background-color: #e5e7eb;
            color: #1f2937;
            padding: 9px 16px;
            font-size: 14px;
            font-weight: 600;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            transition: background-color 0.2s ease, transform 0.1s ease;
        }

            .btn-secondary:hover {
                background-color: #d1d5db;
            }

            .btn-secondary:active {
                transform: scale(0.98);
            }
    </style>
</head>
<body>
    <form id="form1" runat="server" style="width: 100%; display: flex; justify-content: center;">
        <div class="card">
            <div class="page-header">
                <h2>Add Company</h2>
                <asp:Button ID="btnDashboard" runat="server" Text="Back to Dashboard" OnClick="btnDashboard_Click" CssClass="btn-secondary" />
            </div>

            <div class="form-group">
                <asp:Label runat="server" Text="Company Name" CssClass="form-label" />
                <asp:TextBox ID="txtCmpNm" runat="server"
                    CssClass="form-control" placeholder="Enter Company Name" />
            </div>

            <div class="form-group">
                <asp:Label runat="server" Text="Company Address" CssClass="form-label" />
                <asp:TextBox ID="txtAddress" runat="server"
                    CssClass="form-control" placeholder="Enter Address" />
            </div>

            <div class="form-group">
                <asp:Label runat="server" Text="Contact Number" CssClass="form-label" />
                <asp:TextBox ID="txtContact" runat="server"
                    CssClass="form-control" placeholder="Enter Contact Number" />
            </div>

            <div class="form-group">
                <asp:Label runat="server" Text="Email" CssClass="form-label" />
                <asp:TextBox ID="txtEmail" runat="server"
                    CssClass="form-control" TextMode="Email"
                    placeholder="Enter Email" />
            </div>

            <div class="form-group">
                <asp:Label runat="server" Text="Company Logo" CssClass="form-label" />
                <asp:FileUpload ID="fuLogo" runat="server" CssClass="form-control" />
            </div>

            <asp:Button ID="btnAdd" runat="server"
                Text="Add Company" CssClass="btn-primary" OnClick="btnAdd_Click" />
        </div>
    </form>
</body>
</html>
