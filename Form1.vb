Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboFrom.Items.AddRange({"Celsius", "Fahrenheit", "Kelvin"})
        cboTo.Items.AddRange({"Celsius", "Fahrenheit", "Kelvin"})
        cboFrom.SelectedIndex = 0
        cboTo.SelectedIndex = 1
    End Sub

    Private Sub btnConvert_Click(sender As Object, e As EventArgs) Handles btnConvert.Click
        Dim temp As Double

        If Not Double.TryParse(txtTemp.Text, temp) Then
            MessageBox.Show("Please enter a valid number.", "Invalid Input")
            Return
        End If

        Dim fromUnit As String = cboFrom.SelectedItem.ToString()
        Dim toUnit As String = cboTo.SelectedItem.ToString()

        If fromUnit = toUnit Then
            lblResult.Text = "Result: " & temp & " " & toUnit
            Return
        End If

        ' Convert to Celsius first
        Dim celsius As Double
        Select Case fromUnit
            Case "Celsius"
                celsius = temp
            Case "Fahrenheit"
                celsius = (temp - 32) * 5 / 9
            Case "Kelvin"
                celsius = temp - 273.15
        End Select

        ' Convert Celsius to target
        Dim result As Double
        Select Case toUnit
            Case "Celsius"
                result = celsius
            Case "Fahrenheit"
                result = (celsius * 9 / 5) + 32
            Case "Kelvin"
                result = celsius + 273.15
        End Select

        result = Math.Round(result, 2)
        lblResult.Text = "Result: " & result & " " & toUnit
        lblResult.ForeColor = Color.Green

    End Sub

End Class