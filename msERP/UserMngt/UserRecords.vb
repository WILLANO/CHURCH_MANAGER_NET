Public Class UserRecords

    Dim _myID As Integer
    Public Property myID As Integer
        Get
            Return _myID
        End Get
        Set(ByVal value As Integer)
            _myID = value
        End Set
    End Property

    Private Sub Company_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.UserRecordsTableAdapter.Fill(Me.myDataSet.UserRecords)

        Call ResetCheckBoxes(False) 'false picks users' settings; true picks defaults
        Call AddHandlers()

    End Sub

    Private Sub AddHandlers()

        AddHandler Add_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Add_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Add_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Add_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler Edit_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Edit_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Edit_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Edit_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler View_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler View_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler View_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler View_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler Delete_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Delete_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Delete_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Delete_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler Activate_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Activate_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Activate_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Activate_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler Print_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Print_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Print_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Print_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler Email_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Email_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Email_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Email_Anon.CheckedChanged, AddressOf CheckBoxHandler

        'AddHandler Import_Adm.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler Import_Sup.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler Import_User.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler Import_Anon.CheckedChanged, AddressOf CheckBoxHandler

        'AddHandler CoReports_Adm.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler CoReports_Sup.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler CoReports_User.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler CoReports_Anon.CheckedChanged, AddressOf CheckBoxHandler

    End Sub

    Private Sub CheckBoxHandler(ByVal ctrl As Object, ByVal e As System.EventArgs)

        Dim cName As String = ctrl.Name

        If ctrl.Checked = False Then 'check that the row still has at least one checked

            Dim count As Integer = 0 'should count the no of checkboxes in the row
            For Each c As CheckBox In Me.TableLayoutPanel.Controls 'this procedure is valid for checkboxes only
                If c.Top = ctrl.Top Then 'the Anchor value of the checkboxes is the same; so top must be same
                    Dim co As String = c.Name
                    If c.Checked = False Then
                        count += 1
                    End If
                    If c.Top > ctrl.Top Then Exit For
                End If
            Next
            If count = 4 Then 'do not make the change
                ctrl.Checked = True
                MsgBox("At least one user group should have a right in the option" & vbCr & vbCr & _
                "Please select check one in the current row", MsgBoxStyle.Exclamation, "Clear rights!")
                Exit Sub 'to avoid making the change
            End If

            'otherwise record the change that will update the database

        End If

    End Sub

    Private Sub ResetCheckBoxes(ByVal Defaults As Boolean)

        'Reset the CheckBoxes to the database values
        Dim myVal As Integer = 0
        Dim myRow As mainDataSet.UserRecordsRow
        For Each myRow In Me.myDataSet.UserRecords

            If Defaults Then
                If myRow.SetBy = "Defaults" Then

                    myVal = myRow.RoleID
                    Select Case myVal
                        Case 1 'Admin

                            Me.Add_Adm.Checked = myRow.Add_
                            Me.Delete_Adm.Checked = myRow.Delete_
                            Me.Edit_Adm.Checked = myRow.Edit_
                            Me.View_Adm.Checked = myRow.View_
                            Me.Activate_Adm.Checked = myRow.Activate_
                            Me.Print_Adm.Checked = myRow.Print_
                            Me.Email_Adm.Checked = myRow.Email_
                            'Me.Import_Adm.Checked = myRow.Import_
                            'Me.CoReports_Adm.Checked = myRow.CoReports_

                        Case 2 'Super User

                            Me.Add_Sup.Checked = myRow.Add_
                            Me.Delete_Sup.Checked = myRow.Delete_
                            Me.Edit_Sup.Checked = myRow.Edit_
                            Me.View_Sup.Checked = myRow.View_
                            Me.Activate_Sup.Checked = myRow.Activate_
                            Me.Print_Sup.Checked = myRow.Print_
                            Me.Email_Sup.Checked = myRow.Email_
                            'Me.Import_Sup.Checked = myRow.Import_
                            'Me.CoReports_Sup.Checked = myRow.CoReports_

                        Case 3 'User

                            Me.Add_User.Checked = myRow.Add_
                            Me.Delete_User.Checked = myRow.Delete_
                            Me.Edit_User.Checked = myRow.Edit_
                            Me.View_User.Checked = myRow.View_
                            Me.Activate_User.Checked = myRow.Activate_
                            Me.Print_User.Checked = myRow.Print_
                            Me.Email_User.Checked = myRow.Email_
                            'Me.Import_User.Checked = myRow.Import_
                            'Me.CoReports_User.Checked = myRow.CoReports_

                        Case 4 'Anonymous

                            Me.Add_Anon.Checked = myRow.Add_
                            Me.Delete_Anon.Checked = myRow.Delete_
                            Me.Edit_Anon.Checked = myRow.Edit_
                            Me.View_Anon.Checked = myRow.View_
                            Me.Activate_Anon.Checked = myRow.Activate_
                            Me.Print_Anon.Checked = myRow.Print_
                            Me.Email_Anon.Checked = myRow.Email_
                            'Me.Import_Anon.Checked = myRow.Import_
                            'Me.CoReports_Anon.Checked = myRow.CoReports_

                    End Select

                End If

            Else 'myRow.SetBy = "User" 'load defaults

                If myRow.SetBy = "User" Then

                    myVal = myRow.RoleID
                    Select Case myVal
                        Case 1 'Admin

                            Me.Add_Adm.Checked = myRow.Add_
                            Me.Delete_Adm.Checked = myRow.Delete_
                            Me.Edit_Adm.Checked = myRow.Edit_
                            Me.View_Adm.Checked = myRow.View_
                            Me.Activate_Adm.Checked = myRow.Activate_
                            Me.Print_Adm.Checked = myRow.Print_
                            Me.Email_Adm.Checked = myRow.Email_
                            'Me.Import_Adm.Checked = myRow.Import_
                            'Me.CoReports_Adm.Checked = myRow.CoReports_

                        Case 2 'Super User

                            Me.Add_Sup.Checked = myRow.Add_
                            Me.Delete_Sup.Checked = myRow.Delete_
                            Me.Edit_Sup.Checked = myRow.Edit_
                            Me.View_Sup.Checked = myRow.View_
                            Me.Activate_Sup.Checked = myRow.Activate_
                            Me.Print_Sup.Checked = myRow.Print_
                            Me.Email_Sup.Checked = myRow.Email_
                            'Me.Import_Sup.Checked = myRow.Import_
                            'Me.CoReports_Sup.Checked = myRow.CoReports_

                        Case 3 'User

                            Me.Add_User.Checked = myRow.Add_
                            Me.Delete_User.Checked = myRow.Delete_
                            Me.Edit_User.Checked = myRow.Edit_
                            Me.View_User.Checked = myRow.View_
                            Me.Activate_User.Checked = myRow.Activate_
                            Me.Print_User.Checked = myRow.Print_
                            Me.Email_User.Checked = myRow.Email_
                            'Me.Import_User.Checked = myRow.Import_
                            'Me.CoReports_User.Checked = myRow.CoReports_

                        Case 4 'Anonymous

                            Me.Add_Anon.Checked = myRow.Add_
                            Me.Delete_Anon.Checked = myRow.Delete_
                            Me.Edit_Anon.Checked = myRow.Edit_
                            Me.View_Anon.Checked = myRow.View_
                            Me.Activate_Anon.Checked = myRow.Activate_
                            Me.Print_Anon.Checked = myRow.Print_
                            Me.Email_Anon.Checked = myRow.Email_
                            'Me.Import_Anon.Checked = myRow.Import_
                            'Me.CoReports_Anon.Checked = myRow.CoReports_

                    End Select

                End If

            End If

        Next

    End Sub

    Private Sub DefaultsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DefaultsButton.Click

        Call ResetCheckBoxes(True) 'false picks users' settings; true picks defaults

    End Sub

    Private Sub ResetButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ResetButton.Click

        Call ResetCheckBoxes(False) 'false picks users' settings; true picks defaults

    End Sub

    Private Sub ClearAllButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        For Each c As CheckBox In Me.TableLayoutPanel.Controls 'this procedure is valid for checkboxes only

            c.Checked = False

        Next

    End Sub

    Private Sub TickAllButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        For Each c As CheckBox In Me.TableLayoutPanel.Controls 'this procedure is valid for checkboxes only

            c.Checked = True

        Next

    End Sub

    ''' <summary>
    ''' Saves the changes made when the Control is sent to invisible
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks>Only the values for user are set; default variables are not changed</remarks>
    Private Sub Company_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.VisibleChanged

        'Reset the CheckBoxes to the database values
        Dim myVal As Integer = 0
        Dim myRow As mainDataSet.UserRecordsRow
        Dim id As Integer = 5
        For id = 5 To 8 'update only user set variables; not defaults

            myRow = myDataSet.UserRecords.FindByFormFunctionID(id)

            With myRow
                .BeginEdit()

                myVal = myRow.RoleID
                Select Case myVal

                    Case 1 'Admin

                        myRow.Add_ = Me.Add_Adm.Checked
                        myRow.Delete_ = Me.Delete_Adm.Checked
                        myRow.Edit_ = Me.Edit_Adm.Checked
                        myRow.View_ = Me.View_Adm.Checked
                        myRow.Activate_ = Me.Activate_Adm.Checked
                        myRow.Print_ = Me.Print_Adm.Checked
                        myRow.Email_ = Me.Email_Adm.Checked
                        'myRow.Import_ = Me.Import_Adm.Checked
                        'myRow.CoReports_ = Me.CoReports_Adm.Checked

                    Case 2 'Super User

                        myRow.Add_ = Me.Add_Sup.Checked
                        myRow.Delete_ = Me.Delete_Sup.Checked
                        myRow.Edit_ = Me.Edit_Sup.Checked
                        myRow.View_ = Me.View_Sup.Checked
                        myRow.Activate_ = Me.Activate_Sup.Checked
                        myRow.Print_ = Me.Print_Sup.Checked
                        myRow.Email_ = Me.Email_Sup.Checked
                        'myRow.Import_ = Me.Import_Sup.Checked
                        'myRow.CoReports_ = Me.CoReports_Sup.Checked

                    Case 3 'User

                        myRow.Add_ = Me.Add_User.Checked
                        myRow.Delete_ = Me.Delete_User.Checked
                        myRow.Edit_ = Me.Edit_User.Checked
                        myRow.View_ = Me.View_User.Checked
                        myRow.Activate_ = Me.Activate_User.Checked
                        myRow.Print_ = Me.Print_User.Checked
                        myRow.Email_ = Me.Email_User.Checked
                        'myRow.Import_ = Me.Import_User.Checked
                        'myRow.CoReports_ = Me.CoReports_User.Checked

                    Case 4 'Anonymous

                        myRow.Add_ = Me.Add_Anon.Checked
                        myRow.Delete_ = Me.Delete_Anon.Checked
                        myRow.Edit_ = Me.Edit_Anon.Checked
                        myRow.View_ = Me.View_Anon.Checked
                        myRow.Activate_ = Me.Activate_Anon.Checked
                        myRow.Print_ = Me.Print_Anon.Checked
                        myRow.Email_ = Me.Email_Anon.Checked
                        'myRow.Import_ = Me.Import_Anon.Checked
                        'myRow.CoReports_ = Me.CoReports_Anon.Checked

                End Select

                .EndEdit()

            End With

            Try
                Dim rowsAffected As Integer = 0
                rowsAffected = Me.UserRecordsTableAdapter.Update(Me.myDataSet.UserRecords)
                If rowsAffected > 0 Then
                    ' mainMDI.MainStatusLabel.Text = "Edit record operation successful."
                Else
                    '  mainMDI.MainStatusLabel.Text = "Problem updating Record."
                End If
            Catch ex As Exception
                MessageBox.Show("Problem updating Company Info: " & ex.Message)
            End Try

        Next

    End Sub

End Class
