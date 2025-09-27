Imports System.Runtime.InteropServices
Imports System.Threading

Public Class Form1

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        TextBox9.Text = Val(TextBox1.Text) + Val(TextBox2.Text)
        TextBox1.Enabled = False
        TextBox2.Enabled = False
        TextBox9.Enabled = False
    End Sub


    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        TextBox11.Text = Val(TextBox6.Text) - Val(TextBox5.Text)
        TextBox11.Enabled = False
        TextBox6.Enabled = False
        TextBox5.Enabled = False
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        TextBox10.Text = Val(TextBox4.Text) * Val(TextBox3.Text)
        TextBox10.Enabled = False
        TextBox4.Enabled = False
        TextBox3.Enabled = False
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        TextBox12.Text = Val(TextBox8.Text) / Val(TextBox7.Text)
        TextBox12.Enabled = False
        TextBox8.Enabled = False
        TextBox7.Enabled = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is TextBox Then
                ctrl.Text = ""
                ctrl.Enabled = True
                TextBox1.Focus()
            End If
        Next

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.KeyPreview = True
    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.R Then
            Button1.PerformClick()
        End If
        If e.KeyCode = Keys.E Then
            Button4.PerformClick()
        End If
        If e.KeyCode = Keys.M Then
            Button3.PerformClick()
        End If
        If e.KeyCode = Keys.S Then
            Button2.PerformClick()
        End If
        If e.KeyCode = Keys.D Then
            Button6.PerformClick()
        End If
    End Sub

End Class
