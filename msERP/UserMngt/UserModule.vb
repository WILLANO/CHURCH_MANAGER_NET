Public Class UserModules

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

        Me.UserModulesTableAdapter.Fill(Me.myDataSet.UserModules)

        Call ResetCheckBoxes(False) 'false picks users' settings; true picks defaults
        Call AddHandlers()

    End Sub

    Private Sub AddHandlers()

        AddHandler Landlord_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Landlord_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Landlord_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Landlord_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler Property_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Property_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Property_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Property_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler Unit_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Unit_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Unit_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Unit_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler Tenant_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Tenant_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Tenant_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Tenant_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler Supplier_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Supplier_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Supplier_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Supplier_Anon.CheckedChanged, AddressOf CheckBoxHandler

        'AddHandler Update_Adm.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler Update_Sup.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler Update_User.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler Update_Anon.CheckedChanged, AddressOf CheckBoxHandler

        'AddHandler BackUp_Adm.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler BackUp_Sup.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler BackUp_User.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler BackUp_Anon.CheckedChanged, AddressOf CheckBoxHandler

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
        Dim myRow As mainDataSet.UserModulesRow
        For Each myRow In Me.myDataSet.UserModules

            If Defaults Then
                If myRow.SetBy = "Defaults" Then

                    myVal = myRow.RoleID
                    Select Case myVal
                        Case 1 'Admin

                            Me.Landlord_Adm.Checked = myRow.Landlord_
                            Me.Tenant_Adm.Checked = myRow.Tenant_
                            Me.Property_Adm.Checked = myRow.Property_
                            Me.Unit_Adm.Checked = myRow.Unit_
                            Me.Supplier_Adm.Checked = myRow.Supplier_
                            'Me.Update_Adm.Checked = myRow.Update_
                            'Me.BackUp_Adm.Checked = myRow.BackUp_
                            'Me.Import_Adm.Checked = myRow.Import_
                            'Me.CoReports_Adm.Checked = myRow.CoReports_

                        Case 2 'Super User

                            Me.Landlord_Sup.Checked = myRow.Landlord_
                            Me.Tenant_Sup.Checked = myRow.Tenant_
                            Me.Property_Sup.Checked = myRow.Property_
                            Me.Unit_Sup.Checked = myRow.Unit_
                            Me.Supplier_Sup.Checked = myRow.Supplier_
                            'Me.Update_Sup.Checked = myRow.Update_
                            'Me.BackUp_Sup.Checked = myRow.BackUp_
                            'Me.Import_Sup.Checked = myRow.Import_
                            'Me.CoReports_Sup.Checked = myRow.CoReports_

                        Case 3 'User

                            Me.Landlord_User.Checked = myRow.Landlord_
                            Me.Tenant_User.Checked = myRow.Tenant_
                            Me.Property_User.Checked = myRow.Property_
                            Me.Unit_User.Checked = myRow.Unit_
                            Me.Supplier_User.Checked = myRow.Supplier_
                            'Me.Update_User.Checked = myRow.Update_
                            'Me.BackUp_User.Checked = myRow.BackUp_
                            'Me.Import_User.Checked = myRow.Import_
                            'Me.CoReports_User.Checked = myRow.CoReports_

                        Case 4 'Anonymous

                            Me.Landlord_Anon.Checked = myRow.Landlord_
                            Me.Tenant_Anon.Checked = myRow.Tenant_
                            Me.Property_Anon.Checked = myRow.Property_
                            Me.Unit_Anon.Checked = myRow.Unit_
                            Me.Supplier_Anon.Checked = myRow.Supplier_
                            'Me.Update_Anon.Checked = myRow.Update_
                            'Me.BackUp_Anon.Checked = myRow.BackUp_
                            'Me.Import_Anon.Checked = myRow.Import_
                            'Me.CoReports_Anon.Checked = myRow.CoReports_

                    End Select

                End If

            Else 'myRow.SetBy = "User" 'load defaults

                If myRow.SetBy = "User" Then

                    myVal = myRow.RoleID
                    Select Case myVal
                        Case 1 'Admin

                            Me.Landlord_Adm.Checked = myRow.Landlord_
                            Me.Tenant_Adm.Checked = myRow.Tenant_
                            Me.Property_Adm.Checked = myRow.Property_
                            Me.Unit_Adm.Checked = myRow.Unit_
                            Me.Supplier_Adm.Checked = myRow.Supplier_
                            'Me.Update_Adm.Checked = myRow.Update_
                            'Me.BackUp_Adm.Checked = myRow.BackUp_
                            'Me.Import_Adm.Checked = myRow.Import_
                            'Me.CoReports_Adm.Checked = myRow.CoReports_

                        Case 2 'Super User

                            Me.Landlord_Sup.Checked = myRow.Landlord_
                            Me.Tenant_Sup.Checked = myRow.Tenant_
                            Me.Property_Sup.Checked = myRow.Property_
                            Me.Unit_Sup.Checked = myRow.Unit_
                            Me.Supplier_Sup.Checked = myRow.Supplier_
                            'Me.Update_Sup.Checked = myRow.Update_
                            'Me.BackUp_Sup.Checked = myRow.BackUp_
                            'Me.Import_Sup.Checked = myRow.Import_
                            'Me.CoReports_Sup.Checked = myRow.CoReports_

                        Case 3 'User

                            Me.Landlord_User.Checked = myRow.Landlord_
                            Me.Tenant_User.Checked = myRow.Tenant_
                            Me.Property_User.Checked = myRow.Property_
                            Me.Unit_User.Checked = myRow.Unit_
                            Me.Supplier_User.Checked = myRow.Supplier_
                            'Me.Update_User.Checked = myRow.Update_
                            'Me.BackUp_User.Checked = myRow.BackUp_
                            'Me.Import_User.Checked = myRow.Import_
                            'Me.CoReports_User.Checked = myRow.CoReports_

                        Case 4 'Anonymous

                            Me.Landlord_Anon.Checked = myRow.Landlord_
                            Me.Tenant_Anon.Checked = myRow.Tenant_
                            Me.Property_Anon.Checked = myRow.Property_
                            Me.Unit_Anon.Checked = myRow.Unit_
                            Me.Supplier_Anon.Checked = myRow.Supplier_
                            'Me.Update_Anon.Checked = myRow.Update_
                            'Me.BackUp_Anon.Checked = myRow.BackUp_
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
        Dim myRow As mainDataSet.UserModulesRow
        Dim id As Integer = 5
        For id = 5 To 8 'update only user set variables; not defaults

            myRow = myDataSet.UserModules.FindByModuleID(id)

            With myRow
                .BeginEdit()

                myVal = myRow.RoleID
                Select Case myVal

                    Case 1 'Admin

                        myRow.Landlord_ = Me.Landlord_Adm.Checked
                        myRow.Tenant_ = Me.Tenant_Adm.Checked
                        myRow.Property_ = Me.Property_Adm.Checked
                        myRow.Unit_ = Me.Unit_Adm.Checked
                        myRow.Supplier_ = Me.Supplier_Adm.Checked
                        'myRow.Update_ = Me.Update_Adm.Checked
                        'myRow.BackUp_ = Me.BackUp_Adm.Checked
                        'myRow.Import_ = Me.Import_Adm.Checked
                        'myRow.CoReports_ = Me.CoReports_Adm.Checked

                    Case 2 'Super User

                        myRow.Landlord_ = Me.Landlord_Sup.Checked
                        myRow.Tenant_ = Me.Tenant_Sup.Checked
                        myRow.Property_ = Me.Property_Sup.Checked
                        myRow.Unit_ = Me.Unit_Sup.Checked
                        myRow.Supplier_ = Me.Supplier_Sup.Checked
                        'myRow.Update_ = Me.Update_Sup.Checked
                        'myRow.BackUp_ = Me.BackUp_Sup.Checked
                        'myRow.Import_ = Me.Import_Sup.Checked
                        'myRow.CoReports_ = Me.CoReports_Sup.Checked

                    Case 3 'User

                        myRow.Landlord_ = Me.Landlord_User.Checked
                        myRow.Tenant_ = Me.Tenant_User.Checked
                        myRow.Property_ = Me.Property_User.Checked
                        myRow.Unit_ = Me.Unit_User.Checked
                        myRow.Supplier_ = Me.Supplier_User.Checked
                        'myRow.Update_ = Me.Update_User.Checked
                        'myRow.BackUp_ = Me.BackUp_User.Checked
                        'myRow.Import_ = Me.Import_User.Checked
                        'myRow.CoReports_ = Me.CoReports_User.Checked

                    Case 4 'Anonymous

                        myRow.Landlord_ = Me.Landlord_Anon.Checked
                        myRow.Tenant_ = Me.Tenant_Anon.Checked
                        myRow.Property_ = Me.Property_Anon.Checked
                        myRow.Unit_ = Me.Unit_Anon.Checked
                        myRow.Supplier_ = Me.Supplier_Anon.Checked
                        'myRow.Update_ = Me.Update_Anon.Checked
                        'myRow.BackUp_ = Me.BackUp_Anon.Checked
                        'myRow.Import_ = Me.Import_Anon.Checked
                        'myRow.CoReports_ = Me.CoReports_Anon.Checked

                End Select

                .EndEdit()

            End With

            Try
                Dim rowsAffected As Integer = 0
                rowsAffected = Me.UserModulesTableAdapter.Update(Me.myDataSet.UserModules)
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
