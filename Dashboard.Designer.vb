
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Dashboard
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblInstruction As Label
    Friend WithEvents btnHotelBilling As Button
    Friend WithEvents btnLoanManagement As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents lblFooter As Label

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

        Me.pnlHeader = New Panel()
        Me.lblTitle = New Label()
        Me.lblWelcome = New Label()
        Me.lblInstruction = New Label()
        Me.btnHotelBilling = New Button()
        Me.btnLoanManagement = New Button()
        Me.btnLogout = New Button()
        Me.lblFooter = New Label()

        Me.SuspendLayout()

        ' Form Settings
        Me.Text = "Hotel Employee Management System - Dashboard"
        Me.Size = New Size(700, 500)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(235, 240, 245)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False

        ' Header Panel
        Me.pnlHeader.Location = New Point(0, 0)
        Me.pnlHeader.Size = New Size(700, 90)
        Me.pnlHeader.BackColor = Color.FromArgb(35, 65, 110)

        ' Dashboard Title
        Me.lblTitle.Text = "HOTEL & EMPLOYEE MANAGEMENT SYSTEM"
        Me.lblTitle.Font = New Font("Arial", 16, FontStyle.Bold)
        Me.lblTitle.ForeColor = Color.White
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Location = New Point(85, 30)

        ' Welcome Label
        Me.lblWelcome.Text = "Welcome, Administrator!"
        Me.lblWelcome.Font = New Font("Arial", 15, FontStyle.Bold)
        Me.lblWelcome.ForeColor = Color.FromArgb(35, 65, 110)
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.Location = New Point(205, 125)

        ' Instruction Label
        Me.lblInstruction.Text = "Select a module below to continue."
        Me.lblInstruction.Font = New Font("Arial", 10, FontStyle.Regular)
        Me.lblInstruction.ForeColor = Color.DimGray
        Me.lblInstruction.AutoSize = True
        Me.lblInstruction.Location = New Point(225, 165)

        ' Hotel Billing Button
        Me.btnHotelBilling.Text = "HOTEL BILLING"
        Me.btnHotelBilling.Location = New Point(145, 230)
        Me.btnHotelBilling.Size = New Size(190, 80)
        Me.btnHotelBilling.Font = New Font("Arial", 12, FontStyle.Bold)
        Me.btnHotelBilling.BackColor = Color.FromArgb(35, 100, 170)
        Me.btnHotelBilling.ForeColor = Color.White
        Me.btnHotelBilling.FlatStyle = FlatStyle.Flat
        Me.btnHotelBilling.FlatAppearance.BorderSize = 0

        ' Loan Management Button
        Me.btnLoanManagement.Text = "EMPLOYEE LOAN" & vbCrLf & "MANAGEMENT"
        Me.btnLoanManagement.Location = New Point(365, 230)
        Me.btnLoanManagement.Size = New Size(190, 80)
        Me.btnLoanManagement.Font = New Font("Arial", 11, FontStyle.Bold)
        Me.btnLoanManagement.BackColor = Color.FromArgb(35, 100, 170)
        Me.btnLoanManagement.ForeColor = Color.White
        Me.btnLoanManagement.FlatStyle = FlatStyle.Flat
        Me.btnLoanManagement.FlatAppearance.BorderSize = 0

        ' Logout Button
        Me.btnLogout.Text = "LOGOUT"
        Me.btnLogout.Location = New Point(265, 355)
        Me.btnLogout.Size = New Size(160, 40)
        Me.btnLogout.Font = New Font("Arial", 10, FontStyle.Bold)
        Me.btnLogout.BackColor = Color.FromArgb(230, 130, 50)
        Me.btnLogout.ForeColor = Color.White
        Me.btnLogout.FlatStyle = FlatStyle.Flat
        Me.btnLogout.FlatAppearance.BorderSize = 0

        ' Footer Label
        Me.lblFooter.Text = "Hotel Employee Management System"
        Me.lblFooter.Font = New Font("Arial", 8, FontStyle.Italic)
        Me.lblFooter.ForeColor = Color.Gray
        Me.lblFooter.AutoSize = True
        Me.lblFooter.Location = New Point(235, 435)

        ' Add controls to Header
        Me.pnlHeader.Controls.Add(Me.lblTitle)

        ' Add controls to Form
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.lblWelcome)
        Me.Controls.Add(Me.lblInstruction)
        Me.Controls.Add(Me.btnHotelBilling)
        Me.Controls.Add(Me.btnLoanManagement)
        Me.Controls.Add(Me.btnLogout)
        Me.Controls.Add(Me.lblFooter)

        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

End Class