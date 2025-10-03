'Andrew Stein
'9/6/2022
'This program will take the input of a theater and will output their gross and net income
Option Strict On
Public Class Form1
    Private Sub btnGo_Click(sender As Object, e As EventArgs) Handles btnGo.Click
        Dim stradultprice As String
        Dim strtchildprice As String
        Dim stradultamount As String
        Dim strchildamount As String

        Dim decadultprice As Decimal
        Dim decchildprice As Decimal
        Dim decadultgross As Decimal
        Dim decchildgross As Decimal
        Dim dectotalgross As Decimal
        Dim decadultnet As Decimal
        Dim decchildnet As Decimal
        Dim dectotalnet As Decimal

        Dim intadultamount As Integer
        Dim intchildamount As Integer

        Try
            stradultprice = txtadultprice.Text
            strtchildprice = txtchildprice.Text
            stradultamount = txtadultamount.Text
            strchildamount = txtchildamount.Text

            decadultprice = Convert.ToDecimal(stradultprice)
            decchildprice = Convert.ToDecimal(strtchildprice)

            intadultamount = Convert.ToInt32(stradultamount)
            intchildamount = Convert.ToInt32(strchildamount)

            decadultgross = decadultprice * intadultamount
            decchildgross = decchildprice * intchildamount
            dectotalgross = decadultgross + decchildgross

            decadultnet = decadultgross / 5
            decchildnet = decchildgross / 5
            dectotalnet = decadultnet + decchildnet

            MsgBox("The adult gross is " & decadultgross)
            MsgBox("The child gross is " & decchildgross)
            MsgBox("The total gross is " & dectotalgross)
            MsgBox("The adult net is " & decadultnet)
            MsgBox("The child net is " & decchildnet)
            MsgBox("The total net is " & dectotalnet)

        Catch exception As OverflowException
            MsgBox("something has gone wrong with the program, please make sure your numbers aren't to large")
        Catch exception As FormatException
            MsgBox("something has gone wrong with the program, please make sure your data is valid")
        Catch exception As SystemException
            MsgBox("something has gone wrong with the program")
        End Try
    End Sub

    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Close()
    End Sub

    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        txtadultamount.Clear()
        txtadultprice.Clear()
        txtchildamount.Clear()
        txtchildprice.Clear()
    End Sub
End Class

'20
'10
'10
'5
'
'200
'50
'250
'40
'10
'50