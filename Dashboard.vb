Public Class Dashboard

    Private Sub btnHotelBilling_Click(sender As Object, e As EventArgs) Handles btnHotelBilling.Click
        Dim hotelBilling As New HotelBillingForm()
        hotelBilling.Show(Me)
        Me.Hide()
    End Sub

    Private Sub btnLoanManagement_Click(sender As Object, e As EventArgs) Handles btnLoanManagement.Click
        Dim loanManagement As New LoanManagementForm()
        loanManagement.Show(Me)
        Me.Hide()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        LoginForm.Show()
        Me.Close()
    End Sub

End Class