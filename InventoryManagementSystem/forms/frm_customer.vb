Public Class frm_customer
    Dim ID As String = 0
    Dim maxcolumn
    Private Sub btnsave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsave.Click


        If txtfname.Text = "" Or txtlname.Text = "" Or txtregimen.Text = "" Or txtcodigo.Text = "" Then
            'If txtaddress.Text = "" Or txtfname.Text = "" Or txtlname.Text = "" Or txtregimen.Text = "" And txttelephone.Text = "" Then
            MsgBox("Necesario llenar el campo vacio..", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
        'For Each txt As Control In Panel1.Controls
        '    'If txt.GetType Is GetType(TextBox) Then
        '    '    If txt.Text = "" Then
        '    '        MsgBox("Reaquired to fill up all the empty fields.", MsgBoxStyle.Exclamation)
        '    '        Exit Sub
        '    '    End If
        '    'End If
        '    If txt.GetType Is GetType(RichTextBox) Then
        '        If txt.Text = "" Then
        '            MsgBox("Reaquired to fill up all the empty fields.", MsgBoxStyle.Exclamation)
        '            Exit Sub
        '        End If
        '    End If
        'Next
        sql = "INSERT INTO tblperson (SUPLIERCUSTOMERID, CODIGO, FIRSTNAME, LASTNAME, FECHAINGRESO, TELEPHONE, TYPE)" &
" VALUES ('" & txtcusid.Text & "','" & txtcodigo.Text & "', '" & txtfname.Text & "','" & txtlname.Text & "','" & txtfecha.Text & "','" & txttelephone.Text & "','Customer')"
        create(sql, txtfname.Text & " " & txtlname.Text, txtfname.Text & " " & txtlname.Text)
        '----------------------------------
        sql = "SELECT * FROM tblperson WHERE TYPE ='Customer'"
        reloadDtg(sql, dtglist)
        '---------------------------------
        cleartext(Panel1)
        '----------------------------------
        maxcolumn = dtglist.Columns.Count - 1
        dtglist.Columns(maxcolumn).Visible = False
        dtglist.Columns(0).Visible = False
        '------------------------------------------
        createNoMsg("UPDATE tblautonumber SET FIN = FIN + INCREMENT WHERE ID =1")
        '-------------------------------------
        reloadtxt("SELECT CONCAT(STRT, FIN) FROM tblautonumber WHERE ID = 1")
        txtcusid.Text = dt.Rows(0).Item(0)

        Call btnclear_Click(sender, e)
    End Sub

    Private Sub btnupdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnupdate.Click
        For Each txt As Control In Panel1.Controls
            If txt.GetType Is GetType(TextBox) Then
                If txt.Text = "" Then
                    MsgBox("Necesario llenar el campo vacio..", MsgBoxStyle.Exclamation)
                    Exit Sub
                End If
            End If
            If txt.GetType Is GetType(RichTextBox) Then
                If txt.Text = "" Then
                    MsgBox("Necesario llenar el campo vacio..", MsgBoxStyle.Exclamation)
                    Exit Sub
                End If
            End If
        Next

        sql = "UPDATE tblperson SET CODIGO ='" & txtcodigo.Text & "', FECHAINGRESO ='" & txtfecha.Text & "', FIRSTNAME ='" & txtfname.Text & "', LASTNAME='" & txtlname.Text &
        "', TELEFONO ='" & txttelephone.Text & "', REGIMEN ='" & txtregimen.Text & "', TIPOEMP ='" & txttipoemp.Text & "', COMENTARIO ='" & txtcomentario.Text & "', CARGO ='" & txtcargo.Text & "' WHERE SUPLIERCUSTOMERID ='" & txtcusid.Text & "'"
        updates(sql, txtfname.Text & " " & txtlname.Text, txtfname.Text & " " & txtlname.Text)
        '----------------------------------
        sql = "SELECT * FROM tblperson WHERE TYPE ='Customer'"
        reloadDtg(sql, dtglist)
        '---------------------------------
        cleartext(Panel1)
        '----------------------------------
        maxcolumn = dtglist.Columns.Count - 1
        dtglist.Columns(maxcolumn).Visible = False
        dtglist.Columns(0).Visible = False
        '-------------------------------------
        reloadtxt("SELECT CONCAT(STRT, FIN) FROM tblautonumber WHERE ID = 1")
        ID = dt.Rows(0).Item(0)
    End Sub

    Private Sub btndelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndelete.Click
        Try
            sql = "DELETE FROM tblperson WHERE SUPLIERCUSTOMERID = " & dtglist.CurrentRow.Cells("SUPLIERCUSTOMERID").Value & "'"
            deletes(sql, dtglist.CurrentRow.Cells("SUPLIERCUSTOMERID").Value, dtglist.CurrentRow.Cells("SUPLIERCUSTOMERID").Value)
            '----------------------------------
            sql = "SELECT * FROM tblperson WHERE TYPE ='Customer'"
            reloadDtg(sql, dtglist)
            '---------------------------------
            cleartext(Panel1)
            '----------------------------------
            maxcolumn = dtglist.Columns.Count - 1
            dtglist.Columns(maxcolumn).Visible = False
            dtglist.Columns(0).Visible = False
            '-------------------------------------
            reloadtxt("SELECT CONCAT(STRT, FIN) FROM tblautonumber WHERE ID = 1")
            txtcusid.Text = dt.Rows(0).Item(0)
        Catch ex As Exception
            MsgBox("La accion no es valida.", MsgBoxStyle.Exclamation)
        End Try


    End Sub

    Private Sub txtsearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtsearch.TextChanged
        sql = "SELECT * FROM tblperson WHERE TYPE ='Customer' AND  SUPLIERCUSTOMERID LIKE '%" & txtsearch.Text & "%'"
        reloadDtg(sql, dtglist)
        '---------------------------------- 
        cleartext(Panel1)
        '----------------------------------
        maxcolumn = dtglist.Columns.Count - 1
        dtglist.Columns(maxcolumn).Visible = False
        dtglist.Columns(0).Visible = False
        '-------------------------------------
        reloadtxt("SELECT CONCAT(STRT, FIN) FROM tblautonumber WHERE ID = 1")
        txtcusid.Text = dt.Rows(0).Item(0)


    End Sub

    Private Sub frm_customer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '----------------------------------
        sql = "SELECT * FROM tblperson WHERE TYPE ='Customer'"
        reloadDtg(sql, dtglist)
        '---------------------------------
        cleartext(Panel1)
        '----------------------------------
        maxcolumn = dtglist.Columns.Count - 1
        dtglist.Columns(maxcolumn).Visible = False
        dtglist.Columns(0).Visible = False
        '-------------------------------------
        reloadtxt("SELECT CONCAT(STRT, FIN) FROM tblautonumber WHERE ID = 1")
        txtcusid.Text = dt.Rows(0).Item(0)
        ' MsgBox(ID)
        'reloadtxt("SELECT  `SUPLIERCUSTOMERID` FROM `tblperson` WHERE  `TYPE` ='Customer'")
        'select_navigation(sql)
        inc = 0
        maxrows = dtglist.Rows.Count
        lblinc.Text = inc
        lblmax.Text = maxrows
    End Sub

    Private Sub btnclear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclear.Click
        '----------------------------------
        sql = "SELECT * FROM tblperson WHERE TYPE ='Customer'"
        reloadDtg(sql, dtglist)
        '---------------------------------
        cleartext(Panel1)
        '----------------------------------
        maxcolumn = dtglist.Columns.Count - 1
        dtglist.Columns(maxcolumn).Visible = False
        dtglist.Columns(0).Visible = False
        '-------------------------------------
        reloadtxt("SELECT CONCAT(STRT, FIN) FROM tblautonumber WHERE ID = 1")
        txtcusid.Text = dt.Rows(0).Item(0)
        ' MsgBox(ID)
        reloadtxt("SELECT SUPLIERCUSTOMERID FROM tblperson WHERE TYPE ='Customer'")
        select_navigation(sql)
        lblinc.Text = inc
        lblmax.Text = maxrows
    End Sub

    Private Sub dtglist_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtglist.DoubleClick
        Try
            txtcusid.Text = dtglist.CurrentRow.Cells(1).Value
            reloadtxt("SELECT * FROM tblperson WHERE SUPLIERCUSTOMERID ='" & dtglist.CurrentRow.Cells(1).Value & "'")
            txtcodigo.Text = dt.Rows(0).Item("CODIGO")  ' agregue esta columna 17022025
            txtfname.Text = dt.Rows(0).Item("FIRSTNAME")
            txtlname.Text = dt.Rows(0).Item("LASTNAME")
            txtfecha.Text = dt.Rows(0).Item("FECHAINGRESO")
            txttelephone.Text = dt.Rows(0).Item("TELEFONO")
            txtregimen.Text = dt.Rows(0).Item("REGIMEN")
            txtcargo.Text = dt.Rows(0).Item("CARGO")
        Catch ex As Exception
            MsgBox("La accion no es valida.", MsgBoxStyle.Exclamation)
        End Try
    End Sub

    Private Sub btnadd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnadd.Click
        frm_transaction.txt_cusid.Text = dtglist.CurrentRow.Cells(1).Value
        Me.Close()
    End Sub

    Private Sub btnfirst_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnfirst.Click
        sql = "SELECT SUPLIERCUSTOMERID FROM tblperson WHERE  TYPE ='Customer'"
        select_navigation(sql)
        inc = 0
        lblinc.Text = inc + 1
        navagate_records(txtcusid)
    End Sub

    Private Sub btnprev_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnprev.Click
        Try
            sql = "SELECT SUPLIERCUSTOMERID FROM tblperson WHERE TYPE ='Customer'"
            select_navigation(sql)
            If inc > 0 Then
                inc = 1
                inc = inc - 1
                lblinc.Text = inc + 1
                navagate_records(txtcusid)
            Else
                If inc - 1 Then
                    MsgBox("Primer Registro.", MsgBoxStyle.Information)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnnext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnnext.Click
        Try
            sql = "SELECT SUPLIERCUSTOMERID FROM tblperson WHERE TYPE ='Customer'"
            select_navigation(sql)
            If inc <> maxrows - 1 Then
                inc = inc + 1
                lblinc.Text = inc + 1
                navagate_records(txtcusid)

            Else
                If inc = maxrows - 1 Then
                    MsgBox("No hay mas Filas.", MsgBoxStyle.Information)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnlast_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnlast.Click
        Try
            sql = "SELECT SUPLIERCUSTOMERID FROM tblperson WHERE TYPE ='Customer'"
            select_navigation(sql)
            If inc <> maxrows - 1 Then
                inc = maxrows - 1
                lblinc.Text = inc + 1
                navagate_records(txtcusid)
                'navagate_records(lblid)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txtcusid_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtcusid.TextChanged
        Try

            reloadtxt("SELECT * FROM tblperson WHERE SUPLIERCUSTOMERID ='" & txtcusid.Text & "'")
            txtcodigo.Text = dt.Rows(0).Item("CODIGO")
            txtfname.Text = dt.Rows(0).Item("FIRSTNAME")
            txtlname.Text = dt.Rows(0).Item("LASTNAME")
            txtfecha.Text = dt.Rows(0).Item("FECHAINGRESO")
            txttelephone.Text = dt.Rows(0).Item("TELEFONO")
            txtregimen.Text = dt.Rows(0).Item("REGIMEN")
            txttipoemp.Text = dt.Rows(0).Item("TIPOEMP")
            txtcargo.Text = dt.Rows(0).Item("CARGO")
            txtcomentario.Text = dt.Rows(0).Item("COMENTARIO")
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class