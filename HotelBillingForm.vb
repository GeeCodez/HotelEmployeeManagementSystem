Public Class HotelBillingForm

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim customerName As String = txtCustomerName.Text.Trim()
        Dim numberOfNights As Integer

        If customerName = "" Then
            MessageBox.Show("Please enter customer name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCustomerName.Focus()
            Exit Sub
        End If

        If cboRoomType.SelectedIndex = -1 Then
            MessageBox.Show("Please select a room type.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboRoomType.Focus()
            Exit Sub
        End If

        If Not Integer.TryParse(txtNights.Text, numberOfNights) OrElse numberOfNights <= 0 Then
            MessageBox.Show("Please enter a valid number of nights.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNights.Focus()
            Exit Sub
        End If

        Dim roomRate As Decimal
        Select Case cboRoomType.Text
            Case "Standard Room"
                roomRate = 250D
            Case "Deluxe Room"
                roomRate = 400D
            Case "Executive Suite"
                roomRate = 650D
        End Select

        Dim serviceCharges As Decimal = 0D
        If chkBreakfast.Checked Then serviceCharges += 80D
        If chkLaundry.Checked Then serviceCharges += 50D
        If chkAirport.Checked Then serviceCharges += 150D

        Dim roomCharges As Decimal = roomRate * numberOfNights
        Dim subtotal As Decimal = roomCharges + serviceCharges
        Dim vat As Decimal = subtotal * 0.12D
        Dim finalBill As Decimal = subtotal + vat

        lblRoomCharges.Text = "GH₵ " & roomCharges.ToString("N2")
        lblServiceCharges.Text = "GH₵ " & serviceCharges.ToString("N2")
        lblSubtotal.Text = "GH₵ " & subtotal.ToString("N2")
        lblVAT.Text = "GH₵ " & vat.ToString("N2")
        lblFinalBill.Text = "GH₵ " & finalBill.ToString("N2")

        If finalBill > 4000D Then
            lblVIP.Text = "VIP Customer Billing Category"
            lblVIP.ForeColor = Color.DarkGreen
        Else
            lblVIP.Text = ""
        End If

        MessageBox.Show("Bill calculated successfully for " & customerName, "Calculation Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtCustomerName.Clear()
        txtNights.Clear()
        cboRoomType.SelectedIndex = -1

        chkBreakfast.Checked = False
        chkLaundry.Checked = False
        chkAirport.Checked = False

        lblRoomCharges.Text = "GH₵ 0.00"
        lblServiceCharges.Text = "GH₵ 0.00"
        lblSubtotal.Text = "GH₵ 0.00"
        lblVAT.Text = "GH₵ 0.00"
        lblFinalBill.Text = "GH₵ 0.00"
        lblVIP.Text = ""

        txtCustomerName.Focus()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        If Me.Owner IsNot Nothing Then Me.Owner.Show()
        Me.Close()
    End Sub

End Class