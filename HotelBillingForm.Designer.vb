
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HotelBillingForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblCustomerName As Label
    Friend WithEvents txtCustomerName As TextBox
    Friend WithEvents lblRoomType As Label
    Friend WithEvents cboRoomType As ComboBox
    Friend WithEvents lblNights As Label
    Friend WithEvents txtNights As TextBox

    Friend WithEvents grpServices As GroupBox
    Friend WithEvents chkBreakfast As CheckBox
    Friend WithEvents chkLaundry As CheckBox
    Friend WithEvents chkAirport As CheckBox

    Friend WithEvents grpBill As GroupBox
    Friend WithEvents lblRoomChargesTitle As Label
    Friend WithEvents lblRoomCharges As Label
    Friend WithEvents lblServiceChargesTitle As Label
    Friend WithEvents lblServiceCharges As Label
    Friend WithEvents lblSubtotalTitle As Label
    Friend WithEvents lblSubtotal As Label
    Friend WithEvents lblVATTitle As Label
    Friend WithEvents lblVAT As Label
    Friend WithEvents lblFinalBillTitle As Label
    Friend WithEvents lblFinalBill As Label

    Friend WithEvents lblVIP As Label
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnBack As Button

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

        Me.lblCustomerName = New Label()
        Me.txtCustomerName = New TextBox()

        Me.lblRoomType = New Label()
        Me.cboRoomType = New ComboBox()

        Me.lblNights = New Label()
        Me.txtNights = New TextBox()

        Me.grpServices = New GroupBox()
        Me.chkBreakfast = New CheckBox()
        Me.chkLaundry = New CheckBox()
        Me.chkAirport = New CheckBox()

        Me.grpBill = New GroupBox()

        Me.lblRoomChargesTitle = New Label()
        Me.lblRoomCharges = New Label()

        Me.lblServiceChargesTitle = New Label()
        Me.lblServiceCharges = New Label()

        Me.lblSubtotalTitle = New Label()
        Me.lblSubtotal = New Label()

        Me.lblVATTitle = New Label()
        Me.lblVAT = New Label()

        Me.lblFinalBillTitle = New Label()
        Me.lblFinalBill = New Label()

        Me.lblVIP = New Label()

        Me.btnCalculate = New Button()
        Me.btnClear = New Button()
        Me.btnBack = New Button()

        Me.SuspendLayout()

        ' Form Settings
        Me.Text = "Hotel Billing Module"
        Me.Size = New Size(750, 700)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(235, 240, 245)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False

        ' Header Panel
        Me.pnlHeader.Location = New Point(0, 0)
        Me.pnlHeader.Size = New Size(750, 70)
        Me.pnlHeader.BackColor = Color.FromArgb(35, 65, 110)

        ' Title
        Me.lblTitle.Text = "HOTEL BILLING MODULE"
        Me.lblTitle.Font = New Font("Arial", 17, FontStyle.Bold)
        Me.lblTitle.ForeColor = Color.White
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Location = New Point(225, 22)

        ' Customer Name
        Me.lblCustomerName.Text = "Customer Name:"
        Me.lblCustomerName.Location = New Point(60, 105)
        Me.lblCustomerName.AutoSize = True
        Me.lblCustomerName.Font = New Font("Arial", 10, FontStyle.Bold)

        Me.txtCustomerName.Location = New Point(210, 102)
        Me.txtCustomerName.Size = New Size(430, 25)
        Me.txtCustomerName.Font = New Font("Arial", 10)

        ' Room Type
        Me.lblRoomType.Text = "Room Type:"
        Me.lblRoomType.Location = New Point(60, 150)
        Me.lblRoomType.AutoSize = True
        Me.lblRoomType.Font = New Font("Arial", 10, FontStyle.Bold)

        Me.cboRoomType.Location = New Point(210, 147)
        Me.cboRoomType.Size = New Size(250, 25)
        Me.cboRoomType.Font = New Font("Arial", 10)
        Me.cboRoomType.DropDownStyle = ComboBoxStyle.DropDownList

        Me.cboRoomType.Items.Add("Standard Room (250)")
        Me.cboRoomType.Items.Add("Deluxe Room (400)")
        Me.cboRoomType.Items.Add("Executive Suite (650)")

        ' Number of Nights
        Me.lblNights.Text = "Number of Nights:"
        Me.lblNights.Location = New Point(60, 195)
        Me.lblNights.AutoSize = True
        Me.lblNights.Font = New Font("Arial", 10, FontStyle.Bold)

        Me.txtNights.Location = New Point(210, 192)
        Me.txtNights.Size = New Size(150, 25)
        Me.txtNights.Font = New Font("Arial", 10)

        ' Additional Services Group
        Me.grpServices.Text = "Additional Services"
        Me.grpServices.Location = New Point(60, 240)
        Me.grpServices.Size = New Size(580, 100)
        Me.grpServices.Font = New Font("Arial", 10, FontStyle.Bold)
        Me.grpServices.BackColor = Color.White

        ' Breakfast
        Me.chkBreakfast.Text = "Breakfast (80)"
        Me.chkBreakfast.Location = New Point(20, 40)
        Me.chkBreakfast.AutoSize = True
        Me.chkBreakfast.Font = New Font("Arial", 9)

        ' Laundry
        Me.chkLaundry.Text = "Laundry Service (50)"
        Me.chkLaundry.Location = New Point(200, 40)
        Me.chkLaundry.AutoSize = True
        Me.chkLaundry.Font = New Font("Arial", 9)

        ' Airport Pickup
        Me.chkAirport.Text = "Airport Pickup (150)"
        Me.chkAirport.Location = New Point(400, 40)
        Me.chkAirport.AutoSize = True
        Me.chkAirport.Font = New Font("Arial", 9)

        Me.grpServices.Controls.Add(Me.chkBreakfast)
        Me.grpServices.Controls.Add(Me.chkLaundry)
        Me.grpServices.Controls.Add(Me.chkAirport)

        ' Bill Details Group
        Me.grpBill.Text = "BILL SUMMARY"
        Me.grpBill.Location = New Point(60, 355)
        Me.grpBill.Size = New Size(580, 190)
        Me.grpBill.Font = New Font("Arial", 10, FontStyle.Bold)
        Me.grpBill.BackColor = Color.White

        ' Room Charges
        Me.lblRoomChargesTitle.Text = "Room Charges:"
        Me.lblRoomChargesTitle.Location = New Point(25, 35)
        Me.lblRoomChargesTitle.AutoSize = True

        Me.lblRoomCharges.Text = "0.00"
        Me.lblRoomCharges.Location = New Point(400, 35)
        Me.lblRoomCharges.AutoSize = True
        Me.lblRoomCharges.ForeColor = Color.DarkBlue

        ' Service Charges
        Me.lblServiceChargesTitle.Text = "Service Charges:"
        Me.lblServiceChargesTitle.Location = New Point(25, 65)
        Me.lblServiceChargesTitle.AutoSize = True

        Me.lblServiceCharges.Text = "0.00"
        Me.lblServiceCharges.Location = New Point(400, 65)
        Me.lblServiceCharges.AutoSize = True
        Me.lblServiceCharges.ForeColor = Color.DarkBlue

        ' Subtotal
        Me.lblSubtotalTitle.Text = "Subtotal:"
        Me.lblSubtotalTitle.Location = New Point(25, 95)
        Me.lblSubtotalTitle.AutoSize = True

        Me.lblSubtotal.Text = "0.00"
        Me.lblSubtotal.Location = New Point(400, 95)
        Me.lblSubtotal.AutoSize = True
        Me.lblSubtotal.ForeColor = Color.DarkBlue

        ' VAT
        Me.lblVATTitle.Text = "VAT (12%):"
        Me.lblVATTitle.Location = New Point(25, 125)
        Me.lblVATTitle.AutoSize = True

        Me.lblVAT.Text = "0.00"
        Me.lblVAT.Location = New Point(400, 125)
        Me.lblVAT.AutoSize = True
        Me.lblVAT.ForeColor = Color.DarkBlue

        ' Final Bill
        Me.lblFinalBillTitle.Text = "FINAL BILL:"
        Me.lblFinalBillTitle.Location = New Point(25, 155)
        Me.lblFinalBillTitle.AutoSize = True
        Me.lblFinalBillTitle.Font = New Font("Arial", 11, FontStyle.Bold)

        Me.lblFinalBill.Text = "0.00"
        Me.lblFinalBill.Location = New Point(400, 155)
        Me.lblFinalBill.AutoSize = True
        Me.lblFinalBill.Font = New Font("Arial", 11, FontStyle.Bold)
        Me.lblFinalBill.ForeColor = Color.Green

        ' Add Bill Controls
        Me.grpBill.Controls.Add(Me.lblRoomChargesTitle)
        Me.grpBill.Controls.Add(Me.lblRoomCharges)
        Me.grpBill.Controls.Add(Me.lblServiceChargesTitle)
        Me.grpBill.Controls.Add(Me.lblServiceCharges)
        Me.grpBill.Controls.Add(Me.lblSubtotalTitle)
        Me.grpBill.Controls.Add(Me.lblSubtotal)
        Me.grpBill.Controls.Add(Me.lblVATTitle)
        Me.grpBill.Controls.Add(Me.lblVAT)
        Me.grpBill.Controls.Add(Me.lblFinalBillTitle)
        Me.grpBill.Controls.Add(Me.lblFinalBill)

        ' VIP Message
        Me.lblVIP.Text = ""
        Me.lblVIP.Location = New Point(60, 555)
        Me.lblVIP.Size = New Size(580, 25)
        Me.lblVIP.Font = New Font("Arial", 11, FontStyle.Bold)
        Me.lblVIP.ForeColor = Color.DarkGreen
        Me.lblVIP.TextAlign = ContentAlignment.MiddleCenter

        ' Calculate Button
        Me.btnCalculate.Text = "CALCULATE BILL"
        Me.btnCalculate.Location = New Point(90, 600)
        Me.btnCalculate.Size = New Size(170, 40)
        Me.btnCalculate.BackColor = Color.FromArgb(35, 100, 170)
        Me.btnCalculate.ForeColor = Color.White
        Me.btnCalculate.Font = New Font("Arial", 9, FontStyle.Bold)
        Me.btnCalculate.FlatStyle = FlatStyle.Flat

        ' Clear Button
        Me.btnClear.Text = "CLEAR"
        Me.btnClear.Location = New Point(285, 600)
        Me.btnClear.Size = New Size(120, 40)
        Me.btnClear.BackColor = Color.LightGreen
        Me.btnClear.Font = New Font("Arial", 9, FontStyle.Bold)
        Me.btnClear.FlatStyle = FlatStyle.Flat

        ' Back Button
        Me.btnBack.Text = "BACK"
        Me.btnBack.Location = New Point(430, 600)
        Me.btnBack.Size = New Size(120, 40)
        Me.btnBack.BackColor = Color.FromArgb(230, 130, 50)
        Me.btnBack.ForeColor = Color.White
        Me.btnBack.Font = New Font("Arial", 9, FontStyle.Bold)
        Me.btnBack.FlatStyle = FlatStyle.Flat

        ' Add controls to Form
        Me.pnlHeader.Controls.Add(Me.lblTitle)

        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.lblCustomerName)
        Me.Controls.Add(Me.txtCustomerName)
        Me.Controls.Add(Me.lblRoomType)
        Me.Controls.Add(Me.cboRoomType)
        Me.Controls.Add(Me.lblNights)
        Me.Controls.Add(Me.txtNights)
        Me.Controls.Add(Me.grpServices)
        Me.Controls.Add(Me.grpBill)
        Me.Controls.Add(Me.lblVIP)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnBack)

        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

End Class
