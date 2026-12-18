Imports System.Data.SqlClient
Imports System.IO

Public Class frmSplash
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Try
            If System.IO.File.Exists(Application.StartupPath & "\SQLSettings.dat") Then
                If txtActivationID.Text = TextBox1.Text Then
                    ProgressBar1.Visible = True
                    If ProgressBar1.Value >= 100 Then
                        Me.Hide()
                        Timer1.Enabled = False
                        Exit Sub
                    Else
                        ProgressBar1.Value = ProgressBar1.Value + 2

                    End If
                    'ProgressBar1.Value = ProgressBar1.Value + 2
                    'If ProgressBar1.Value > 100 Then Me.ProgressBar1.Value = 100

                    If (ProgressBar1.Value = 10) Then
                        Label3.Text = "Reading modules.."
                    ElseIf (ProgressBar1.Value = 20) Then
                        Label3.Text = "Turning on modules."
                    ElseIf (ProgressBar1.Value = 40) Then
                        Label3.Text = "Starting modules.."
                    ElseIf (ProgressBar1.Value = 60) Then
                        Label3.Text = "Loading modules.."
                    ElseIf (ProgressBar1.Value = 80) Then
                        Label3.Text = "Starting Church Financial System modules.."
                    ElseIf (ProgressBar1.Value = 100) Then
                        MainMDI.Show()
                        Timer1.Enabled = False
                        Me.Hide()
                    End If
                End If
            Else
                ProgressBar1.Visible = True
                If ProgressBar1.Value >= 100 Then
                    Me.Hide()
                    Timer1.Enabled = False
                    Exit Sub
                Else
                    ProgressBar1.Value = ProgressBar1.Value + 2

                End If
                '   If ProgressBar1.Value > 100 Then Me.ProgressBar1.Value = 100

                If (ProgressBar1.Value = 10) Then
                    Label3.Text = "Reading modules.."
                ElseIf (ProgressBar1.Value = 20) Then
                    Label3.Text = "Turning on modules."
                ElseIf (ProgressBar1.Value = 40) Then
                    Label3.Text = "Starting modules.."
                ElseIf (ProgressBar1.Value = 60) Then
                    Label3.Text = "Loading modules.."
                ElseIf (ProgressBar1.Value = 80) Then
                    Label3.Text = "Starting Church Financial System modules.."
                ElseIf (ProgressBar1.Value = 100) Then
                    'frmSqlServerSetting.Reset()
                    'frmSqlServerSetting.Show()
                    MainMDI.Show()
                    Timer1.Enabled = False

                    Timer1.Enabled = False
                    Me.Hide()
                End If
            End If
                If System.IO.File.Exists(Application.StartupPath & "\SQLSettings.dat") Then
                    If txtActivationID.Text <> TextBox1.Text Then
                    ProgressBar1.Visible = True
                    If ProgressBar1.Value >= 100 Then
                        Me.Hide()
                        Timer1.Enabled = False
                        Exit Sub

                    Else
                        ProgressBar1.Value = ProgressBar1.Value + 2

                    End If
                    'ProgressBar1.Value = ProgressBar1.Value + 2
                    'If ProgressBar1.Value > 100 Then Me.ProgressBar1.Value = 100

                    If (ProgressBar1.Value = 10) Then
                        Label3.Text = "Reading modules.."
                    ElseIf (ProgressBar1.Value = 20) Then
                        Label3.Text = "Turning on modules."
                    ElseIf (ProgressBar1.Value = 40) Then
                        Label3.Text = "Starting modules.."
                    ElseIf (ProgressBar1.Value = 60) Then
                        Label3.Text = "Loading modules.."
                    ElseIf (ProgressBar1.Value = 80) Then
                        Label3.Text = "Starting Church Financial System modules.."
                    ElseIf (ProgressBar1.Value = 100) Then
                        '   frmActivation.Show()
                        'MainMDI.Show()
                        'Timer1.Enabled = False

                        Timer1.Enabled = False
                        Me.Hide()
                    End If
                End If
            Else
                ProgressBar1.Visible = True
                If ProgressBar1.Value >= 100 Then
                    Me.Hide()
                    Timer1.Enabled = False
                    Exit Sub
                Else
                    ProgressBar1.Value = ProgressBar1.Value + 2

                End If


                If (ProgressBar1.Value = 10) Then
                    Label3.Text = "Reading modules.."
                ElseIf (ProgressBar1.Value = 20) Then
                    Label3.Text = "Turning on modules."
                ElseIf (ProgressBar1.Value = 40) Then
                    Label3.Text = "Starting modules.."
                ElseIf (ProgressBar1.Value = 60) Then
                    Label3.Text = "Loading modules.."
                ElseIf (ProgressBar1.Value = 80) Then
                    Label3.Text = "Starting Church Financial System modules.."
                ElseIf (ProgressBar1.Value = 100) Then
                    'frmSqlServerSetting.Reset()
                    'frmSqlServerSetting.Show()
                    MainMDI.Show()
                    Timer1.Enabled = False

                    Timer1.Enabled = False
                    Me.Hide()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error!")
            End
        End Try

    End Sub
  
    Private Sub frmSplash_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Try
            If System.IO.File.Exists(Application.StartupPath & "\SQLSettings.dat") Then
                Dim i As System.Management.ManagementObject
                Dim searchInfo_Processor As New System.Management.ManagementObjectSearcher("Select * from Win32_Processor")
                For Each i In searchInfo_Processor.Get()
                    txtHardwareID.Text = i("ProcessorID").ToString
                Next
                Dim st As String = (txtHardwareID.Text)
                ' TextBox1.Text = Encryption.MakePassword(st, 659)

                'AppPath = Application.StartupPath
                'AppPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)

                'SQLCon = New SqlClient.SqlConnection(GetConString())

                'con = New SqlConnection(GetConString(""))

                'con = New SqlConnection(cs)
                'con.Open()
                'Dim ct As String = "select RTRIM(ActivationID) from Activation where HardwareID=@d1"
                'cmd = New SqlCommand(ct)
                'cmd.Connection = con
                'cmd.Parameters.AddWithValue("@d1", Encrypt(txtHardwareID.Text.Trim))
                'rdr = cmd.ExecuteReader()
                'If rdr.Read() Then
                '    txtActivationID.Text = Decrypt(rdr.GetValue(0))
                'End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error!")
            End
        End Try
    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click

    End Sub
End Class