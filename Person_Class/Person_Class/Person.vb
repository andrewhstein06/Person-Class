'Andrew Stein
'The purpose of this program is to create a class of a person and assign them properties and methods. 
'2/8/2023
Option Strict On
Public Class Person
    'This defines the properties of the person
    Protected dblweight As Double
    Protected decSavings As Decimal
    Protected decPayCheck As Decimal
    Protected decPayRate As Decimal
    Protected strname As String

    Sub New(ByVal strpersonname As String, ByVal decpersonspayrate As Decimal, ByVal decpersonssavings As Decimal, ByVal dblpersonsweight As Double)
        dblweight = dblpersonsweight
        decSavings = decpersonssavings
        decPayRate = decpersonspayrate
        strname = strpersonname
    End Sub
    Sub Eat(ByVal dblpoundseaten As Double)
        dblweight += dblpoundseaten
    End Sub

    Sub Exercise(dblminutesexercised As Double)
        Dim dblweightlost As Double = dblminutesexercised / 20
        dblweight -= dblweightlost
    End Sub
    Public Overridable Sub PayCheck(ByVal dblhoursworked As Double)
        decPayCheck = Convert.ToDecimal(dblhoursworked * decPayRate)
    End Sub
    Sub Promotion(decraiseamount As Decimal)
        decPayRate = Convert.ToDecimal(decPayRate + decraiseamount)
    End Sub

    Public Function ReturndecPayRate() As Double
        Return (decPayRate)
    End Function
    Public Function Returnstrname() As String
        Return (strname)
    End Function
    Public Overridable Function Returnpaycheck() As Decimal
        Return (decPayCheck)
    End Function
    Public Function ReturnWeight() As Double
        Return (dblweight)
    End Function
    Public Function Returnsavings() As Double
        Return (decSavings)
    End Function
End Class

'Name: Andrew
'Weight: 165
'Payrate: 10
'Savings: 346

'Name: Malachi
'Weight: 185
'Payrate: 12.5
'Savings: 740

'Name: Zach
'Weight: 395
'Payrate: 11.75
'Savings: 11,593

'Name: Bob
'Weight: 248
'Payrate: 18.25
'Savings: 2,693

'Andrew
'Exercise: 120 ; New Weight: 159
'Eat: 15 ; New Weight: 174
'Hours Worked: 29 ; Paycheck: 256.85
'Promotion: .25 ; New Payrate: 10.25
'Hours Worked: 10 ; Paycheck: 90.75
'Close and Reopen does it save?

'Delete Zach
'Open the other 3 people and make sure they have their proper attributes.


