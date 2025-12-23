'Imports MySql.Data.MySqlClient
Imports System.Data.SqlClient
Module connection
    Public Function mysqldb() As SqlConnection
        'Return New MySqlConnection("server=SRV_PANAVISION;user id=root;password=2012116664;database=db_inventory;sslMode=none")
        Return New SqlConnection("Initial Catalog=db_inventory;" & "Data Source=SRV_PANAVISION;Integrated Security=SSPI;")
    End Function
    Public con As SqlConnection = mysqldb()
End Module
