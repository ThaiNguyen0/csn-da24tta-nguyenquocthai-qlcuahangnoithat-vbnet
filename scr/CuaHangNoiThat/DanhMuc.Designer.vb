<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DanhMuc
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DanhMuc))
        btnThoat = New Button()
        Button11 = New Button()
        Button10 = New Button()
        Button9 = New Button()
        Button8 = New Button()
        Button7 = New Button()
        Button6 = New Button()
        Panel1 = New Panel()
        Button5 = New Button()
        btnLamMoi = New Button()
        btnXoa = New Button()
        btnSua = New Button()
        btnThem = New Button()
        TextBox3 = New TextBox()
        TextBox2 = New TextBox()
        TextBox1 = New TextBox()
        Label9 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnThoat
        ' 
        btnThoat.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnThoat.Location = New Point(660, 361)
        btnThoat.Name = "btnThoat"
        btnThoat.Size = New Size(100, 39)
        btnThoat.TabIndex = 43
        btnThoat.Text = "Thoát"
        btnThoat.UseVisualStyleBackColor = True
        ' 
        ' Button11
        ' 
        Button11.BackColor = Color.MidnightBlue
        Button11.FlatAppearance.BorderSize = 0
        Button11.FlatAppearance.MouseOverBackColor = Color.DarkBlue
        Button11.FlatStyle = FlatStyle.Flat
        Button11.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button11.ForeColor = SystemColors.MenuBar
        Button11.Image = CType(resources.GetObject("Button11.Image"), Image)
        Button11.ImageAlign = ContentAlignment.MiddleLeft
        Button11.Location = New Point(3, 12)
        Button11.Name = "Button11"
        Button11.Size = New Size(178, 52)
        Button11.TabIndex = 27
        Button11.Text = "TNDecoVN"
        Button11.TextAlign = ContentAlignment.MiddleRight
        Button11.UseVisualStyleBackColor = False
        ' 
        ' Button10
        ' 
        Button10.BackColor = Color.MidnightBlue
        Button10.FlatAppearance.BorderSize = 0
        Button10.FlatAppearance.MouseOverBackColor = Color.DarkBlue
        Button10.FlatStyle = FlatStyle.Flat
        Button10.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button10.ForeColor = SystemColors.MenuBar
        Button10.Location = New Point(3, 406)
        Button10.Name = "Button10"
        Button10.Size = New Size(178, 52)
        Button10.TabIndex = 26
        Button10.Text = "Đơn Hàng"
        Button10.UseVisualStyleBackColor = False
        ' 
        ' Button9
        ' 
        Button9.BackColor = Color.MidnightBlue
        Button9.FlatAppearance.BorderSize = 0
        Button9.FlatAppearance.MouseOverBackColor = Color.DarkBlue
        Button9.FlatStyle = FlatStyle.Flat
        Button9.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button9.ForeColor = SystemColors.MenuBar
        Button9.Location = New Point(3, 348)
        Button9.Name = "Button9"
        Button9.Size = New Size(178, 52)
        Button9.TabIndex = 25
        Button9.Text = "Nhân Viên"
        Button9.UseVisualStyleBackColor = False
        ' 
        ' Button8
        ' 
        Button8.BackColor = Color.MidnightBlue
        Button8.FlatAppearance.BorderSize = 0
        Button8.FlatAppearance.MouseOverBackColor = Color.DarkBlue
        Button8.FlatStyle = FlatStyle.Flat
        Button8.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button8.ForeColor = SystemColors.MenuBar
        Button8.Location = New Point(3, 290)
        Button8.Name = "Button8"
        Button8.Size = New Size(178, 52)
        Button8.TabIndex = 24
        Button8.Text = "Khách Hàng "
        Button8.UseVisualStyleBackColor = False
        ' 
        ' Button7
        ' 
        Button7.BackColor = Color.MidnightBlue
        Button7.FlatAppearance.BorderSize = 0
        Button7.FlatAppearance.MouseOverBackColor = Color.DarkBlue
        Button7.FlatStyle = FlatStyle.Flat
        Button7.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button7.ForeColor = SystemColors.MenuBar
        Button7.Location = New Point(3, 232)
        Button7.Name = "Button7"
        Button7.Size = New Size(178, 52)
        Button7.TabIndex = 23
        Button7.Text = "Nhà Cung Cấp"
        Button7.UseVisualStyleBackColor = False
        ' 
        ' Button6
        ' 
        Button6.BackColor = Color.MidnightBlue
        Button6.FlatAppearance.BorderSize = 0
        Button6.FlatAppearance.MouseOverBackColor = Color.DarkBlue
        Button6.FlatStyle = FlatStyle.Flat
        Button6.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button6.ForeColor = SystemColors.MenuBar
        Button6.Location = New Point(3, 174)
        Button6.Name = "Button6"
        Button6.Size = New Size(178, 52)
        Button6.TabIndex = 22
        Button6.Text = "Danh Mục"
        Button6.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.MidnightBlue
        Panel1.Controls.Add(Button11)
        Panel1.Controls.Add(Button10)
        Panel1.Controls.Add(Button9)
        Panel1.Controls.Add(Button8)
        Panel1.Controls.Add(Button7)
        Panel1.Controls.Add(Button6)
        Panel1.Controls.Add(Button5)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(184, 594)
        Panel1.TabIndex = 42
        ' 
        ' Button5
        ' 
        Button5.BackColor = Color.MidnightBlue
        Button5.FlatAppearance.BorderSize = 0
        Button5.FlatAppearance.MouseOverBackColor = Color.DarkBlue
        Button5.FlatStyle = FlatStyle.Flat
        Button5.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button5.ForeColor = SystemColors.MenuBar
        Button5.Location = New Point(3, 116)
        Button5.Name = "Button5"
        Button5.Size = New Size(178, 52)
        Button5.TabIndex = 21
        Button5.Text = "Sản Phẩm"
        Button5.UseVisualStyleBackColor = False
        ' 
        ' btnLamMoi
        ' 
        btnLamMoi.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnLamMoi.Location = New Point(540, 361)
        btnLamMoi.Name = "btnLamMoi"
        btnLamMoi.Size = New Size(93, 39)
        btnLamMoi.TabIndex = 41
        btnLamMoi.Text = "Làm mới"
        btnLamMoi.UseVisualStyleBackColor = True
        ' 
        ' btnXoa
        ' 
        btnXoa.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnXoa.Location = New Point(427, 361)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(93, 39)
        btnXoa.TabIndex = 40
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = True
        ' 
        ' btnSua
        ' 
        btnSua.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnSua.Location = New Point(314, 361)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(93, 39)
        btnSua.TabIndex = 39
        btnSua.Text = "Sửa "
        btnSua.UseVisualStyleBackColor = True
        ' 
        ' btnThem
        ' 
        btnThem.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnThem.Location = New Point(205, 361)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(93, 39)
        btnThem.TabIndex = 38
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = True
        ' 
        ' TextBox3
        ' 
        TextBox3.BorderStyle = BorderStyle.FixedSingle
        TextBox3.Font = New Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBox3.Location = New Point(339, 265)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(294, 57)
        TextBox3.TabIndex = 33
        ' 
        ' TextBox2
        ' 
        TextBox2.BorderStyle = BorderStyle.FixedSingle
        TextBox2.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBox2.Location = New Point(339, 203)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(294, 23)
        TextBox2.TabIndex = 32
        ' 
        ' TextBox1
        ' 
        TextBox1.BorderStyle = BorderStyle.FixedSingle
        TextBox1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBox1.Location = New Point(339, 145)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(294, 23)
        TextBox1.TabIndex = 31
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(232, 66)
        Label9.Name = "Label9"
        Label9.Size = New Size(164, 21)
        Label9.TabIndex = 30
        Label9.Text = "Thông tin danh mục"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(219, 265)
        Label4.Name = "Label4"
        Label4.Size = New Size(50, 20)
        Label4.TabIndex = 25
        Label4.Text = "Mô tả"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(219, 201)
        Label3.Name = "Label3"
        Label3.Size = New Size(107, 20)
        Label3.TabIndex = 24
        Label3.Text = "Tên danh mục"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(219, 145)
        Label2.Name = "Label2"
        Label2.Size = New Size(104, 20)
        Label2.TabIndex = 23
        Label2.Text = "Mã danh mục"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.HotTrack
        Label1.Location = New Point(210, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(408, 40)
        Label1.TabIndex = 22
        Label1.Text = "Quản lý danh mục sản phẩm"
        ' 
        ' DanhMuc
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1092, 594)
        Controls.Add(btnThoat)
        Controls.Add(Panel1)
        Controls.Add(btnLamMoi)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(btnThem)
        Controls.Add(TextBox3)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(Label9)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "DanhMuc"
        Text = "DanhMuc"
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnThoat As Button
    Friend WithEvents Button11 As Button
    Friend WithEvents Button10 As Button
    Friend WithEvents Button9 As Button
    Friend WithEvents Button8 As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button5 As Button
    Friend WithEvents btnLamMoi As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class
