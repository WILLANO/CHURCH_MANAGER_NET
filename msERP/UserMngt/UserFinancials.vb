Public Class UserFinancials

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

        Me.UserFinancialsTableAdapter.Fill(Me.myDataSet.UserFinancials)

        Call ResetCheckBoxes(False) 'false picks users' settings; true picks defaults
        Call AddHandlers()

    End Sub

    Private Sub AddHandlers()

        AddHandler Quote_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Quote_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Quote_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Quote_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler Invoice_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Invoice_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Invoice_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Invoice_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler ReceivePymt_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler ReceivePymt_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler ReceivePymt_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler ReceivePymt_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler CreditNote_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler CreditNote_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler CreditNote_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler CreditNote_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler Bill_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Bill_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Bill_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler Bill_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler PayBill_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler PayBill_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler PayBill_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler PayBill_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler ReceiveCash_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler ReceiveCash_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler ReceiveCash_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler ReceiveCash_Anon.CheckedChanged, AddressOf CheckBoxHandler

        AddHandler PayCash_Adm.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler PayCash_Sup.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler PayCash_User.CheckedChanged, AddressOf CheckBoxHandler
        AddHandler PayCash_Anon.CheckedChanged, AddressOf CheckBoxHandler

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
        Dim myRow As mainDataSet.UserFinancialsRow
        For Each myRow In Me.myDataSet.UserFinancials

            If Defaults Then
                If myRow.SetBy = "Defaults" Then

                    myVal = myRow.RoleID
                    Select Case myVal
                        Case 1 'Admin

                            Me.Quote_Adm.Checked = myRow.Quote_
                            Me.CreditNote_Adm.Checked = myRow.CreditNote_
                            Me.Invoice_Adm.Checked = myRow.Invoice_
                            Me.ReceivePymt_Adm.Checked = myRow.ReceivePymt_
                            Me.Bill_Adm.Checked = myRow.Bill_
                            Me.PayBill_Adm.Checked = myRow.PayBill_
                            Me.ReceiveCash_Adm.Checked = myRow.ReceiveCash_
                            Me.PayCash_Adm.Checked = myRow.PayCash_
                            'Me.CoReports_Adm.Checked = myRow.CoReports_

                        Case 2 'Super User

                            Me.Quote_Sup.Checked = myRow.Quote_
                            Me.CreditNote_Sup.Checked = myRow.CreditNote_
                            Me.Invoice_Sup.Checked = myRow.Invoice_
                            Me.ReceivePymt_Sup.Checked = myRow.ReceivePymt_
                            Me.Bill_Sup.Checked = myRow.Bill_
                            Me.PayBill_Sup.Checked = myRow.PayBill_
                            Me.ReceiveCash_Sup.Checked = myRow.ReceiveCash_
                            Me.PayCash_Sup.Checked = myRow.PayCash_
                            ' Me.CoReports_Sup.Checked = myRow.CoReports_

                        Case 3 'User

                            Me.Quote_User.Checked = myRow.Quote_
                            Me.CreditNote_User.Checked = myRow.CreditNote_
                            Me.Invoice_User.Checked = myRow.Invoice_
                            Me.ReceivePymt_User.Checked = myRow.ReceivePymt_
                            Me.Bill_User.Checked = myRow.Bill_
                            Me.PayBill_User.Checked = myRow.PayBill_
                            Me.ReceiveCash_User.Checked = myRow.ReceiveCash_
                            Me.PayCash_User.Checked = myRow.PayCash_
                            ' Me.CoReports_User.Checked = myRow.CoReports_

                        Case 4 'Anonymous

                            Me.Quote_Anon.Checked = myRow.Quote_
                            Me.CreditNote_Anon.Checked = myRow.CreditNote_
                            Me.Invoice_Anon.Checked = myRow.Invoice_
                            Me.ReceivePymt_Anon.Checked = myRow.ReceivePymt_
                            Me.Bill_Anon.Checked = myRow.Bill_
                            Me.PayBill_Anon.Checked = myRow.PayBill_
                            Me.ReceiveCash_Anon.Checked = myRow.ReceiveCash_
                            Me.PayCash_Anon.Checked = myRow.PayCash_
                            '  Me.CoReports_Anon.Checked = myRow.CoReports_

                    End Select

                End If

            Else 'myRow.SetBy = "User" 'load defaults

                If myRow.SetBy = "User" Then

                    myVal = myRow.RoleID
                    Select Case myVal
                        Case 1 'Admin

                            Me.Quote_Adm.Checked = myRow.Quote_
                            Me.CreditNote_Adm.Checked = myRow.CreditNote_
                            Me.Invoice_Adm.Checked = myRow.Invoice_
                            Me.ReceivePymt_Adm.Checked = myRow.ReceivePymt_
                            Me.Bill_Adm.Checked = myRow.Bill_
                            Me.PayBill_Adm.Checked = myRow.PayBill_
                            Me.ReceiveCash_Adm.Checked = myRow.ReceiveCash_
                            Me.PayCash_Adm.Checked = myRow.PayCash_
                            'Me.CoReports_Adm.Checked = myRow.CoReports_

                        Case 2 'Super User

                            Me.Quote_Sup.Checked = myRow.Quote_
                            Me.CreditNote_Sup.Checked = myRow.CreditNote_
                            Me.Invoice_Sup.Checked = myRow.Invoice_
                            Me.ReceivePymt_Sup.Checked = myRow.ReceivePymt_
                            Me.Bill_Sup.Checked = myRow.Bill_
                            Me.PayBill_Sup.Checked = myRow.PayBill_
                            Me.ReceiveCash_Sup.Checked = myRow.ReceiveCash_
                            Me.PayCash_Sup.Checked = myRow.PayCash_
                            ' Me.CoReports_Sup.Checked = myRow.CoReports_

                        Case 3 'User

                            Me.Quote_User.Checked = myRow.Quote_
                            Me.CreditNote_User.Checked = myRow.CreditNote_
                            Me.Invoice_User.Checked = myRow.Invoice_
                            Me.ReceivePymt_User.Checked = myRow.ReceivePymt_
                            Me.Bill_User.Checked = myRow.Bill_
                            Me.PayBill_User.Checked = myRow.PayBill_
                            Me.ReceiveCash_User.Checked = myRow.ReceiveCash_
                            Me.PayCash_User.Checked = myRow.PayCash_
                            ' Me.CoReports_User.Checked = myRow.CoReports_

                        Case 4 'Anonymous

                            Me.Quote_Anon.Checked = myRow.Quote_
                            Me.CreditNote_Anon.Checked = myRow.CreditNote_
                            Me.Invoice_Anon.Checked = myRow.Invoice_
                            Me.ReceivePymt_Anon.Checked = myRow.ReceivePymt_
                            Me.Bill_Anon.Checked = myRow.Bill_
                            Me.PayBill_Anon.Checked = myRow.PayBill_
                            Me.ReceiveCash_Anon.Checked = myRow.ReceiveCash_
                            Me.PayCash_Anon.Checked = myRow.PayCash_
                            ' Me.CoReports_Anon.Checked = myRow.CoReports_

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
        Dim myRow As mainDataSet.UserFinancialsRow
        Dim id As Integer = 5
        For id = 5 To 8 'update only user set variables; not defaults

            myRow = myDataSet.UserFinancials.FindByFinancialsID(id)

            With myRow
                .BeginEdit()

                myVal = myRow.RoleID
                Select Case myVal

                    Case 1 'Admin

                        myRow.Quote_ = Me.Quote_Adm.Checked
                        myRow.CreditNote_ = Me.CreditNote_Adm.Checked
                        myRow.Invoice_ = Me.Invoice_Adm.Checked
                        myRow.ReceivePymt_ = Me.ReceivePymt_Adm.Checked
                        myRow.Bill_ = Me.Bill_Adm.Checked
                        myRow.PayBill_ = Me.PayBill_Adm.Checked
                        myRow.ReceiveCash_ = Me.ReceiveCash_Adm.Checked
                        myRow.PayCash_ = Me.PayCash_Adm.Checked
                        ' myRow.CoReports_ = Me.CoReports_Adm.Checked

                    Case 2 'Super User

                        myRow.Quote_ = Me.Quote_Sup.Checked
                        myRow.CreditNote_ = Me.CreditNote_Sup.Checked
                        myRow.Invoice_ = Me.Invoice_Sup.Checked
                        myRow.ReceivePymt_ = Me.ReceivePymt_Sup.Checked
                        myRow.Bill_ = Me.Bill_Sup.Checked
                        myRow.PayBill_ = Me.PayBill_Sup.Checked
                        myRow.ReceiveCash_ = Me.ReceiveCash_Sup.Checked
                        myRow.PayCash_ = Me.PayCash_Sup.Checked
                        '  myRow.CoReports_ = Me.CoReports_Sup.Checked

                    Case 3 'User

                        myRow.Quote_ = Me.Quote_User.Checked
                        myRow.CreditNote_ = Me.CreditNote_User.Checked
                        myRow.Invoice_ = Me.Invoice_User.Checked
                        myRow.ReceivePymt_ = Me.ReceivePymt_User.Checked
                        myRow.Bill_ = Me.Bill_User.Checked
                        myRow.PayBill_ = Me.PayBill_User.Checked
                        myRow.ReceiveCash_ = Me.ReceiveCash_User.Checked
                        myRow.PayCash_ = Me.PayCash_User.Checked
                        ' myRow.CoReports_ = Me.CoReports_User.Checked

                    Case 4 'Anonymous

                        myRow.Quote_ = Me.Quote_Anon.Checked
                        myRow.CreditNote_ = Me.CreditNote_Anon.Checked
                        myRow.Invoice_ = Me.Invoice_Anon.Checked
                        myRow.ReceivePymt_ = Me.ReceivePymt_Anon.Checked
                        myRow.Bill_ = Me.Bill_Anon.Checked
                        myRow.PayBill_ = Me.PayBill_Anon.Checked
                        myRow.ReceiveCash_ = Me.ReceiveCash_Anon.Checked
                        myRow.PayCash_ = Me.PayCash_Anon.Checked
                        '   myRow.CoReports_ = Me.CoReports_Anon.Checked

                End Select

                .EndEdit()

            End With

            Try
                Dim rowsAffected As Integer = 0
                rowsAffected = Me.UserFinancialsTableAdapter.Update(Me.myDataSet.UserFinancials)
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
