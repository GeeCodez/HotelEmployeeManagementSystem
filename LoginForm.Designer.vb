
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlLogin As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents btnExit As Button

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private Sub InitializeComponent()

        Me.pnlLogin = New Panel()
        Me.lblTitle = New Label()
        Me.lblSubtitle = New Label()
        Me.lblUsername = New Label()
        Me.lblPassword = New Label()
        Me.txtUsername = New TextBox()
        Me.txtPassword = New TextBox()
        Me.btnLogin = New Button()
        Me.btnExit = New Button()

        Me.SuspendLayout()

        ' Form Settings
        Me.Text = "Hotel Employee Management System"
        Me.Size = New Size(600, 470)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(235, 240, 245)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False

        ' Login Panel
        Me.pnlLogin.Location = New Point(85, 35)
        Me.pnlLogin.Size = New Size(415, 365)
        Me.pnlLogin.BackColor = Color.White
        Me.pnlLogin.BorderStyle = BorderStyle.FixedSingle

        ' Title
        Me.lblTitle.Text = "HOTEL MANAGEMENT SYSTEM"
        Me.lblTitle.Font = New Font("Arial", 15, FontStyle.Bold)
        Me.lblTitle.ForeColor = Color.White
        Me.lblTitle.BackColor = Color.FromArgb(35, 65, 110)
        Me.lblTitle.TextAlign = ContentAlignment.MiddleCenter
        Me.lblTitle.Location = New Point(0, 0)
        Me.lblTitle.Size = New Size(413, 65)

        ' Subtitle
        Me.lblSubtitle.Text = "Please Login to Continue"
        Me.lblSubtitle.Font = New Font("Arial", 10, FontStyle.Italic)
        Me.lblSubtitle.ForeColor = Color.Gray
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.Location = New Point(125, 85)

        ' Username Label
        Me.lblUsername.Text = "Username"
        Me.lblUsername.Font = New Font("Arial", 10, FontStyle.Bold)
        Me.lblUsername.ForeColor = Color.FromArgb(35, 65, 110)
        Me.lblUsername.AutoSize = True
        Me.lblUsername.Location = New Point(45, 135)

        ' Username TextBox
        Me.txtUsername.Location = New Point(45, 160)
        Me.txtUsername.Size = New Size(320, 30)
        Me.txtUsername.Font = New Font("Arial", 11)
        Me.txtUsername.BackColor = Color.FromArgb(245, 247, 250)

        ' Password Label
        Me.lblPassword.Text = "Password"
        Me.lblPassword.Font = New Font("Arial", 10, FontStyle.Bold)
        Me.lblPassword.ForeColor = Color.FromArgb(35, 65, 110)
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Location = New Point(45, 205)

        ' Password TextBox
        Me.txtPassword.Location = New Point(45, 230)
        Me.txtPassword.Size = New Size(320, 30)
        Me.txtPassword.Font = New Font("Arial", 11)
        Me.txtPassword.BackColor = Color.FromArgb(245, 247, 250)
        Me.txtPassword.UseSystemPasswordChar = True

        ' Login Button
        Me.btnLogin.Text = "LOGIN"
        Me.btnLogin.Location = New Point(45, 285)
        Me.btnLogin.Size = New Size(145, 40)
        Me.btnLogin.Font = New Font("Arial", 10, FontStyle.Bold)
        Me.btnLogin.BackColor = Color.FromArgb(35, 100, 170)
        Me.btnLogin.ForeColor = Color.White
        Me.btnLogin.FlatStyle = FlatStyle.Flat
        Me.btnLogin.FlatAppearance.BorderSize = 0

        ' Exit Button
        Me.btnExit.Text = "EXIT"
        Me.btnExit.Location = New Point(220, 285)
        Me.btnExit.Size = New Size(145, 40)
        Me.btnExit.Font = New Font("Arial", 10, FontStyle.Bold)
        Me.btnExit.BackColor = Color.FromArgb(230, 130, 50)
        Me.btnExit.ForeColor = Color.White
        Me.btnExit.FlatStyle = FlatStyle.Flat
        Me.btnExit.FlatAppearance.BorderSize = 0

        ' Add controls to Panel
        Me.pnlLogin.Controls.Add(Me.lblTitle)
        Me.pnlLogin.Controls.Add(Me.lblSubtitle)
        Me.pnlLogin.Controls.Add(Me.lblUsername)
        Me.pnlLogin.Controls.Add(Me.txtUsername)
        Me.pnlLogin.Controls.Add(Me.lblPassword)
        Me.pnlLogin.Controls.Add(Me.txtPassword)
        Me.pnlLogin.Controls.Add(Me.btnLogin)
        Me.pnlLogin.Controls.Add(Me.btnExit)

        ' Add Panel to Form
        Me.Controls.Add(Me.pnlLogin)

        Me.ResumeLayout(False)

    End Sub

End Class
