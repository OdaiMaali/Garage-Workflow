Imports System.Data.SqlClient

Public Class FrmReplacementParts

    Private SelectedPartID As Integer = 0
    Private SelectedStockPartID As Integer = 0
    Public StartPanel As String = ""

    Private Sub FrmReplacementParts_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        AddPartPanel.Hide()
        ViewPartsPanel.Hide()
        EditPartPanel.Hide()
        AddPartsStockPanel.Hide()

        ViewPartsSearchList.Visible = False
        txtAddStockSearchList.Visible = False

        'txtAddNewPartQuantity.Text = "0"
        'txtAddNewPartQuantity.ReadOnly = True

        txtViewPartsNumber.ReadOnly = True
        txtViewPartsName.ReadOnly = True
        txtViewPartsQuantity.ReadOnly = True
        txtViewPartsPrice.ReadOnly = True

        txtAddStockPartNumber.ReadOnly = True
        txtAddStockPartName.ReadOnly = True
        txtAddStockPrice.ReadOnly = True

        txtEditPartsQuantity.ReadOnly = True

        AddPartsStockPanel.Visible = (StartPanel = "AddStock")
        AddPartPanel.Visible = (StartPanel = "AddNewPart")

    End Sub

    ' SHOW / HIDE VIEW PARTS
    Private Sub btnViewParts_Click(sender As Object, e As EventArgs) Handles btnViewParts.Click

        If ViewPartsPanel.Visible = False Then
            ViewPartsPanel.Show()
            AddPartPanel.Hide()
            AddPartsStockPanel.Hide()
            EditPartPanel.Hide()
        Else
            ViewPartsPanel.Hide()
        End If

    End Sub

    ' SHOW / HIDE ADD NEW PART
    Private Sub btnAddNewParts_Click(sender As Object, e As EventArgs) Handles btnAddNewParts.Click

        If AddPartPanel.Visible = False Then
            AddPartPanel.Show()
            ViewPartsPanel.Hide()
            AddPartsStockPanel.Hide()
            EditPartPanel.Hide()
        Else
            AddPartPanel.Hide()
        End If

    End Sub

    ' SHOW / HIDE ADD STOCK
    Private Sub btnAddPartStock_Click(sender As Object, e As EventArgs) Handles btnAddPartStock.Click

        If AddPartsStockPanel.Visible = False Then
            AddPartsStockPanel.Show()
            AddPartPanel.Hide()
            ViewPartsPanel.Hide()
            EditPartPanel.Hide()
        Else
            AddPartsStockPanel.Hide()
        End If

    End Sub

    ' SEARCH PARTS IN THE VIEW PANEL
    Private Sub txtViewPartsSearch_TextChanged(sender As Object, e As EventArgs) Handles txtViewPartsSearch.TextChanged

        ViewPartsSearchList.Items.Clear()
        SelectedPartID = 0

        If txtViewPartsSearch.Text.Trim() = "" Then
            ViewPartsSearchList.Visible = False
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "SELECT PartName + ' + ' + PartNumber AS SearchResult FROM SpareParts WHERE PartName LIKE @Search OR PartNumber LIKE @Search ORDER BY PartName"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@Search", "%" & txtViewPartsSearch.Text.Trim() & "%")

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            While reader.Read()
                ViewPartsSearchList.Items.Add(reader("SearchResult").ToString())
            End While

            reader.Close()
            Con.Close()

            ViewPartsSearchList.Visible = ViewPartsSearchList.Items.Count > 0

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    ' LOAD THE SELECTED PART IN THE VIEW PANEL
    Private Sub LoadSelectedPart()

        If ViewPartsSearchList.SelectedIndex = -1 Then
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "SELECT TOP 1 PartID, PartName, PartNumber, QuantityInStock, UnitPrice FROM SpareParts WHERE PartName + ' + ' + PartNumber = @SearchResult ORDER BY PartID"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@SearchResult", ViewPartsSearchList.SelectedItem.ToString())

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then

                SelectedPartID = Convert.ToInt32(reader("PartID"))

                txtViewPartsName.Text = reader("PartName").ToString()
                txtViewPartsNumber.Text = reader("PartNumber").ToString()
                txtViewPartsQuantity.Text = reader("QuantityInStock").ToString()
                txtViewPartsPrice.Text = Convert.ToDecimal(reader("UnitPrice")).ToString("0.00")

            Else
                MessageBox.Show("Part not found.")
            End If

            reader.Close()
            Con.Close()

            ViewPartsSearchList.Visible = False

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    ' ENTER KEY IN VIEW SEARCH
    Private Sub txtViewPartsSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtViewPartsSearch.KeyDown

        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True

            If ViewPartsSearchList.Items.Count > 0 Then
                ViewPartsSearchList.SelectedIndex = 0
                LoadSelectedPart()
            End If

        End If

    End Sub

    ' DOUBLE-CLICK IN VIEW SEARCH
    Private Sub ViewPartsSearchList_DoubleClick(sender As Object, e As EventArgs) Handles ViewPartsSearchList.DoubleClick

        LoadSelectedPart()

    End Sub

    ' OPEN EDIT PART PANEL
    Private Sub btnEditPart_Click(sender As Object, e As EventArgs) Handles btnEditPart.Click

        If SelectedPartID = 0 Then
            MessageBox.Show("Please search for a part first.")
            Return
        End If

        txtEditPartsName.Text = txtViewPartsName.Text
        txtEditPartsNumber.Text = txtViewPartsNumber.Text
        txtEditPartsQuantity.Text = txtViewPartsQuantity.Text
        txtEditPartsPrice.Text = txtViewPartsPrice.Text

        ViewPartsPanel.Hide()
        AddPartPanel.Hide()
        AddPartsStockPanel.Hide()
        EditPartPanel.Show()

    End Sub

    ' SAVE EDITED PART DETAILS
    Private Sub btnEditSave_Click(sender As Object, e As EventArgs) Handles btnEditSave.Click

        If SelectedPartID = 0 Then
            MessageBox.Show("Please select a part first.")
            Return
        End If

        If txtEditPartsName.Text.Trim() = "" Or txtEditPartsNumber.Text.Trim() = "" Or txtEditPartsPrice.Text.Trim() = "" Then
            MessageBox.Show("Please fill in all fields.")
            Return
        End If

        Dim partPrice As Decimal

        If Not Decimal.TryParse(txtEditPartsPrice.Text, partPrice) OrElse partPrice < 0 OrElse partPrice > 99999999.99D Then
            MessageBox.Show("Please enter a valid part price.")
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "UPDATE SpareParts SET PartName = @PartName, PartNumber = @PartNumber, UnitPrice = @UnitPrice WHERE PartID = @PartID"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@PartName", txtEditPartsName.Text.Trim())
            cmd.Parameters.AddWithValue("@PartNumber", txtEditPartsNumber.Text.Trim())
            cmd.Parameters.AddWithValue("@UnitPrice", partPrice)
            cmd.Parameters.AddWithValue("@PartID", SelectedPartID)

            cmd.ExecuteNonQuery()

            Con.Close()

            txtViewPartsName.Text = txtEditPartsName.Text.Trim()
            txtViewPartsNumber.Text = txtEditPartsNumber.Text.Trim()
            txtViewPartsPrice.Text = partPrice.ToString("0.00")

            MessageBox.Show("Part updated successfully!")

            EditPartPanel.Hide()
            ViewPartsPanel.Show()

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    ' ADD A NEW PART - STARTING QUANTITY IS ALWAYS ZERO
    Private Sub btnSaveNewPart_Click(sender As Object, e As EventArgs) Handles btnSaveNewPart.Click

        If txtAddNewPartName.Text.Trim() = "" Or txtAddNewPartNumber.Text.Trim() = "" Or txtAddNewPartPrice.Text.Trim() = "" Then
            MessageBox.Show("Please fill in the part name, part number, and price.")
            Return
        End If

        Dim partPrice As Decimal

        If Not Decimal.TryParse(txtAddNewPartPrice.Text, partPrice) OrElse partPrice < 0 OrElse partPrice > 99999999.99D Then
            MessageBox.Show("Please enter a valid part price.")
            Return
        End If

        Try
            Con.Open()

            Dim checkQuery As String = "SELECT COUNT(*) FROM SpareParts WHERE PartNumber = @PartNumber"
            Dim checkCmd As New SqlCommand(checkQuery, Con)
            checkCmd.Parameters.AddWithValue("@PartNumber", txtAddNewPartNumber.Text.Trim())

            If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                Con.Close()
                MessageBox.Show("A part with this part number already exists.")
                Return
            End If

            Dim query As String = "INSERT INTO SpareParts (PartName, PartNumber, QuantityInStock, UnitPrice) VALUES (@PartName, @PartNumber, 0, @UnitPrice)"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@PartName", txtAddNewPartName.Text.Trim())
            cmd.Parameters.AddWithValue("@PartNumber", txtAddNewPartNumber.Text.Trim())
            cmd.Parameters.AddWithValue("@UnitPrice", partPrice)

            cmd.ExecuteNonQuery()

            Con.Close()

            MessageBox.Show("Part added successfully!")

            txtAddNewPartName.Clear()
            txtAddNewPartNumber.Clear()
            txtAddNewPartPrice.Clear()


        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    ' SEARCH FOR A PART IN THE ADD STOCK PANEL
    Private Sub txtAddStockSearch_TextChanged(sender As Object, e As EventArgs) Handles txtAddStockSearch.TextChanged

        txtAddStockSearchList.Items.Clear()
        SelectedStockPartID = 0

        txtAddStockPartName.Clear()
        txtAddStockPartNumber.Clear()
        txtAddStockPrice.Clear()

        If txtAddStockSearch.Text.Trim() = "" Then
            txtAddStockSearchList.Visible = False
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "SELECT PartName + ' + ' + PartNumber AS SearchResult FROM SpareParts WHERE PartName LIKE @Search OR PartNumber LIKE @Search ORDER BY PartName"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@Search", "%" & txtAddStockSearch.Text.Trim() & "%")

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            While reader.Read()
                txtAddStockSearchList.Items.Add(reader("SearchResult").ToString())
            End While

            reader.Close()
            Con.Close()

            txtAddStockSearchList.Visible = txtAddStockSearchList.Items.Count > 0

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    ' LOAD PART SELECTED FOR ADDING STOCK
    Private Sub LoadSelectedStockPart()

        If txtAddStockSearchList.SelectedIndex = -1 Then
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "SELECT TOP 1 PartID, PartName, PartNumber, UnitPrice FROM SpareParts WHERE PartName + ' + ' + PartNumber = @SearchResult ORDER BY PartID"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@SearchResult", txtAddStockSearchList.SelectedItem.ToString())

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then

                SelectedStockPartID = Convert.ToInt32(reader("PartID"))

                txtAddStockPartName.Text = reader("PartName").ToString()
                txtAddStockPartNumber.Text = reader("PartNumber").ToString()
                txtAddStockPrice.Text = Convert.ToDecimal(reader("UnitPrice")).ToString("0.00")

            Else
                MessageBox.Show("Part not found.")
            End If

            reader.Close()
            Con.Close()

            txtAddStockSearchList.Visible = False

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    ' ENTER KEY IN ADD STOCK SEARCH
    Private Sub txtAddStockSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAddStockSearch.KeyDown

        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True

            If txtAddStockSearchList.Items.Count > 0 Then
                txtAddStockSearchList.SelectedIndex = 0
                LoadSelectedStockPart()
            End If

        End If

    End Sub

    ' DOUBLE-CLICK IN ADD STOCK SEARCH
    Private Sub txtAddStockSearchList_DoubleClick(sender As Object, e As EventArgs) Handles txtAddStockSearchList.DoubleClick

        LoadSelectedStockPart()

    End Sub

    ' ADD STOCK TO AN EXISTING PART
    Private Sub btnAddStockSave_Click(sender As Object, e As EventArgs) Handles btnAddStockSave.Click

        If SelectedStockPartID = 0 Then
            MessageBox.Show("Please search for and select a part first.")
            Return
        End If

        Dim quantityToAdd As Integer

        If Not Integer.TryParse(txtAddStockPartQuantity.Text, quantityToAdd) OrElse quantityToAdd <= 0 Then
            MessageBox.Show("Please enter a valid quantity greater than 0.")
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "UPDATE SpareParts SET QuantityInStock = QuantityInStock + @Quantity WHERE PartID = @PartID"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@Quantity", quantityToAdd)
            cmd.Parameters.AddWithValue("@PartID", SelectedStockPartID)

            cmd.ExecuteNonQuery()

            Con.Close()

            MessageBox.Show("Stock added successfully!")

            txtAddStockSearch.Clear()
            txtAddStockPartQuantity.Clear()
            txtAddStockPartName.Clear()
            txtAddStockPartNumber.Clear()
            txtAddStockPrice.Clear()

            txtAddStockSearchList.Items.Clear()
            txtAddStockSearchList.Visible = False

            SelectedStockPartID = 0

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class