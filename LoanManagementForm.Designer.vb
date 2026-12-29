'<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
'Partial Class LoanManagementForm
'    Inherits System.Windows.Forms.Form

'    'Form overrides dispose to clean up the component list.
'    <System.Diagnostics.DebuggerNonUserCode()> _
'    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
'        Try
'            If disposing AndAlso components IsNot Nothing Then
'                components.Dispose()
'            End If
'        Finally
'            MyBase.Dispose(disposing)
'        End Try
'    End Sub

'    'Required by the Windows Form Designer
'    Private components As System.ComponentModel.IContainer

'    'NOTE: The following procedure is required by the Windows Form Designer
'    'It can be modified using the Windows Form Designer.  
'    'Do not modify it using the code editor.
'    <System.Diagnostics.DebuggerStepThrough()> _
'    Private Sub InitializeComponent()
'        components = New System.ComponentModel.Container
'        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
'        Me.ClientSize = New System.Drawing.Size(800, 450)
'        Me.Text = "LoanManagementForm"
'    End Sub
'End Class


<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoanManagementForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label

    Friend WithEvents lblEmployeeName As Label
    Friend WithEvents txtEmployeeName As TextBox

    Friend WithEvents lblSalary As Label
    Friend WithEvents txtSalary As TextBox

    Friend WithEvents lblYears As Label
    Friend WithEvents txtYears As TextBox

    Friend WithEvents lblLoanAmount As Label
    Friend WithEvents txtLoanAmount As TextBox

    Friend WithEvents btnCheckEligibility As Button
    Friend WithEvents btnRepayment As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnBack As Button

    Friend WithEvents grpResults As GroupBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblMonthlyTitle As Label
    Friend WithEvents lblMonthlyRepayment As Label
    Friend WithEvents lblTotalTitle As Label
    Friend WithEvents lblTotalRepayment As Label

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
        pnlHeader = New Panel()
        lblTitle = New Label()
        lblEmployeeName = New Label()
        txtEmployeeName = New TextBox()
        lblSalary = New Label()
        txtSalary = New TextBox()
        lblYears = New Label()
        txtYears = New TextBox()
        lblLoanAmount = New Label()
        txtLoanAmount = New TextBox()
        btnCheckEligibility = New Button()
        btnRepayment = New Button()
        btnClear = New Button()
        btnBack = New Button()
        grpResults = New GroupBox()
        lblStatus = New Label()
        lblMonthlyTitle = New Label()
        lblMonthlyRepayment = New Label()
        lblTotalTitle = New Label()
        lblTotalRepayment = New Label()
        pnlHeader.SuspendLayout()
        grpResults.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(35), CByte(65), CByte(110))
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(750, 70)
        pnlHeader.TabIndex = 0
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Arial", 17F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(175, 22)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(385, 27)
        lblTitle.TabIndex = 0
        lblTitle.Text = "EMPLOYEE LOAN MANAGEMENT"
        ' 
        ' lblEmployeeName
        ' 
        lblEmployeeName.AutoSize = True
        lblEmployeeName.Font = New Font("Arial", 10F, FontStyle.Bold)
        lblEmployeeName.Location = New Point(65, 110)
        lblEmployeeName.Name = "lblEmployeeName"
        lblEmployeeName.Size = New Size(122, 16)
        lblEmployeeName.TabIndex = 1
        lblEmployeeName.Text = "Employee Name:"
        ' 
        ' txtEmployeeName
        ' 
        txtEmployeeName.Font = New Font("Arial", 10F)
        txtEmployeeName.Location = New Point(255, 103)
        txtEmployeeName.Name = "txtEmployeeName"
        txtEmployeeName.Size = New Size(350, 23)
        txtEmployeeName.TabIndex = 2
        ' 
        ' lblSalary
        ' 
        lblSalary.AutoSize = True
        lblSalary.Font = New Font("Arial", 10F, FontStyle.Bold)
        lblSalary.Location = New Point(65, 160)
        lblSalary.Name = "lblSalary"
        lblSalary.Size = New Size(113, 16)
        lblSalary.TabIndex = 3
        lblSalary.Text = "Monthly Salary:"
        ' 
        ' txtSalary
        ' 
        txtSalary.Font = New Font("Arial", 10F)
        txtSalary.Location = New Point(255, 153)
        txtSalary.Name = "txtSalary"
        txtSalary.Size = New Size(350, 23)
        txtSalary.TabIndex = 4
        ' 
        ' lblYears
        ' 
        lblYears.AutoSize = True
        lblYears.Font = New Font("Arial", 10F, FontStyle.Bold)
        lblYears.Location = New Point(65, 210)
        lblYears.Name = "lblYears"
        lblYears.Size = New Size(123, 16)
        lblYears.TabIndex = 5
        lblYears.Text = "Years Employed:"
        ' 
        ' txtYears
        ' 
        txtYears.Font = New Font("Arial", 10F)
        txtYears.Location = New Point(255, 210)
        txtYears.Name = "txtYears"
        txtYears.Size = New Size(350, 23)
        txtYears.TabIndex = 6
        ' 
        ' lblLoanAmount
        ' 
        lblLoanAmount.AutoSize = True
        lblLoanAmount.Font = New Font("Arial", 10F, FontStyle.Bold)
        lblLoanAmount.Location = New Point(65, 260)
        lblLoanAmount.Name = "lblLoanAmount"
        lblLoanAmount.Size = New Size(182, 16)
        lblLoanAmount.TabIndex = 7
        lblLoanAmount.Text = "Loan Amount Requested:"
        ' 
        ' txtLoanAmount
        ' 
        txtLoanAmount.Font = New Font("Arial", 10F)
        txtLoanAmount.Location = New Point(255, 257)
        txtLoanAmount.Name = "txtLoanAmount"
        txtLoanAmount.Size = New Size(350, 23)
        txtLoanAmount.TabIndex = 8
        ' 
        ' btnCheckEligibility
        ' 
        btnCheckEligibility.BackColor = Color.FromArgb(CByte(35), CByte(100), CByte(170))
        btnCheckEligibility.FlatStyle = FlatStyle.Flat
        btnCheckEligibility.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnCheckEligibility.ForeColor = Color.White
        btnCheckEligibility.Location = New Point(65, 315)
        btnCheckEligibility.Name = "btnCheckEligibility"
        btnCheckEligibility.Size = New Size(170, 40)
        btnCheckEligibility.TabIndex = 9
        btnCheckEligibility.Text = "CHECK ELIGIBILITY"
        btnCheckEligibility.UseVisualStyleBackColor = False
        ' 
        ' btnRepayment
        ' 
        btnRepayment.BackColor = Color.LightGreen
        btnRepayment.Enabled = False
        btnRepayment.FlatStyle = FlatStyle.Flat
        btnRepayment.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnRepayment.Location = New Point(255, 315)
        btnRepayment.Name = "btnRepayment"
        btnRepayment.Size = New Size(170, 40)
        btnRepayment.TabIndex = 10
        btnRepayment.Text = "LOAN REPAYMENT"
        btnRepayment.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.LightGreen
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnClear.Location = New Point(160, 550)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(130, 40)
        btnClear.TabIndex = 12
        btnClear.Text = "CLEAR"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(CByte(230), CByte(130), CByte(50))
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Arial", 9F, FontStyle.Bold)
        btnBack.ForeColor = Color.White
        btnBack.Location = New Point(350, 550)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(130, 40)
        btnBack.TabIndex = 13
        btnBack.Text = "BACK"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' grpResults
        ' 
        grpResults.BackColor = Color.White
        grpResults.Controls.Add(lblStatus)
        grpResults.Controls.Add(lblMonthlyTitle)
        grpResults.Controls.Add(lblMonthlyRepayment)
        grpResults.Controls.Add(lblTotalTitle)
        grpResults.Controls.Add(lblTotalRepayment)
        grpResults.Font = New Font("Arial", 10F, FontStyle.Bold)
        grpResults.Location = New Point(65, 379)
        grpResults.Name = "grpResults"
        grpResults.Size = New Size(590, 145)
        grpResults.TabIndex = 11
        grpResults.TabStop = False
        grpResults.Text = "LOAN APPLICATION RESULTS"
        ' 
        ' lblStatus
        ' 
        lblStatus.Font = New Font("Arial", 10F, FontStyle.Bold)
        lblStatus.ForeColor = Color.DarkBlue
        lblStatus.Location = New Point(25, 30)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(530, 25)
        lblStatus.TabIndex = 0
        lblStatus.Text = "Eligibility Status: Not Checked"
        ' 
        ' lblMonthlyTitle
        ' 
        lblMonthlyTitle.AutoSize = True
        lblMonthlyTitle.Location = New Point(25, 70)
        lblMonthlyTitle.Name = "lblMonthlyTitle"
        lblMonthlyTitle.Size = New Size(149, 16)
        lblMonthlyTitle.TabIndex = 1
        lblMonthlyTitle.Text = "Monthly Repayment:"
        ' 
        ' lblMonthlyRepayment
        ' 
        lblMonthlyRepayment.AutoSize = True
        lblMonthlyRepayment.ForeColor = Color.DarkBlue
        lblMonthlyRepayment.Location = New Point(400, 70)
        lblMonthlyRepayment.Name = "lblMonthlyRepayment"
        lblMonthlyRepayment.Size = New Size(35, 16)
        lblMonthlyRepayment.TabIndex = 2
        lblMonthlyRepayment.Text = "0.00"
        ' 
        ' lblTotalTitle
        ' 
        lblTotalTitle.AutoSize = True
        lblTotalTitle.Location = New Point(25, 105)
        lblTotalTitle.Name = "lblTotalTitle"
        lblTotalTitle.Size = New Size(126, 16)
        lblTotalTitle.TabIndex = 3
        lblTotalTitle.Text = "Total Repayment:"
        ' 
        ' lblTotalRepayment
        ' 
        lblTotalRepayment.AutoSize = True
        lblTotalRepayment.ForeColor = Color.DarkBlue
        lblTotalRepayment.Location = New Point(400, 105)
        lblTotalRepayment.Name = "lblTotalRepayment"
        lblTotalRepayment.Size = New Size(35, 16)
        lblTotalRepayment.TabIndex = 4
        lblTotalRepayment.Text = "0.00"
        ' 
        ' LoanManagementForm
        ' 
        BackColor = Color.FromArgb(CByte(235), CByte(240), CByte(245))
        ClientSize = New Size(734, 611)
        Controls.Add(pnlHeader)
        Controls.Add(lblEmployeeName)
        Controls.Add(txtEmployeeName)
        Controls.Add(lblSalary)
        Controls.Add(txtSalary)
        Controls.Add(lblYears)
        Controls.Add(txtYears)
        Controls.Add(lblLoanAmount)
        Controls.Add(txtLoanAmount)
        Controls.Add(btnCheckEligibility)
        Controls.Add(btnRepayment)
        Controls.Add(grpResults)
        Controls.Add(btnClear)
        Controls.Add(btnBack)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "LoanManagementForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Employee Loan Management"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        grpResults.ResumeLayout(False)
        grpResults.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

End Class
