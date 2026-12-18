Public Class UserBanking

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

        Me.UserBankingTableAdapter.Fill(Me.myDataSet.UserBanking)

        Call ResetCheckBoxes(False) 'false picks users' settings; true picks defaults
        Call AddHandlers()

    End Sub

    Private Sub AddHandlers()

        AddHandler WriteCheque_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler WriteCheque_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler WriteCheque_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler WriteCheque_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler BankTransfer_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler BankTransfer_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler BankTransfer_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler BankTransfer_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler BankReconciliation_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler BankReconciliation_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler BankReconciliation_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler BankReconciliation_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler BankStatement_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler BankStatement_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler BankStatement_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler BankStatement_Anon.CheckedChanged, AddressOf CheckBoxHandler

        'AddHandler Rates_Adm.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler Rates_Sup.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler Rates_User.CheckedChanged, AddressOf CheckBoxHandler
        'AddHandler Rates_Anon.CheckedChanged, AddressOf CheckBoxHandler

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
        Dim myRow As mainDataSet.UserBankingRow
        For Each myRow In Me.myDataSet.UserBanking

            If Defaults Then
                If myRow.SetBy = "Defaults" Then

                    myVal = myRow.RoleID
                    Select Case myVal
                        Case 1 'Admin

                            Me.WriteCheque_Adm.Checked = myRow.WriteCheque_
                            Me.BankStatement_Adm.Checked = myRow.BankStatement_
                            Me.BankTransfer_Adm.Checked = myRow.BankTransfer_
                            Me.BankReconciliation_Adm.Checked = myRow.BankReconciliation_
                            'Me.Rates_Adm.Checked = myRow.Rates_
                            'Me.Update_Adm.Checked = myRow.Update_
                            'Me.BackUp_Adm.Checked = myRow.BackUp_
                            'Me.Import_Adm.Checked = myRow.Import_
                            'Me.CoReports_Adm.Checked = myRow.CoReports_

                        Case 2 'Super User

                            Me.WriteCheque_Sup.Checked = myRow.WriteCheque_
                            Me.BankStatement_Sup.Checked = myRow.BankStatement_
                            Me.BankTransfer_Sup.Checked = myRow.BankTransfer_
                            Me.BankReconciliation_Sup.Checked = myRow.BankReconciliation_
                            'Me.Rates_Sup.Checked = myRow.Rates_
                            'Me.Update_Sup.Checked = myRow.Update_
                            'Me.BackUp_Sup.Checked = myRow.BackUp_
                            'Me.Import_Sup.Checked = myRow.Import_
                            'Me.CoReports_Sup.Checked = myRow.CoReports_

                        Case 3 'User

                            Me.WriteCheque_User.Checked = myRow.WriteCheque_
                            Me.BankStatement_User.Checked = myRow.BankStatement_
                            Me.BankTransfer_User.Checked = myRow.BankTransfer_
                            Me.BankReconciliation_User.Checked = myRow.BankReconciliation_
                            'Me.Rates_User.Checked = myRow.Rates_
                            'Me.Update_User.Checked = myRow.Update_
                            'Me.BackUp_User.Checked = myRow.BackUp_
                            'Me.Import_User.Checked = myRow.Import_
                            'Me.CoReports_User.Checked = myRow.CoReports_

                        Case 4 'Anonymous

                            Me.WriteCheque_Anon.Checked = myRow.WriteCheque_
                            Me.BankStatement_Anon.Checked = myRow.BankStatement_
                            Me.BankTransfer_Anon.Checked = myRow.BankTransfer_
                            Me.BankReconciliation_Anon.Checked = myRow.BankReconciliation_
                            'Me.Rates_Anon.Checked = myRow.Rates_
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

                            Me.WriteCheque_Adm.Checked = myRow.WriteCheque_
                            Me.BankStatement_Adm.Checked = myRow.BankStatement_
                            Me.BankTransfer_Adm.Checked = myRow.BankTransfer_
                            Me.BankReconciliation_Adm.Checked = myRow.BankReconciliation_
                            'Me.Rates_Adm.Checked = myRow.Rates_
                            'Me.Update_Adm.Checked = myRow.Update_
                            'Me.BackUp_Adm.Checked = myRow.BackUp_
                            'Me.Import_Adm.Checked = myRow.Import_
                            'Me.CoReports_Adm.Checked = myRow.CoReports_

                        Case 2 'Super User

                            Me.WriteCheque_Sup.Checked = myRow.WriteCheque_
                            Me.BankStatement_Sup.Checked = myRow.BankStatement_
                            Me.BankTransfer_Sup.Checked = myRow.BankTransfer_
                            Me.BankReconciliation_Sup.Checked = myRow.BankReconciliation_
                            'Me.Rates_Sup.Checked = myRow.Rates_
                            'Me.Update_Sup.Checked = myRow.Update_
                            'Me.BackUp_Sup.Checked = myRow.BackUp_
                            'Me.Import_Sup.Checked = myRow.Import_
                            'Me.CoReports_Sup.Checked = myRow.CoReports_

                        Case 3 'User

                            Me.WriteCheque_User.Checked = myRow.WriteCheque_
                            Me.BankStatement_User.Checked = myRow.BankStatement_
                            Me.BankTransfer_User.Checked = myRow.BankTransfer_
                            Me.BankReconciliation_User.Checked = myRow.BankReconciliation_
                            'Me.Rates_User.Checked = myRow.Rates_
                            'Me.Update_User.Checked = myRow.Update_
                            'Me.BackUp_User.Checked = myRow.BackUp_
                            'Me.Import_User.Checked = myRow.Import_
                            'Me.CoReports_User.Checked = myRow.CoReports_

                        Case 4 'Anonymous

                            Me.WriteCheque_Anon.Checked = myRow.WriteCheque_
                            Me.BankStatement_Anon.Checked = myRow.BankStatement_
                            Me.BankTransfer_Anon.Checked = myRow.BankTransfer_
                            Me.BankReconciliation_Anon.Checked = myRow.BankReconciliation_
                            'Me.Rates_Anon.Checked = myRow.Rates_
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
        Dim myRow As mainDataSet.UserBankingRow
        Dim id As Integer = 5
        For id = 5 To 8 'update only user set variables; not defaults

            myRow = myDataSet.UserBanking.FindByBankingID(id)

            With myRow
                .BeginEdit()

                myVal = myRow.RoleID
                Select Case myVal

                    Case 1 'Admin

                        myRow.WriteCheque_ = Me.WriteCheque_Adm.Checked
                        myRow.BankStatement_ = Me.BankStatement_Adm.Checked
                        myRow.BankTransfer_ = Me.BankTransfer_Adm.Checked
                        myRow.BankReconciliation_ = Me.BankReconciliation_Adm.Checked
                        'myRow.Rates_ = Me.Rates_Adm.Checked
                        'myRow.Update_ = Me.Update_Adm.Checked
                        'myRow.BackUp_ = Me.BackUp_Adm.Checked
                        'myRow.Import_ = Me.Import_Adm.Checked
                        'myRow.CoReports_ = Me.CoReports_Adm.Checked

                    Case 2 'Super User

                        myRow.WriteCheque_ = Me.WriteCheque_Sup.Checked
                        myRow.BankStatement_ = Me.BankStatement_Sup.Checked
                        myRow.BankTransfer_ = Me.BankTransfer_Sup.Checked
                        myRow.BankReconciliation_ = Me.BankReconciliation_Sup.Checked
                        'myRow.Rates_ = Me.Rates_Sup.Checked
                        'myRow.Update_ = Me.Update_Sup.Checked
                        'myRow.BackUp_ = Me.BackUp_Sup.Checked
                        'myRow.Import_ = Me.Import_Sup.Checked
                        'myRow.CoReports_ = Me.CoReports_Sup.Checked

                    Case 3 'User

                        myRow.WriteCheque_ = Me.WriteCheque_User.Checked
                        myRow.BankStatement_ = Me.BankStatement_User.Checked
                        myRow.BankTransfer_ = Me.BankTransfer_User.Checked
                        myRow.BankReconciliation_ = Me.BankReconciliation_User.Checked
                        'myRow.Rates_ = Me.Rates_User.Checked
                        'myRow.Update_ = Me.Update_User.Checked
                        'myRow.BackUp_ = Me.BackUp_User.Checked
                        'myRow.Import_ = Me.Import_User.Checked
                        'myRow.CoReports_ = Me.CoReports_User.Checked

                    Case 4 'Anonymous

                        myRow.WriteCheque_ = Me.WriteCheque_Anon.Checked
                        myRow.BankStatement_ = Me.BankStatement_Anon.Checked
                        myRow.BankTransfer_ = Me.BankTransfer_Anon.Checked
                        myRow.BankReconciliation_ = Me.BankReconciliation_Anon.Checked
                        'myRow.Rates_ = Me.Rates_Anon.Checked
                        'myRow.Update_ = Me.Update_Anon.Checked
                        'myRow.BackUp_ = Me.BackUp_Anon.Checked
                        'myRow.Import_ = Me.Import_Anon.Checked
                        'myRow.CoReports_ = Me.CoReports_Anon.Checked

                End Select

                .EndEdit()

            End With

            Try
                Dim rowsAffected As Integer = 0
                rowsAffected = Me.UserBankingTableAdapter.Update(Me.myDataSet.UserBanking)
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

    Private Sub ModulesGroupBox_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ModulesGroupBox.Enter

    End Sub

End Class
