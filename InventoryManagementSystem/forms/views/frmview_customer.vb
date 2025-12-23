Public Class frmview_customer

    Private Sub frmview_customer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'sql = "SELECT SUPLIERCUSTOMERID as CUSTOMERID, FIRSTNAME, LASTNAME, ADDRESS, TELEPHONE, MOBILE, TYPE FROM tblperson WHERE TYPE = 'Customer'"
        sql = "SELECT SUPLIERCUSTOMERID as ID, CODIGO, FIRSTNAME AS NOMBRE, LASTNAME AS APELLIDO, FECHAINGRESO, REGIMEN, TIPOEMP FROM tblperson WHERE TYPE ='Customer'"
        reloadDtg(sql, dtglist)
    End Sub

    Private Sub txtsearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtsearch.TextChanged
        'sql = "SELECT SUPLIERCUSTOMERID as CUSTOMERID, FIRSTNAME, LASTNAME, ADDRESS, TELEPHONE, MOBILE, TYPE FROM tblperson WHERE TYPE = 'Customer' AND  SUPLIERCUSTOMERID LIKE '%" & txtsearch.Text & "%'"
        sql = "SELECT SUPLIERCUSTOMERID as ID, CODIGO, FIRSTNAME AS NOMBRE, LASTNAME AS APELLIDO, FECHAINGRESO, REGIMEN, TIPOEMP FROM tblperson WHERE TYPE ='Customer' AND SUPLIERCUSTOMERID LIKE '%" & txtsearch.Text & "%'"
        reloadDtg(sql, dtglist)
    End Sub

    Private Sub dtglist_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtglist.DoubleClick
        Try
            frm_transaction.txt_cusid.Text = dtglist.CurrentRow.Cells(0).Value
            Me.Close()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class