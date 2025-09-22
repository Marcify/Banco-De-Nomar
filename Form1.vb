Public Class Form1

    Private strUsername As String = "Marc"
    Private strPassword As String = "admin"

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "" And txtPassword.Text = "" Then

            MsgBox("Please enter your username and password!", MsgBoxStyle.OkOnly, "Login Failed!")
        End If

        If txtUsername.Text = strUsername Then
            If txtPassword.Text = strPassword Then
                Dim MainForm As New Form2()
                Me.Hide()

                If MainForm.Visible = False Then
                    MainForm.ShowDialog()
                End If

                Me.Close()

            Else
                MsgBox("Incorrect Password.\nPlease try again!", MsgBoxStyle.OkOnly, "Login Failed!")
                txtPassword.Clear()
            End If
        Else
            MsgBox("Incorrect Username.\nPlease try again!", MsgBoxStyle.OkOnly, "Login Failed!")
            txtUsername.Clear()
        End If
    End Sub
End Class
