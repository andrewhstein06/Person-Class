'Andrew Stein
'2/15/2023
'This part of the program allows the user to enter multiple instances of the person class and pass it off to the second form
Option Strict On
Public Class FrontEnd
    Friend Shared listofnames As New List(Of Object)
    Friend objPerson As Person
    Friend objInsuredPerson As InsuredPerson
    Friend strtypeofperson As String
    Dim bolifdelete As Boolean
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim strpersonspayrate As String = txtpersonspayrate.Text
        Dim strpersonsname As String = txtpersonsname.Text
        Dim strpersonssavings As String = txtpersonssavings.Text
        Dim strpersonsweight As String = txtpersonsweight.Text

        Dim decpersonspayrate As Decimal
        Dim decpersonssavings As Decimal
        Dim dblpersonsweight As Double
        Try
            decpersonspayrate = Convert.ToDecimal(strpersonspayrate)
            decpersonssavings = Convert.ToDecimal(strpersonssavings)
            dblpersonsweight = Convert.ToDouble(strpersonsweight)
            'gets the values from the user for their person and adds it to the class
            If cbxcheckall.Checked OrElse cbxmedical.Checked OrElse cbxdental.Checked OrElse cbxvision.Checked Then
                objInsuredPerson = New InsuredPerson(strpersonsname, decpersonspayrate, decpersonssavings, dblpersonsweight, cbxcheckall.Checked, cbxmedical.Checked, cbxvision.Checked, cbxdental.Checked)
                listofnames.Add(objInsuredPerson)
            Else
                objPerson = New Person(strpersonsname, decpersonspayrate, decpersonssavings, dblpersonsweight)
                listofnames.Add(objPerson)
            End If
            lstnamelist.Items.Add(strpersonsname)
        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a nonnumeric value")
        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
        End Try

    End Sub
    Private Sub lstnamelist_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstnamelist.SelectedIndexChanged
        'finds the type of the object and then passes and opens up the back end form
        Try
            strtypeofperson = listofnames.Item(lstnamelist.SelectedIndex()).GetType().ToString()
            If bolifdelete Then
                bolifdelete = False
                MsgBox("Your item has been removed")

            ElseIf strtypeofperson = "Person_Class.InsuredPerson" Then
                objInsuredPerson = CType(listofnames.Item(lstnamelist.SelectedIndex()), InsuredPerson)
                BackEnd.Show()
            Else
                objPerson = CType(listofnames.Item(lstnamelist.SelectedIndex()), Person)
                BackEnd.Show()
            End If
        Catch execption As SystemException
            MsgBox("Something has gone wrong")
        End Try
    End Sub
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            bolifdelete = True
            listofnames.RemoveAt(lstnamelist.SelectedIndex())
            lstnamelist.Items.RemoveAt(lstnamelist.SelectedIndex())
        Catch execption As SystemException
            MsgBox("Please select the person you would like to delete")
            bolifdelete = False
        End Try
    End Sub
    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        txtpersonsname.Clear()
        txtpersonsweight.Clear()
        txtpersonssavings.Clear()
        txtpersonspayrate.Clear()
    End Sub
    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Close()
    End Sub
    Private Sub cbxcheckall_CheckedChanged(sender As Object, e As EventArgs) Handles cbxcheckall.CheckedChanged
        If cbxcheckall.Checked Then
            cbxdental.Checked = True
            cbxmedical.Checked = True
            cbxvision.Checked = True
        Else
            cbxdental.Checked = False
            cbxmedical.Checked = False
            cbxvision.Checked = False
        End If
    End Sub
End Class