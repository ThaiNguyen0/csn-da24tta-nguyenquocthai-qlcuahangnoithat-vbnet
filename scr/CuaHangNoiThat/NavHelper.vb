Imports System.ComponentModel
Imports System.Drawing
Imports System.IO
Imports System.Reflection
Imports System.Windows.Forms

Public Module NavHelper
    Private cachedIcon As Icon

    Public Function GetAppIcon() As Icon
        If cachedIcon IsNot Nothing Then Return cachedIcon
        Dim asm As Assembly = Assembly.GetExecutingAssembly()
        For Each resName As String In asm.GetManifestResourceNames()
            If resName.EndsWith("deco_logo_1.ico", StringComparison.OrdinalIgnoreCase) Then
                Using s As Stream = asm.GetManifestResourceStream(resName)
                    If s IsNot Nothing Then
                        cachedIcon = New Icon(s)
                        Return cachedIcon
                    End If
                End Using
            End If
        Next
        Return Nothing
    End Function

    Public Sub ApDungIcon(f As Form)
        Dim ic As Icon = GetAppIcon()
        If ic IsNot Nothing Then
            f.Icon = ic
        End If
    End Sub

    Public Sub KhoaSidebar(pnl As Panel, ParamArray exceptBtns As Button())
        For Each ctrl As Control In pnl.Controls
            Dim b As Button = TryCast(ctrl, Button)
            If b IsNot Nothing AndAlso (exceptBtns Is Nothing OrElse Not exceptBtns.Contains(b)) Then
                b.Enabled = True
                b.ForeColor = Color.White
                b.TabStop = False
                b.FlatAppearance.MouseOverBackColor = b.BackColor
                b.FlatAppearance.MouseDownBackColor = b.BackColor
            End If
        Next
    End Sub

    Public Sub MoForm(owner As Form, child As Form)
        child.StartPosition = FormStartPosition.CenterScreen
        child.ShowDialog(owner)
    End Sub

    Public Function TaoSidebar(owner As Form, activeKey As String) As Panel
        ApDungIcon(owner)
        Dim pnl As New Panel() With {
            .BackColor = Color.MidnightBlue,
            .Dock = DockStyle.Left,
            .Size = New Size(184, 620)
        }

        Dim res As New ComponentResourceManager(GetType(Form1))
        Dim logoImg As Image = TryCast(res.GetObject("Button11.Image"), Image)

        Dim btnLogo As New Button() With {
            .BackColor = Color.MidnightBlue,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 14.25F, FontStyle.Bold),
            .ForeColor = SystemColors.MenuBar,
            .Image = logoImg,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .Location = New Point(3, 12),
            .Size = New Size(178, 52),
            .Text = "TNDecoVN",
            .TextAlign = ContentAlignment.MiddleRight,
            .UseVisualStyleBackColor = False
        }
        btnLogo.FlatAppearance.BorderSize = 0
        btnLogo.FlatAppearance.MouseOverBackColor = Color.DarkBlue
        pnl.Controls.Add(btnLogo)

        Dim items As (Key As String, Text As String)() = {
            ("SanPham", "Sản Phẩm"),
            ("DanhMuc", "Danh Mục"),
            ("NhaCungCap", "Nhà Cung Cấp"),
            ("KhachHang", "Khách Hàng"),
            ("NhanVien", "Nhân Viên"),
            ("DonHang", "Đơn Hàng"),
            ("NhapKho", "Nhập Kho"),
            ("QLDonHang", "QL Đơn Hàng")
        }

        Dim y As Integer = 116
        For Each item In items
            Dim k As String = item.Key
            Dim btn As New Button() With {
                .BackColor = If(k = activeKey, Color.DarkBlue, Color.MidnightBlue),
                .FlatStyle = FlatStyle.Flat,
                .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
                .ForeColor = Color.White,
                .Location = New Point(3, y),
                .Size = New Size(178, 52),
                .TabStop = False,
                .Text = item.Text,
                .UseVisualStyleBackColor = False
            }
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = btn.BackColor
            btn.FlatAppearance.MouseDownBackColor = btn.BackColor
            pnl.Controls.Add(btn)
            y += 58
        Next

        Return pnl
    End Function
End Module
