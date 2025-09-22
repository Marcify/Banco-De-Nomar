<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Label2 = New Label()
        btnLogout = New Button()
        Label1 = New Label()
        lblUsername = New Label()
        btnOpenWithdraw = New Button()
        btnOpenDeposit = New Button()
        Label3 = New Label()
        lblBalance = New Label()
        Label5 = New Label()
        txtAmount = New TextBox()
        btnWithdraw = New Button()
        btnDeposit = New Button()
        Panel1 = New Panel()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Purple
        Label2.Font = New Font("Segoe UI", 28F, FontStyle.Bold)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(10, 9)
        Label2.Name = "Label2"
        Label2.Size = New Size(189, 102)
        Label2.TabIndex = 2
        Label2.Text = "Banco De" & vbCrLf & "Nomar" & vbCrLf
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Red
        btnLogout.FlatAppearance.BorderColor = Color.Black
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(66, 390)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(75, 35)
        btnLogout.TabIndex = 3
        btnLogout.Text = "Log out"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F)
        Label1.Location = New Point(390, 18)
        Label1.Name = "Label1"
        Label1.Size = New Size(87, 32)
        Label1.TabIndex = 4
        Label1.Text = "HELLO,"
        ' 
        ' lblUsername
        ' 
        lblUsername.BackColor = Color.Transparent
        lblUsername.Font = New Font("Segoe UI", 32F, FontStyle.Bold)
        lblUsername.ForeColor = Color.Purple
        lblUsername.Location = New Point(216, 49)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(440, 59)
        lblUsername.TabIndex = 4
        lblUsername.Text = "Username"
        lblUsername.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnOpenWithdraw
        ' 
        btnOpenWithdraw.BackColor = Color.Violet
        btnOpenWithdraw.FlatAppearance.BorderColor = Color.Black
        btnOpenWithdraw.FlatAppearance.BorderSize = 2
        btnOpenWithdraw.FlatStyle = FlatStyle.Flat
        btnOpenWithdraw.Font = New Font("Segoe UI", 13F)
        btnOpenWithdraw.ForeColor = Color.White
        btnOpenWithdraw.Location = New Point(43, 121)
        btnOpenWithdraw.Name = "btnOpenWithdraw"
        btnOpenWithdraw.Size = New Size(120, 120)
        btnOpenWithdraw.TabIndex = 3
        btnOpenWithdraw.Text = "WITHDRAW"
        btnOpenWithdraw.UseVisualStyleBackColor = False
        ' 
        ' btnOpenDeposit
        ' 
        btnOpenDeposit.BackColor = Color.White
        btnOpenDeposit.FlatAppearance.BorderColor = Color.Black
        btnOpenDeposit.FlatAppearance.BorderSize = 2
        btnOpenDeposit.FlatStyle = FlatStyle.Flat
        btnOpenDeposit.Font = New Font("Segoe UI", 14F)
        btnOpenDeposit.Location = New Point(43, 252)
        btnOpenDeposit.Name = "btnOpenDeposit"
        btnOpenDeposit.Size = New Size(120, 120)
        btnOpenDeposit.TabIndex = 3
        btnOpenDeposit.Text = "DEPOSIT"
        btnOpenDeposit.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 24F, FontStyle.Bold)
        Label3.ForeColor = Color.Purple
        Label3.Location = New Point(351, 137)
        Label3.Name = "Label3"
        Label3.Size = New Size(175, 45)
        Label3.TabIndex = 4
        Label3.Text = "BALANCE:"
        ' 
        ' lblBalance
        ' 
        lblBalance.Font = New Font("Segoe UI", 24F)
        lblBalance.Location = New Point(270, 182)
        lblBalance.Name = "lblBalance"
        lblBalance.Size = New Size(317, 45)
        lblBalance.TabIndex = 4
        lblBalance.Text = "0.00"
        lblBalance.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 20F, FontStyle.Bold)
        Label5.ForeColor = Color.Purple
        Label5.Location = New Point(342, 276)
        Label5.Name = "Label5"
        Label5.Size = New Size(195, 37)
        Label5.TabIndex = 4
        Label5.Text = "Enter Amount"
        ' 
        ' txtAmount
        ' 
        txtAmount.Location = New Point(342, 316)
        txtAmount.Name = "txtAmount"
        txtAmount.PlaceholderText = "Example: 123"
        txtAmount.Size = New Size(195, 23)
        txtAmount.TabIndex = 5
        ' 
        ' btnWithdraw
        ' 
        btnWithdraw.BackColor = Color.White
        btnWithdraw.FlatAppearance.BorderColor = Color.Black
        btnWithdraw.FlatStyle = FlatStyle.Flat
        btnWithdraw.Font = New Font("Segoe UI", 9F)
        btnWithdraw.Location = New Point(382, 361)
        btnWithdraw.Name = "btnWithdraw"
        btnWithdraw.Size = New Size(108, 42)
        btnWithdraw.TabIndex = 3
        btnWithdraw.Text = "WITHDRAW"
        btnWithdraw.UseVisualStyleBackColor = False
        ' 
        ' btnDeposit
        ' 
        btnDeposit.BackColor = Color.White
        btnDeposit.FlatAppearance.BorderColor = Color.Black
        btnDeposit.FlatStyle = FlatStyle.Flat
        btnDeposit.Font = New Font("Segoe UI", 9F)
        btnDeposit.Location = New Point(382, 361)
        btnDeposit.Name = "btnDeposit"
        btnDeposit.Size = New Size(108, 42)
        btnDeposit.TabIndex = 3
        btnDeposit.Text = "DEPOSIT"
        btnDeposit.UseVisualStyleBackColor = False
        btnDeposit.Visible = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Purple
        Panel1.Location = New Point(0, -10)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(210, 464)
        Panel1.TabIndex = 6
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(668, 450)
        Controls.Add(txtAmount)
        Controls.Add(lblUsername)
        Controls.Add(Label5)
        Controls.Add(lblBalance)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(btnOpenDeposit)
        Controls.Add(btnOpenWithdraw)
        Controls.Add(btnWithdraw)
        Controls.Add(btnLogout)
        Controls.Add(Label2)
        Controls.Add(Panel1)
        Controls.Add(btnDeposit)
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Banco De Nomar"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents btnLogout As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents btnOpenWithdraw As Button
    Friend WithEvents btnOpenDeposit As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents lblBalance As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents btnWithdraw As Button
    Friend WithEvents btnDeposit As Button
    Friend WithEvents Panel1 As Panel
End Class
