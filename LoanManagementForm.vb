Public Class LoanManagementForm

    Private Sub btnCheckEligibility_Click(sender As Object, e As EventArgs) Handles btnCheckEligibility.Click
        If String.IsNullOrWhiteSpace(txtEmployeeName.Text) OrElse String.IsNullOrWhiteSpace(txtSalary.Text) OrElse String.IsNullOrWhiteSpace(txtYears.Text) Then
            MessageBox.Show("Please fill in all employee details.")
            Exit Sub
        End If

        Dim salary As Double = Val(txtSalary.Text)
        Dim years As Integer = CInt(Val(txtYears.Text))

        If salary >= 2000 AndAlso years >= 2 Then
            lblStatus.Text = "Loan Application Approved"
            lblStatus.ForeColor = Color.Green
            btnRepayment.Enabled = True
            MessageBox.Show("Employee is eligible for a loan.")
        Else
            lblStatus.Text = "Loan Application Rejected"
            lblStatus.ForeColor = Color.Red
            btnRepayment.Enabled = False
            MessageBox.Show("Loan Application Rejected")
        End If
    End Sub

    Private Sub btnRepayment_Click(sender As Object, e As EventArgs) Handles btnRepayment.Click
        Dim loanAmount As Double = Val(txtLoanAmount.Text)

        If loanAmount <= 0 Then
            MessageBox.Show("Please enter a valid loan amount.")
            Exit Sub
        End If

        Dim rate As Double = 0.1 / 12
        Dim months As Integer = 36
        Dim power As Double = (1 + rate) ^ months
        Dim monthlyPayment As Double = (loanAmount * rate * power) / (power - 1)
        Dim totalPayment As Double = monthlyPayment * months

        lblMonthlyRepayment.Text = "GH₵ " & monthlyPayment.ToString("N2")
        lblTotalRepayment.Text = "GH₵ " & totalPayment.ToString("N2")
        MessageBox.Show("Loan repayment calculated successfully.")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtEmployeeName.Clear()
        txtSalary.Clear()
        txtYears.Clear()
        txtLoanAmount.Clear()

        lblStatus.Text = "Eligibility Status: Not Checked"
        lblStatus.ForeColor = Color.DarkBlue
        lblMonthlyRepayment.Text = "GH₵ 0.00"
        lblTotalRepayment.Text = "GH₵ 0.00"
        btnRepayment.Enabled = False
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        If Me.Owner IsNot Nothing Then Me.Owner.Show()
        Me.Close()
    End Sub

End Class