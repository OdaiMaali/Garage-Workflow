Imports System.Data.SqlClient

Module modDbConnection

    'VORTEX\SQLEXPRESS
    'AhmadAlsharaPC

    Public ConStr As String = "Data Source=VORTEX\SQLEXPRESS;Initial Catalog=GarageFlow;Integrated Security=True;TrustServerCertificate=True"

    Public Con As New SqlConnection(ConStr)

    Public LoggedInUsername As String

End Module
