'Andrew Stein
'3/1/2023
'This allows the user to be insured
Option Strict On
Public Class InsuredPerson
    Inherits Person
    Private dblweight_ As Double
    Private decSavings_ As Decimal
    Private decPayCheck_ As Decimal
    Private decPayRate_ As Decimal
    Private strname_ As String

    Private bolcheckedall_ As Boolean = False
    Private bolmedical_ As Boolean = False
    Private bolvision_ As Boolean = False
    Private boldental_ As Boolean = False
    Sub New(ByVal strpersonname As String, ByVal decpersonspayrate As Decimal, ByVal decpersonssavings As Decimal, ByVal dblpersonsweight As Double, ByVal bolcheckedall As Boolean, ByVal bolmedical As Boolean, ByVal bolvision As Boolean, ByVal boldental As Boolean)
        MyBase.New(strpersonname, decpersonspayrate, decpersonssavings, dblpersonsweight)
        dblweight_ = dblpersonsweight
        decSavings_ = decpersonssavings
        decPayRate_ = decpersonspayrate
        strname_ = strpersonname
        bolcheckedall_ = bolcheckedall
        bolmedical_ = bolmedical
        bolvision_ = bolvision
        boldental_ = boldental
    End Sub
    Public Overrides Sub PayCheck(ByVal dblhoursworked As Double)
        decPayCheck_ = Convert.ToDecimal(dblhoursworked * decPayRate)
    End Sub
    Public Overrides Function Returnpaycheck() As Decimal
        Dim decnetpay As Decimal = decPayCheck_
        If bolcheckedall_ = True Then
            decnetpay -= decPayCheck_ * 0.1143D
        Else
            If bolmedical_ Then
                decnetpay -= decPayCheck_ * 0.11D
            End If
            If bolvision_ Then
                decnetpay -= decPayCheck_ * 0.001D
            End If
            If boldental_ Then
                decnetpay -= decPayCheck_ * 0.0033D
            End If
        End If
        Return (decnetpay)
    End Function
    Public Function Returnmedicalinsurance() As Boolean
        Return (bolmedical_)
    End Function
    Public Function Returnvisioninsurance() As Boolean
        Return (bolvision_)
    End Function
    Public Function Returndentalinsurance() As Boolean
        Return (boldental_)
    End Function
End Class
