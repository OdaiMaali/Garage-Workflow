Imports System.Data
Imports System.Data.SqlClient
Imports Guna.UI2.WinForms
Imports System.Drawing
Imports System.Drawing.Printing

Public Class FrmSales

    Private WithEvents ReceiptPrintDocument As New PrintDocument()
    Private PendingSaleID As Integer = 0
    Private PendingSaleType As String = ""
    Private PendingCustomerName As String = ""
    Private PendingCustomerPhone As String = ""
    Private PendingVehicle As String = ""
    Private PendingMechanic As String = ""
    Private PendingCashier As String = ""
    Private PendingSaleDate As DateTime
    Private PendingReceiptItems As DataTable
    Private ReceiptItemIndex As Integer = 0
    Private SelectedCustomerID As Integer = 0
    Private SelectedRepairOrderID As Integer = 0
    Public StartPanel As String = ""
    Private SaleItems As New DataTable

    Private Sub FrmSales_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        NewSalePanel.Visible = (StartPanel = "FreshSale")
        RepairOrderSalePanel.Visible = (StartPanel = "RepairOrder")
        NewSaleCustomerSearchList.Visible = False
        RepairOrderSearchList.Visible = False
        NewSaleServiceAndPartsSearchList.Visible = False
        RoSaleServiceAndPartsSearchList.Visible = False
        ReceiptPanel.Visible = False
        SaleItems.Columns.Add("ItemType", GetType(String))
        SaleItems.Columns.Add("ServiceID", GetType(Integer))
        SaleItems.Columns.Add("PartID", GetType(Integer))
        SaleItems.Columns.Add("ItemName", GetType(String))
        SaleItems.Columns.Add("Quantity", GetType(Integer))
        SaleItems.Columns.Add("UnitPrice", GetType(Decimal))
    End Sub

    Private Sub btnNewSale_Click(sender As Object, e As EventArgs) Handles btnNewSale.Click
        RepairOrderSalePanel.Hide()
        NewSalePanel.Show()
        ClearFreshSale()
    End Sub

    Private Sub btnROSale_Click(sender As Object, e As EventArgs) Handles btnROSale.Click
        NewSalePanel.Hide()
        RepairOrderSalePanel.Show()
        ClearRepairOrderSale()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub txtNewSaleCustomerSearch_TextChanged(sender As Object, e As EventArgs) Handles txtNewSaleCustomerSearch.TextChanged
        NewSaleCustomerSearchList.DataSource = Nothing
        SelectedCustomerID = 0
        If txtNewSaleCustomerSearch.Text.Trim() = "" Then
            NewSaleCustomerSearchList.Visible = False
            Return
        End If
        Dim query As String =
            "SELECT CustomerID, FullName + ' (' + Phone + ')' AS DisplayText " &
            "FROM Customers WHERE FullName LIKE @Search OR Phone LIKE @Search " &
            "ORDER BY FullName"
        Using conn As New SqlConnection(ConStr)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Search", "%" & txtNewSaleCustomerSearch.Text.Trim() & "%")
                Dim adapter As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                NewSaleCustomerSearchList.DisplayMember = "DisplayText"
                NewSaleCustomerSearchList.ValueMember = "CustomerID"
                NewSaleCustomerSearchList.DataSource = dt
                NewSaleCustomerSearchList.Visible = dt.Rows.Count > 0
            End Using
        End Using
    End Sub

    Private Sub txtNewSaleCustomerSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNewSaleCustomerSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If NewSaleCustomerSearchList.Items.Count > 0 Then
                NewSaleCustomerSearchList.SelectedIndex = 0
                LoadFreshSaleCustomer()
            End If
        End If
    End Sub

    Private Sub NewSaleCustomerSearchList_DoubleClick(sender As Object, e As EventArgs) Handles NewSaleCustomerSearchList.DoubleClick
        LoadFreshSaleCustomer()
    End Sub

    Private Sub LoadFreshSaleCustomer()
        If NewSaleCustomerSearchList.SelectedIndex = -1 Then Return

        SelectedCustomerID = Convert.ToInt32(NewSaleCustomerSearchList.SelectedValue)

        Dim query As String = "SELECT FullName, Phone FROM Customers WHERE CustomerID = @CustomerID"

        Using conn As New SqlConnection(ConStr)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@CustomerID", SelectedCustomerID)
                conn.Open()

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        txtFullnameNewSale.Text = reader("FullName").ToString()
                        txtPhoneNumberNewSale.Text = reader("Phone").ToString()
                    End If
                End Using
            End Using
        End Using

        NewSaleCustomerSearchList.Visible = False
    End Sub

    Private Sub txtRepairOrderSearch_TextChanged(sender As Object, e As EventArgs) Handles txtRepairOrderSearch.TextChanged
        RepairOrderSearchList.DataSource = Nothing
        RepairOrderSearchList.Items.Clear()
        SelectedRepairOrderID = 0

        If txtRepairOrderSearch.Text.Trim() = "" Then
            RepairOrderSearchList.Visible = False
            Return
        End If

        Dim query As String =
            "SELECT r.RepairOrderID, " &
            "c.FullName + ' + ' + v.Make + ' ' + v.Model + ' ' + CAST(v.Year AS varchar(4)) + " &
            "' - ' + v.PlateNumber AS DisplayText " &
            "FROM RepairOrders r " &
            "INNER JOIN Vehicles v ON r.VehicleID = v.VehicleID " &
            "INNER JOIN Customers c ON v.CustomerID = c.CustomerID " &
            "WHERE r.Status NOT IN ('Completed', 'Cancelled') " &
            "AND (c.FullName LIKE @Search OR v.Make LIKE @Search OR v.Model LIKE @Search " &
            "OR v.PlateNumber LIKE @Search OR CAST(v.Year AS varchar(4)) LIKE @Search) " &
            "ORDER BY c.FullName, v.Make, v.Model"

        Using conn As New SqlConnection(ConStr)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Search", "%" & txtRepairOrderSearch.Text.Trim() & "%")

                Dim adapter As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)

                RepairOrderSearchList.DisplayMember = "DisplayText"
                RepairOrderSearchList.ValueMember = "RepairOrderID"
                RepairOrderSearchList.DataSource = dt
                RepairOrderSearchList.Visible = dt.Rows.Count > 0
            End Using
        End Using
    End Sub

    Private Sub txtRepairOrderSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtRepairOrderSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If RepairOrderSearchList.Items.Count > 0 Then
                RepairOrderSearchList.SelectedIndex = 0
                LoadRepairOrder()
            End If
        End If
    End Sub

    Private Sub RepairOrderSearchList_DoubleClick(sender As Object, e As EventArgs) Handles RepairOrderSearchList.DoubleClick
        LoadRepairOrder()
    End Sub

    Private Sub LoadRepairOrder()
        If RepairOrderSearchList.SelectedIndex = -1 Then Return

        SelectedRepairOrderID = Convert.ToInt32(RepairOrderSearchList.SelectedValue)

        Dim query As String =
            "SELECT r.RepairOrderID, r.DateOpened, r.Status, r.ProblemDescription, " &
            "c.CustomerID, c.FullName, c.Phone, v.Make, v.Model, v.Year, v.PlateNumber, " &
            "m.FullName AS MechanicName " &
            "FROM RepairOrders r " &
            "INNER JOIN Vehicles v ON r.VehicleID = v.VehicleID " &
            "INNER JOIN Customers c ON v.CustomerID = c.CustomerID " &
            "LEFT JOIN Mechanics m ON r.MechanicID = m.MechanicID " &
            "WHERE r.RepairOrderID = @RepairOrderID"

        Using conn As New SqlConnection(ConStr)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@RepairOrderID", SelectedRepairOrderID)
                conn.Open()

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        SelectedCustomerID = Convert.ToInt32(reader("CustomerID"))

                        txtFullnameViewRO.Text = reader("FullName").ToString()
                        txtPhoneNumberViewRO.Text = reader("Phone").ToString()
                        txtVehicleMakeViewRO.Text = reader("Make").ToString()
                        txtVehicleModelViewRO.Text = reader("Model").ToString()
                        txtVehicleYearViewRO.Text = reader("Year").ToString()
                        txtVehiclePlateNumberViewRO.Text = reader("PlateNumber").ToString()

                        ViewROViewAppointmentDateTime.Value = Convert.ToDateTime(reader("DateOpened"))
                        ViewROcbAppointmentTime.Text = Convert.ToDateTime(reader("DateOpened")).ToString("hh:mm tt")
                        ViewROcbViewAppointmentStatus.Text = reader("Status").ToString()

                        If IsDBNull(reader("MechanicName")) Then
                            vbViewRoMechanic.Text = ""
                        Else
                            vbViewRoMechanic.Text = reader("MechanicName").ToString()
                        End If
                    Else
                        MessageBox.Show("Repair Order not found.")
                    End If
                End Using
            End Using
        End Using

        RepairOrderSearchList.Visible = False
    End Sub

    Private Sub SearchSaleItems(searchBox As Guna2TextBox, resultList As ListBox)
        resultList.DataSource = Nothing
        resultList.Items.Clear()

        If searchBox.Text.Trim() = "" Then
            resultList.Visible = False
            Return
        End If

        Dim query As String =
            "SELECT 'Service' AS ItemType, ServiceID AS ItemID, ServiceName AS ItemName, " &
            "Price AS UnitPrice, CAST(NULL AS INT) AS StockQty, " &
            "'Service: ' + ServiceName + ' - ' + CAST(Price AS varchar(20)) AS DisplayText " &
            "FROM Services WHERE ServiceName LIKE @Search " &
            "UNION ALL " &
            "SELECT 'Part' AS ItemType, PartID AS ItemID, PartName AS ItemName, " &
            "UnitPrice AS UnitPrice, QuantityInStock AS StockQty, " &
            "'Part: ' + PartName + ' (' + PartNumber + ') - Stock: ' + CAST(QuantityInStock AS varchar(10)) AS DisplayText " &
            "FROM SpareParts WHERE (PartName LIKE @Search OR PartNumber LIKE @Search) " &
            "AND QuantityInStock > 0 ORDER BY ItemName"

        Using conn As New SqlConnection(ConStr)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Search", "%" & searchBox.Text.Trim() & "%")

                Dim adapter As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)

                resultList.DisplayMember = "DisplayText"
                resultList.ValueMember = "ItemID"
                resultList.DataSource = dt
                resultList.Visible = dt.Rows.Count > 0
            End Using
        End Using
    End Sub

    Private Sub txtNewSaleServiceAndPartsSearch_TextChanged(sender As Object, e As EventArgs) Handles txtNewSaleServiceAndPartsSearch.TextChanged
        SearchSaleItems(txtNewSaleServiceAndPartsSearch, NewSaleServiceAndPartsSearchList)
    End Sub

    Private Sub txtRoSaleServiceAndPartsSearch_TextChanged(sender As Object, e As EventArgs) Handles txtRoSaleServiceAndPartsSearch.TextChanged
        SearchSaleItems(txtRoSaleServiceAndPartsSearch, RoSaleServiceAndPartsSearchList)
    End Sub

    Private Sub NewSaleServiceAndPartsSearchList_DoubleClick(sender As Object, e As EventArgs) Handles NewSaleServiceAndPartsSearchList.DoubleClick
        AddSelectedSaleItem(NewSaleServiceAndPartsSearchList, txtNewSaleServiceAndPartsSearch, RtbNewSaleServiceAndParts)
    End Sub

    Private Sub RoSaleServiceAndPartsSearchList_DoubleClick(sender As Object, e As EventArgs) Handles RoSaleServiceAndPartsSearchList.DoubleClick
        AddSelectedSaleItem(RoSaleServiceAndPartsSearchList, txtRoSaleServiceAndPartsSearch, RtbROServiceAndParts)
    End Sub

    Private Sub txtNewSaleServiceAndPartsSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNewSaleServiceAndPartsSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If NewSaleServiceAndPartsSearchList.Items.Count > 0 Then
                NewSaleServiceAndPartsSearchList.SelectedIndex = 0
                AddSelectedSaleItem(NewSaleServiceAndPartsSearchList, txtNewSaleServiceAndPartsSearch, RtbNewSaleServiceAndParts)
            End If
        End If
    End Sub

    Private Sub txtRoSaleServiceAndPartsSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtRoSaleServiceAndPartsSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If RoSaleServiceAndPartsSearchList.Items.Count > 0 Then
                RoSaleServiceAndPartsSearchList.SelectedIndex = 0
                AddSelectedSaleItem(RoSaleServiceAndPartsSearchList, txtRoSaleServiceAndPartsSearch, RtbROServiceAndParts)
            End If
        End If
    End Sub

    Private Sub AddSelectedSaleItem(resultList As ListBox, searchBox As Guna2TextBox, reasonBox As RichTextBox)
        If resultList.SelectedIndex = -1 Then Return

        Dim selectedRow As DataRowView = CType(resultList.SelectedItem, DataRowView)
        Dim itemType As String = selectedRow("ItemType").ToString()
        Dim itemID As Integer = Convert.ToInt32(selectedRow("ItemID"))
        Dim itemName As String = selectedRow("ItemName").ToString()
        Dim unitPrice As Decimal = Convert.ToDecimal(selectedRow("UnitPrice"))

        If itemType = "Part" Then
            Dim stock As Integer = Convert.ToInt32(selectedRow("StockQty"))
            Dim existingQuantity As Integer = 0

            For Each item As DataRow In SaleItems.Rows
                If item("ItemType").ToString() = "Part" AndAlso Convert.ToInt32(item("PartID")) = itemID Then
                    existingQuantity = Convert.ToInt32(item("Quantity"))
                End If
            Next

            If existingQuantity + 1 > stock Then
                MessageBox.Show("There is not enough stock for this part.")
                Return
            End If
        End If

        Dim found As Boolean = False

        For Each item As DataRow In SaleItems.Rows
            If item("ItemType").ToString() = itemType Then
                If itemType = "Service" AndAlso Not IsDBNull(item("ServiceID")) AndAlso Convert.ToInt32(item("ServiceID")) = itemID Then
                    item("Quantity") = Convert.ToInt32(item("Quantity")) + 1
                    found = True
                    Exit For
                ElseIf itemType = "Part" AndAlso Not IsDBNull(item("PartID")) AndAlso Convert.ToInt32(item("PartID")) = itemID Then
                    item("Quantity") = Convert.ToInt32(item("Quantity")) + 1
                    found = True
                    Exit For
                End If
            End If
        Next

        If Not found Then
            Dim newItem As DataRow = SaleItems.NewRow()
            newItem("ItemType") = itemType

            If itemType = "Service" Then
                newItem("ServiceID") = itemID
                newItem("PartID") = DBNull.Value
            Else
                newItem("ServiceID") = DBNull.Value
                newItem("PartID") = itemID
            End If

            newItem("ItemName") = itemName
            newItem("Quantity") = 1
            newItem("UnitPrice") = unitPrice
            SaleItems.Rows.Add(newItem)
        End If

        UpdateSaleItemsDisplay(reasonBox)
        searchBox.Clear()
        resultList.DataSource = Nothing
        resultList.Items.Clear()
        resultList.Visible = False
    End Sub

    Private Sub UpdateSaleItemsDisplay(reasonBox As RichTextBox)
        reasonBox.Clear()

        Dim total As Decimal = 0

        For Each item As DataRow In SaleItems.Rows
            Dim quantity As Integer = Convert.ToInt32(item("Quantity"))
            Dim price As Decimal = Convert.ToDecimal(item("UnitPrice"))
            Dim lineTotal As Decimal = quantity * price

            reasonBox.AppendText(item("ItemType").ToString() & ": " & item("ItemName").ToString() & " x" & quantity & " @ " & price.ToString("0.00") & " = " & lineTotal.ToString("0.00") & Environment.NewLine)
            total += lineTotal
        Next

        reasonBox.AppendText(Environment.NewLine & "TOTAL: " & total.ToString("0.00"))
    End Sub

    Private Sub btnNewSaleSave_Click(sender As Object, e As EventArgs) Handles btnNewSaleSave.Click
        If SelectedCustomerID = 0 Then
            MessageBox.Show("Please select a customer first.")
            Return
        End If

        If SaleItems.Rows.Count = 0 Then
            MessageBox.Show("Please add at least one service or spare part.")
            Return
        End If

        SaveSale("Fresh", SelectedCustomerID, Nothing)
    End Sub

    Private Sub btnFinishROSale_Click(sender As Object, e As EventArgs) Handles btnFinishROSale.Click
        If SelectedRepairOrderID = 0 Or SelectedCustomerID = 0 Then
            MessageBox.Show("Please select a Repair Order first.")
            Return
        End If

        If SaleItems.Rows.Count = 0 Then
            MessageBox.Show("Please add at least one service or spare part.")
            Return
        End If

        SaveSale("RepairOrder", SelectedCustomerID, SelectedRepairOrderID)
    End Sub

    Private Sub SaveSale(saleType As String, customerID As Integer, repairOrderID As Object)
        Dim subtotal As Decimal = 0

        For Each item As DataRow In SaleItems.Rows
            subtotal += Convert.ToInt32(item("Quantity")) * Convert.ToDecimal(item("UnitPrice"))
        Next

        Using conn As New SqlConnection(ConStr)
            conn.Open()

            Using transaction As SqlTransaction = conn.BeginTransaction()
                Try
                    Dim query As String =
                        "INSERT INTO Sales (SaleType, CustomerID, RepairOrderID, Subtotal, Discount, Tax, Total, Status) " &
                        "OUTPUT INSERTED.SaleID VALUES (@SaleType, @CustomerID, @RepairOrderID, @Subtotal, 0, 0, @Total, 'Completed')"

                    Dim saleID As Integer

                    Using cmd As New SqlCommand(query, conn, transaction)
                        cmd.Parameters.AddWithValue("@SaleType", saleType)
                        cmd.Parameters.AddWithValue("@CustomerID", customerID)

                        If repairOrderID Is Nothing Then
                            cmd.Parameters.AddWithValue("@RepairOrderID", DBNull.Value)
                        Else
                            cmd.Parameters.AddWithValue("@RepairOrderID", repairOrderID)
                        End If

                        cmd.Parameters.AddWithValue("@Subtotal", subtotal)
                        cmd.Parameters.AddWithValue("@Total", subtotal)

                        saleID = Convert.ToInt32(cmd.ExecuteScalar())
                    End Using

                    For Each item As DataRow In SaleItems.Rows
                        Dim quantity As Integer = Convert.ToInt32(item("Quantity"))
                        Dim unitPrice As Decimal = Convert.ToDecimal(item("UnitPrice"))
                        Dim lineTotal As Decimal = quantity * unitPrice

                        Dim insertItem As String =
                            "INSERT INTO SaleItems (SaleID, ItemType, ServiceID, PartID, ItemName, Quantity, UnitPrice, LineTotal) " &
                            "VALUES (@SaleID, @ItemType, @ServiceID, @PartID, @ItemName, @Quantity, @UnitPrice, @LineTotal)"

                        Using itemCmd As New SqlCommand(insertItem, conn, transaction)
                            itemCmd.Parameters.AddWithValue("@SaleID", saleID)
                            itemCmd.Parameters.AddWithValue("@ItemType", item("ItemType"))

                            If IsDBNull(item("ServiceID")) Then
                                itemCmd.Parameters.AddWithValue("@ServiceID", DBNull.Value)
                            Else
                                itemCmd.Parameters.AddWithValue("@ServiceID", item("ServiceID"))
                            End If

                            If IsDBNull(item("PartID")) Then
                                itemCmd.Parameters.AddWithValue("@PartID", DBNull.Value)
                            Else
                                itemCmd.Parameters.AddWithValue("@PartID", item("PartID"))
                            End If

                            itemCmd.Parameters.AddWithValue("@ItemName", item("ItemName"))
                            itemCmd.Parameters.AddWithValue("@Quantity", quantity)
                            itemCmd.Parameters.AddWithValue("@UnitPrice", unitPrice)
                            itemCmd.Parameters.AddWithValue("@LineTotal", lineTotal)
                            itemCmd.ExecuteNonQuery()
                        End Using

                        If item("ItemType").ToString() = "Part" Then
                            Using stockCmd As New SqlCommand(
                                "UPDATE SpareParts SET QuantityInStock = QuantityInStock - @Quantity " &
                                "WHERE PartID = @PartID AND QuantityInStock >= @Quantity", conn, transaction)

                                stockCmd.Parameters.AddWithValue("@Quantity", quantity)
                                stockCmd.Parameters.AddWithValue("@PartID", item("PartID"))

                                If stockCmd.ExecuteNonQuery() = 0 Then
                                    Throw New Exception("Not enough stock for " & item("ItemName").ToString() & ".")
                                End If
                            End Using
                        End If
                    Next

                    transaction.Commit()

                    PrepareReceipt(saleID, saleType)

                    ReceiptPanel.Visible = True
                    ReceiptPanel.BringToFront()

                Catch ex As Exception
                    transaction.Rollback()
                    MessageBox.Show(ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub ClearFreshSale()
        SelectedCustomerID = 0
        SaleItems.Clear()

        txtNewSaleCustomerSearch.Clear()
        txtFullnameNewSale.Clear()
        txtPhoneNumberNewSale.Clear()
        RtbNewSaleServiceAndParts.Clear()
        txtNewSaleServiceAndPartsSearch.Clear()

        NewSaleCustomerSearchList.Visible = False
        NewSaleServiceAndPartsSearchList.Visible = False
    End Sub

    Private Sub ClearRepairOrderSale()
        SelectedCustomerID = 0
        SelectedRepairOrderID = 0
        SaleItems.Clear()

        txtRepairOrderSearch.Clear()
        txtFullnameViewRO.Clear()
        txtPhoneNumberViewRO.Clear()
        txtVehicleMakeViewRO.Clear()
        txtVehicleModelViewRO.Clear()
        txtVehicleYearViewRO.Clear()
        txtVehiclePlateNumberViewRO.Clear()
        RtbROServiceAndParts.Clear()
        txtRoSaleServiceAndPartsSearch.Clear()

        RepairOrderSearchList.Visible = False
        RoSaleServiceAndPartsSearchList.Visible = False

        vbViewRoMechanic.Text = ""
        ViewROcbViewAppointmentStatus.Text = ""
        ViewROcbAppointmentTime.Text = ""
    End Sub

    Private Sub PrepareReceipt(saleID As Integer, saleType As String)
        PendingSaleID = saleID
        PendingSaleType = saleType
        PendingSaleDate = DateTime.Now
        PendingReceiptItems = SaleItems.Copy()

        If saleType = "Fresh" Then
            PendingCustomerName = txtFullnameNewSale.Text
            PendingCustomerPhone = txtPhoneNumberNewSale.Text
            PendingVehicle = ""
            PendingMechanic = ""
        Else
            PendingCustomerName = txtFullnameViewRO.Text
            PendingCustomerPhone = txtPhoneNumberViewRO.Text
            PendingVehicle = txtVehicleMakeViewRO.Text & " " & txtVehicleModelViewRO.Text & " " & txtVehicleYearViewRO.Text & " - Plate: " & txtVehiclePlateNumberViewRO.Text
            PendingMechanic = vbViewRoMechanic.Text
        End If

        PendingCashier = LoggedInUsername

        Using conn As New SqlConnection(ConStr)
            Using cmd As New SqlCommand("SELECT FullName FROM Users WHERE Username = @Username", conn)
                cmd.Parameters.AddWithValue("@Username", LoggedInUsername)
                conn.Open()

                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing Then
                    PendingCashier = result.ToString()
                End If
            End Using
        End Using
    End Sub

    Private Sub btnPrintReceipt_Click(sender As Object, e As EventArgs) Handles btnPrintReceipt.Click
        Try
            ReceiptPrintDocument.DefaultPageSettings.PaperSize = New PaperSize("A4", 827, 1169)
            ReceiptPrintDocument.DefaultPageSettings.Landscape = False
            ReceiptPrintDocument.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)
            ReceiptItemIndex = 0

            Using preview As New PrintPreviewDialog()
                preview.Document = ReceiptPrintDocument
                preview.WindowState = FormWindowState.Maximized
                preview.ShowDialog()
            End Using
        Catch ex As Exception
            MessageBox.Show("Could not display receipt: " & ex.Message)
        Finally
            ReceiptPanel.Visible = False

            If PendingSaleType = "Fresh" Then
                ClearFreshSale()
            Else
                ClearRepairOrderSale()
            End If
        End Try
    End Sub

    Private Sub btnDontPrintReceipt_Click(sender As Object, e As EventArgs) Handles btnDontPrintReceipt.Click
        ReceiptPanel.Visible = False

        If PendingSaleType = "Fresh" Then
            ClearFreshSale()
        Else
            ClearRepairOrderSale()
        End If
    End Sub

    Private Sub ReceiptPrintDocument_PrintPage(sender As Object, e As PrintPageEventArgs) Handles ReceiptPrintDocument.PrintPage
        Dim graphics As Graphics = e.Graphics
        Dim left As Integer = e.MarginBounds.Left
        Dim right As Integer = e.MarginBounds.Right
        Dim width As Integer = e.MarginBounds.Width
        Dim y As Integer = e.MarginBounds.Top

        Using titleFont As New Font("Arial", 22, FontStyle.Bold),
              headingFont As New Font("Arial", 12, FontStyle.Bold),
              normalFont As New Font("Arial", 10),
              smallFont As New Font("Arial", 9),
              boldFont As New Font("Arial", 10, FontStyle.Bold),
              linePen As New Pen(Color.Black, 1)

            Dim storeName As String = "Garage"
            Dim storePhone As String = ""

            Using conn As New SqlConnection(ConStr)
                Using cmd As New SqlCommand("SELECT TOP 1 StoreName, PhoneNumber FROM Store", conn)
                    conn.Open()

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            If Not IsDBNull(reader("StoreName")) Then storeName = reader("StoreName").ToString()
                            If Not IsDBNull(reader("PhoneNumber")) Then storePhone = reader("PhoneNumber").ToString()
                        End If
                    End Using
                End Using
            End Using

            Dim centerFormat As New StringFormat() With {.Alignment = StringAlignment.Center}
            Dim rightFormat As New StringFormat() With {.Alignment = StringAlignment.Far}

            graphics.DrawString(storeName, titleFont, Brushes.Black, New RectangleF(left, y, width, 35), centerFormat)
            y += 38

            If storePhone <> "" Then
                graphics.DrawString("Phone: " & storePhone, normalFont, Brushes.Black, New RectangleF(left, y, width, 20), centerFormat)
                y += 25
            End If

            graphics.DrawLine(linePen, left, y, right, y)
            y += 15
            graphics.DrawString("SALES RECEIPT", headingFont, Brushes.Black, New RectangleF(left, y, width, 25), centerFormat)
            y += 35

            graphics.DrawString("Sale Number: " & PendingSaleID, normalFont, Brushes.Black, left, y)
            y += 20
            graphics.DrawString("Date: " & PendingSaleDate.ToString("dd/MM/yyyy hh:mm tt"), normalFont, Brushes.Black, left, y)
            y += 20
            graphics.DrawString("Cashier: " & PendingCashier, normalFont, Brushes.Black, left, y)
            y += 20
            graphics.DrawString("Sale Type: " & PendingSaleType, normalFont, Brushes.Black, left, y)
            y += 25

            graphics.DrawLine(linePen, left, y, right, y)
            y += 12
            graphics.DrawString("CUSTOMER DETAILS", headingFont, Brushes.Black, left, y)
            y += 22
            graphics.DrawString("Name: " & PendingCustomerName, normalFont, Brushes.Black, left, y)
            y += 20
            graphics.DrawString("Phone: " & PendingCustomerPhone, normalFont, Brushes.Black, left, y)
            y += 25

            If PendingSaleType = "RepairOrder" Then
                graphics.DrawString("VEHICLE DETAILS", headingFont, Brushes.Black, left, y)
                y += 22
                graphics.DrawString(PendingVehicle, normalFont, Brushes.Black, left, y)
                y += 20
                graphics.DrawString("Mechanic: " & PendingMechanic, normalFont, Brushes.Black, left, y)
                y += 25
            End If

            graphics.DrawLine(linePen, left, y, right, y)
            y += 12
            graphics.DrawString("ITEM", boldFont, Brushes.Black, left, y)
            graphics.DrawString("QTY", boldFont, Brushes.Black, New RectangleF(left + 350, y, 50, 20), rightFormat)
            graphics.DrawString("PRICE", boldFont, Brushes.Black, New RectangleF(left + 430, y, 100, 20), rightFormat)
            graphics.DrawString("TOTAL", boldFont, Brushes.Black, New RectangleF(left + 550, y, 100, 20), rightFormat)
            y += 22
            graphics.DrawLine(linePen, left, y, right, y)
            y += 10

            Dim subtotal As Decimal = 0

            For Each receiptItem As DataRow In PendingReceiptItems.Rows
                subtotal += Convert.ToInt32(receiptItem("Quantity")) * Convert.ToDecimal(receiptItem("UnitPrice"))
            Next

            While ReceiptItemIndex < PendingReceiptItems.Rows.Count
                Dim item As DataRow = PendingReceiptItems.Rows(ReceiptItemIndex)
                Dim itemName As String = item("ItemName").ToString()
                Dim quantity As Integer = Convert.ToInt32(item("Quantity"))
                Dim price As Decimal = Convert.ToDecimal(item("UnitPrice"))
                Dim lineTotal As Decimal = quantity * price

                If y > e.MarginBounds.Bottom - 180 Then
                    e.HasMorePages = True
                    Return
                End If

                graphics.DrawString(itemName, smallFont, Brushes.Black, New RectangleF(left, y, 340, 35))
                graphics.DrawString(quantity.ToString(), smallFont, Brushes.Black, New RectangleF(left + 350, y, 50, 20), rightFormat)
                graphics.DrawString(price.ToString("0.00"), smallFont, Brushes.Black, New RectangleF(left + 430, y, 100, 20), rightFormat)
                graphics.DrawString(lineTotal.ToString("0.00"), smallFont, Brushes.Black, New RectangleF(left + 550, y, 100, 20), rightFormat)
                y += 25
                ReceiptItemIndex += 1
            End While

            y += 10
            graphics.DrawLine(linePen, left, y, right, y)
            y += 15

            graphics.DrawString("Subtotal:", boldFont, Brushes.Black, left + 400, y)
            graphics.DrawString(subtotal.ToString("0.00") & " JOD", boldFont, Brushes.Black, New RectangleF(left + 500, y, 150, 20), rightFormat)
            y += 25
            graphics.DrawString("Discount:", normalFont, Brushes.Black, left + 400, y)
            graphics.DrawString("0.00 JOD", normalFont, Brushes.Black, New RectangleF(left + 500, y, 150, 20), rightFormat)
            y += 22
            graphics.DrawString("Tax:", normalFont, Brushes.Black, left + 400, y)
            graphics.DrawString("0.00 JOD", normalFont, Brushes.Black, New RectangleF(left + 500, y, 150, 20), rightFormat)
            y += 25
            graphics.DrawLine(linePen, left + 380, y, right, y)
            y += 12
            graphics.DrawString("TOTAL:", headingFont, Brushes.Black, left + 400, y)
            graphics.DrawString(subtotal.ToString("0.00") & " JOD", headingFont, Brushes.Black, New RectangleF(left + 500, y, 150, 25), rightFormat)
            y += 50
            graphics.DrawString("Thank you for choosing " & storeName & " !", normalFont, Brushes.Black, New RectangleF(left, y, width, 25), centerFormat)
            e.HasMorePages = False
        End Using
    End Sub

    Public Sub PrintReceiptBySaleID(saleID As Integer)
        PendingSaleID = saleID
        PendingReceiptItems = New DataTable()
        PendingVehicle = ""
        PendingMechanic = ""
        PendingCashier = LoggedInUsername

        Using conn As New SqlConnection(ConStr)
            conn.Open()

            Dim headerQuery As String =
                "SELECT s.SaleType, s.SaleDate, " &
                "c.FullName AS CustomerName, c.Phone AS CustomerPhone, " &
                "v.Make, v.Model, v.Year, v.PlateNumber, " &
                "m.FullName AS MechanicName " &
                "FROM Sales s " &
                "LEFT JOIN Customers c ON s.CustomerID = c.CustomerID " &
                "LEFT JOIN RepairOrders r ON s.RepairOrderID = r.RepairOrderID " &
                "LEFT JOIN Vehicles v ON r.VehicleID = v.VehicleID " &
                "LEFT JOIN Mechanics m ON r.MechanicID = m.MechanicID " &
                "WHERE s.SaleID = @SaleID"

            Using cmd As New SqlCommand(headerQuery, conn)
                cmd.Parameters.AddWithValue("@SaleID", saleID)

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If Not reader.Read() Then
                        MessageBox.Show("Sale not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If

                    PendingSaleType = reader("SaleType").ToString()
                    PendingSaleDate = Convert.ToDateTime(reader("SaleDate"))
                    PendingCustomerName = If(IsDBNull(reader("CustomerName")), "", reader("CustomerName").ToString())
                    PendingCustomerPhone = If(IsDBNull(reader("CustomerPhone")), "", reader("CustomerPhone").ToString())

                    If PendingSaleType = "RepairOrder" AndAlso Not IsDBNull(reader("Make")) Then
                        PendingVehicle = reader("Make").ToString() & " " & reader("Model").ToString() & " " & reader("Year").ToString() & " - Plate: " & reader("PlateNumber").ToString()
                        PendingMechanic = If(IsDBNull(reader("MechanicName")), "", reader("MechanicName").ToString())
                    End If
                End Using
            End Using

            Dim itemsQuery As String = "SELECT ItemName, Quantity, UnitPrice FROM SaleItems WHERE SaleID = @SaleID"

            Using cmd As New SqlCommand(itemsQuery, conn)
                cmd.Parameters.AddWithValue("@SaleID", saleID)
                Using adapter As New SqlDataAdapter(cmd)
                    adapter.Fill(PendingReceiptItems)
                End Using
            End Using

            Using cmd As New SqlCommand("SELECT FullName FROM Users WHERE Username = @Username", conn)
                cmd.Parameters.AddWithValue("@Username", LoggedInUsername)
                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing Then PendingCashier = result.ToString()
            End Using
        End Using

        Try
            ReceiptPrintDocument.DefaultPageSettings.PaperSize = New PaperSize("A4", 827, 1169)
            ReceiptPrintDocument.DefaultPageSettings.Landscape = False
            ReceiptPrintDocument.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)
            ReceiptItemIndex = 0

            Using preview As New PrintPreviewDialog()
                preview.Document = ReceiptPrintDocument
                preview.WindowState = FormWindowState.Maximized
                preview.ShowDialog()
            End Using
        Catch ex As Exception
            MessageBox.Show("Could not display receipt: " & ex.Message)
        End Try
    End Sub
End Class