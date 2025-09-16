Public Class Form1

    Public Class NegativeAgeException
        Inherits Exception
        Public Sub New(message As String)
            MyBase.New(message)
        End Sub
    End Class

    Private Sub btnAge_Click(sender As Object, e As EventArgs) Handles btnAge.Click
        Try
            Dim age As Integer
            age = Integer.Parse(txtAge.Text)
            If age < 0 Then
                Throw New NegativeAgeException("Age cannot be negative")
            End If
            lblResult.Text = "Valid age entered: " & age
        Catch ex As FormatException
            lblResult.Text = "Error: Please enter a valid number."
        Catch ex As NegativeAgeException
            lblResult.Text = ex.Message
        Catch ex As NegativeAgeException
            lblResult.Text = "An unexpected error occured: " & ex.Message
        End Try
    End Sub
End Class
