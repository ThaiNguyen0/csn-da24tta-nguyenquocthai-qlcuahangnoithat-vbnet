Public Class UserSession
    Public Shared Property TenDangNhap As String = ""
    Public Shared Property MaNV As String = ""
    Public Shared Property TenNV As String = ""
    Public Shared Property ChucVu As String = ""

    Public Shared ReadOnly Property DaDangNhap As Boolean
        Get
            Return Not String.IsNullOrEmpty(MaNV)
        End Get
    End Property

    Public Shared Sub Clear()
        TenDangNhap = ""
        MaNV = ""
        TenNV = ""
        ChucVu = ""
    End Sub
End Class
