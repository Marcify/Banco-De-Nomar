Public Class Form2

    Private Balance As Double = 999999.0

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim LoginForm As New Form1()
        Me.Hide()

        If LoginForm.Visible = False Then
            LoginForm.ShowDialog()
        End If

        Me.Close()

    End Sub

    Private Sub btnOpenWithdraw_Click(sender As Object, e As EventArgs) Handles btnOpenWithdraw.Click
        If btnWithdraw.Visible = False And btnDeposit.Visible = True Then
            btnWithdraw.Visible = True
            btnDeposit.Visible = False
            btnOpenWithdraw.BackColor = Color.Violet
            btnOpenDeposit.BackColor = Color.White
            btnOpenWithdraw.ForeColor = Color.White
            btnOpenDeposit.ForeColor = Color.Black
        End If
    End Sub

    Private Sub btnOpenDeposit_Click(sender As Object, e As EventArgs) Handles btnOpenDeposit.Click
        If btnDeposit.Visible = False And btnWithdraw.Visible = True Then
            btnDeposit.Visible = True
            btnWithdraw.Visible = False
            btnOpenDeposit.BackColor = Color.Violet
            btnOpenWithdraw.BackColor = Color.White
            btnOpenDeposit.ForeColor = Color.White
            btnOpenWithdraw.ForeColor = Color.Black
        End If
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblBalance.Text = Balance
        lblUsername.Text = Form1.txtUsername.Text
    End Sub

    Private Sub btnWithdraw_Click(sender As Object, e As EventArgs) Handles btnWithdraw.Click
        If Val(txtAmount.Text) <= Val(lblBalance.Text) And Val(txtAmount.Text) Then
            lblBalance.Text = Val(lblBalance.Text) - Val(txtAmount.Text)
            MsgBox("You successfully WITHDRAW an amount of P " & txtAmount.Text, MsgBoxStyle.OkOnly, "WITHDRAW SUCCESSFUL!")
            txtAmount.Clear()
        Else
            MsgBox("Insufficient Balance!", MsgBoxStyle.OkOnly, "WITHDRAWAL FAILED")
            txtAmount.Clear()
        End If
    End Sub

    Private Sub btnDeposit_Click(sender As Object, e As EventArgs) Handles btnDeposit.Click
        If Val(txtAmount.Text) Then
            lblBalance.Text = Val(lblBalance.Text) + Val(txtAmount.Text)
            MsgBox("You successfully DEPOSIT an amount of P " & txtAmount.Text, MsgBoxStyle.OkOnly, "DEPOSIT SUCCESSFUL!")
        End If
    End Sub
End Class