Imports Microsoft.Data.SqlClient

Public Class TienIch
    Public Shared ReadOnly Property LaQuanLy As Boolean
        Get
            Return UserSession.ChucVu.Contains("Quản lý")
        End Get
    End Property

    Public Shared ReadOnly Property LaBanHang As Boolean
        Get
            Return UserSession.ChucVu.Contains("bán hàng")
        End Get
    End Property

    Public Shared Sub BaoLoi(ex As Exception)
        Dim msg As String = ex.Message
        Dim sql As SqlException = TryCast(ex, SqlException)
        If sql IsNot Nothing Then
            If sql.Message.Contains("CK_SAN_PHAM_SoLuongTon") Then
                msg = "Không đủ số lượng tồn kho!"
            ElseIf sql.Number = 547 Then
                msg = "Không thể thực hiện vì dữ liệu đang được sử dụng ở nơi khác hoặc vi phạm ràng buộc!" & vbCrLf & "(" & sql.Message & ")"
            ElseIf sql.Number = 2627 OrElse sql.Number = 2601 Then
                msg = "Dữ liệu bị trùng (mã hoặc tên đăng nhập đã tồn tại)!"
            End If
        End If
        MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Public Shared Sub CauHinhGrid(dgv As DataGridView)
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
        dgv.ReadOnly = True
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.RowHeadersVisible = False
    End Sub
End Class
