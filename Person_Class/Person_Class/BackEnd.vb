'Andrew Stein
'The purpose of this program is to create a class of a person and assign them properties and methods. 
'2/8/2023
Option Strict On
Public Class BackEnd
    Public Shared objPerson As Person
    Public Shared objInsuredPerson As InsuredPerson
    Private Sub btnEat_Click(sender As Object, e As EventArgs) Handles btnEat.Click
        Dim struserinput As String
        Dim dblinput As Double
        Dim bolloopcondition As Boolean = True
        Try
            Do While bolloopcondition = True
                struserinput = InputBox("Please enter the amount of weight you gained in pounds", "Eat", "ex. 1,2,3,4,5 ex. ")
                struserinput = struserinput.ToUpper
                'insures the user intended to hit cancel
                If struserinput = "" Then
                    Dim result As Double
                    result = MsgBox("Did you mean to hit cancel? ", MsgBoxStyle.YesNo, "Cancel")
                    If result = MsgBoxResult.No Then
                        bolloopcondition = True
                    ElseIf result = MsgBoxResult.Yes Then
                        bolloopcondition = False
                    End If
                ElseIf IsNothing(FrontEnd.objInsuredPerson) AndAlso IsNothing(FrontEnd.objPerson) Then
                    bolloopcondition = False
                    MsgBox("Please create an instance of the class by pressing the NEW button")
                Else
                    bolloopcondition = False
                    dblinput = Convert.ToDouble(struserinput)
                    If FrontEnd.strtypeofperson = "Person_Class.InsuredPerson" Then
                        FrontEnd.objInsuredPerson.Eat(dblinput)
                        lblweight.Text = "Weight: " & FrontEnd.objInsuredPerson.ReturnWeight.ToString
                    Else
                        FrontEnd.objPerson.Eat(dblinput)
                        lblweight.Text = "Weight: " & FrontEnd.objPerson.ReturnWeight.ToString
                    End If
                End If
            Loop
        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a nonnumeric value")
        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
        End Try
    End Sub
    Private Sub btnExercise_Click(sender As Object, e As EventArgs) Handles btnExercise.Click
        Dim struserinput As String
        Dim dblinput As Double
        Dim bolloopcondition As Boolean = True
        Try
            Do While bolloopcondition = True
                struserinput = InputBox("Please enter the amount of minutes you exercised", "Exercise", "ex. 15, 30, 45, 60, ex. ")
                struserinput = struserinput.ToUpper
                'insures the user intended to hit cancel
                If struserinput = "" Then
                    Dim result As Double
                    result = MsgBox("Did you mean to hit cancel? ", MsgBoxStyle.YesNo, "Cancel")
                    If result = MsgBoxResult.No Then
                        bolloopcondition = True
                    ElseIf result = MsgBoxResult.Yes Then
                        bolloopcondition = False
                    End If
                ElseIf IsNothing(FrontEnd.objInsuredPerson) AndAlso IsNothing(FrontEnd.objPerson) Then
                    bolloopcondition = False
                    MsgBox("Please create an instance of the class by pressing the NEW button")
                Else
                    bolloopcondition = False
                    dblinput = Convert.ToDouble(struserinput)
                    If FrontEnd.strtypeofperson = "Person_Class.InsuredPerson" Then
                        FrontEnd.objInsuredPerson.Exercise(dblinput)
                        lblweight.Text = "Weight: " & FrontEnd.objInsuredPerson.ReturnWeight.ToString
                    Else
                        FrontEnd.objPerson.Exercise(dblinput)
                        lblweight.Text = "Weight: " & FrontEnd.objPerson.ReturnWeight.ToString
                    End If
                End If
            Loop
        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a nonnumeric value")
        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
        End Try
    End Sub
    Private Sub btnPayMe_Click(sender As Object, e As EventArgs) Handles btnPayMe.Click
        Dim struserinput As String
        Dim dblinput As Double
        Dim bolloopcondition As Boolean = True
        Try
            Do While bolloopcondition = True
                struserinput = InputBox("Please enter the amount of hours you worked", "Pay Me", "ex. 1,2,3,4,5 ex. ")
                struserinput = struserinput.ToUpper
                'insures the user intended to hit cancel
                If struserinput = "" Then
                    Dim result As Double
                    result = MsgBox("Did you mean to hit cancel? ", MsgBoxStyle.YesNo, "Cancel")
                    If result = MsgBoxResult.No Then
                        bolloopcondition = True
                    ElseIf result = MsgBoxResult.Yes Then
                        bolloopcondition = False
                    End If
                ElseIf IsNothing(FrontEnd.objInsuredPerson) AndAlso IsNothing(FrontEnd.objPerson) Then
                    bolloopcondition = False
                    MsgBox("Please create an instance of the class by pressing the NEW button")
                Else
                    'calculates the gross pay
                    bolloopcondition = False
                    dblinput = Convert.ToDouble(struserinput)
                    If FrontEnd.strtypeofperson = "Person_Class.InsuredPerson" Then
                        FrontEnd.objInsuredPerson.PayCheck(dblinput)
                        lblpaycheck.Text = "PayCheck: " & FrontEnd.objInsuredPerson.Returnpaycheck().ToString("C")
                    Else
                        FrontEnd.objPerson.PayCheck(dblinput)
                        lblpaycheck.Text = "PayCheck: " & FrontEnd.objPerson.Returnpaycheck().ToString("C")
                    End If
                End If
            Loop
        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a nonnumeric value")
        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
        End Try
    End Sub
    Private Sub btnPromoteMe_Click(sender As Object, e As EventArgs) Handles btnPromoteMe.Click
        Dim struserinput As String
        Dim decinput As Decimal
        Dim bolloopcondition As Boolean = True
        Try
            Do While bolloopcondition = True
                struserinput = InputBox("Please enter the amount you want to increase your payrate", "Promote Me", "ex. 1,2,3,4,5 ex. ")
                struserinput = struserinput.ToUpper
                'insures the user intended to hit cancel
                If struserinput = "" Then
                    Dim result As Double
                    result = MsgBox("Did you mean to hit cancel? ", MsgBoxStyle.YesNo, "Cancel")
                    If result = MsgBoxResult.No Then
                        bolloopcondition = True
                    ElseIf result = MsgBoxResult.Yes Then
                        bolloopcondition = False
                    End If
                ElseIf IsNothing(FrontEnd.objInsuredPerson) AndAlso IsNothing(FrontEnd.objPerson) Then
                    bolloopcondition = False
                    MsgBox("Please create an instance of the class by pressing the NEW button")
                Else
                    bolloopcondition = False
                    decinput = Convert.ToDecimal(struserinput)
                    If FrontEnd.strtypeofperson = "Person_Class.InsuredPerson" Then
                        FrontEnd.objInsuredPerson.Promotion(decinput)
                        lblpayrate.Text = "PayRate: " & FrontEnd.objInsuredPerson.ReturndecPayRate.ToString
                    Else
                        FrontEnd.objPerson.Promotion(decinput)
                        lblpayrate.Text = "PayRate: " & FrontEnd.objPerson.ReturndecPayRate.ToString
                    End If
                End If
            Loop
        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a nonnumeric value")
        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
        End Try
    End Sub
    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Close()
    End Sub
    Private Sub BackEnd_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If FrontEnd.strtypeofperson = "Person_Class.InsuredPerson" Then
            lblname.Text = "Name: " & FrontEnd.objInsuredPerson.Returnstrname
            lblweight.Text = "Weight: " & FrontEnd.objInsuredPerson.ReturnWeight.ToString
            lblpayrate.Text = "PayRate: " & FrontEnd.objInsuredPerson.ReturndecPayRate.ToString
            lblpaycheck.Text = "PayCheck: " & FrontEnd.objInsuredPerson.Returnsavings.ToString
            If FrontEnd.objInsuredPerson.Returnmedicalinsurance = True Then
                lblMedicalInsurance.Text = "Medical Insurance: 11.43%"
            Else
                lblMedicalInsurance.Text = "Medical Insurance: N/A"
            End If
            If FrontEnd.objInsuredPerson.Returndentalinsurance = True Then
                lblDentalInsurance.Text = "Dental Insurance: .33%"
            Else
                lblDentalInsurance.Text = "Dental Insurance: N/A"
            End If
            If FrontEnd.objInsuredPerson.Returnvisioninsurance = True Then
                lblVisionInsurance.Text = "Vision Insurance: .10%"
            Else
                lblVisionInsurance.Text = "Vision Insurance: N/A"
            End If
        Else
            lblname.Text = "Name: " & FrontEnd.objPerson.Returnstrname
            lblweight.Text = "Weight: " & FrontEnd.objPerson.ReturnWeight.ToString
            lblpayrate.Text = "PayRate: " & FrontEnd.objPerson.ReturndecPayRate.ToString
            lblpaycheck.Text = "PayCheck: " & FrontEnd.objPerson.Returnsavings.ToString
            lblDentalInsurance.Text = "Medical Insurance: N/A"
            lblMedicalInsurance.Text = "Dental Insurance: N/A"
            lblVisionInsurance.Text = "Vision Insurance: N/A"
        End If

    End Sub
End Class


