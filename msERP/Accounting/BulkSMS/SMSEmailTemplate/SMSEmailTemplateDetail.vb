Imports System.ComponentModel
Imports System.Data.OleDb
Imports System.Data.SqlClient


Public Class SMSEmailTemplateDetail

#Region "VariablesDeclaration"

    Dim fc As New FillClass

    Dim myGuid As String = String.Empty
    Dim isSMS As Boolean = False
    Dim CategoryID As Integer = 0
    Dim Template As String = String.Empty
    Dim Message As String = String.Empty
    Dim Signature As String = String.Empty
    Dim LastUpdated As DateTime
    Dim ReturnNewID As Boolean = False
    Dim RecordNoFld As String = String.Empty

    Dim hasActive As Boolean = False 'Active Bit type Column should be named InActive; True if column exist
    Dim hasAudit As Boolean = False 'Audit Bit type Column should be named _Audit; True if column exist
    Dim hasAccess As Boolean = False 'Access Bit type Column should be named _Access; True if column exist
    Dim hasNote As Boolean = False 'Notes Bit type Column should be named _Notes; True if column exist
    Dim openForm As Boolean = False
    Dim frmShown As Boolean = False
    Dim frmClosing As Boolean = False
    Dim isClone As Boolean = False
    Dim Proc As String = String.Empty
    Private isDirty As Boolean = False
    Dim hasChanged As Integer = 0
    Dim myPrec As Integer

    Dim newTableName As String = String.Empty
    Dim docFolder As String = AppPath & "\SMSEmailTemplateDocs\"
    Dim newFile As String = String.Empty
    Public _myParent As Integer = 0



#End Region



    Private _SMSTemplateID As Integer
    Public Property SMSTemplateID() As Integer
        Get
            Return _SMSTemplateID
        End Get
        Set(ByVal value As Integer)
            _SMSTemplateID = value
        End Set
    End Property

    Property myParent As Integer
        Get
            myParent = _myParent
        End Get
        Set(ByVal value As Integer)
            _myParent = value
        End Set
    End Property

    Private _isImport As Boolean
    Public Property isImport() As Boolean
        Get
            Return _isImport
        End Get
        Set(ByVal value As Boolean)
            _isImport = value
        End Set
    End Property
    Dim isFKV As Boolean = False



    ''' <summary>
    ''' Load and set defaults of the form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SMSEmailTemplateDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If hasNote Then Me.NoteButton.Visible = True
        Call DAddHandlers()

        If Me.Tag IsNot Nothing Then If Me.Tag > 0 Then SMSTemplateID = Me.Tag
        Call ResetForm()

        'Call CheckActive()

    End Sub


    ''' <summary>
    ''' Resets Form Control values
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ResetControls()

        myGuid = ""
        'Me.isSMSCheckBox.Checked = False
        CategoryID = 0
        Me.CategoryIDComboBox.Tag = Nothing
        Me.CategoryIDComboBox.SelectedIndex = -1
        Me.TemplateTextBox.Text = ""
        Me.MessageTextBox.Text = ""
        Me.SignatureTextBox.Text = ""

    End Sub

    ''' <summary>
    ''' Resets Form Control Database values
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ResetForm()

        Call ResetControls()
        If isImportData Then
            SMSTemplateID = 0
            Exit Sub
        End If

        Dim mySQL As String = String.Empty
        Dim cmd As Object = Nothing
        Dim dr As Object = Nothing
        Dim odr As Object = Nothing

        If SMSTemplateID > 0 Then
            'mySQL = "SELECT [SMSTemplateID], [myGuid], [isSMS], [CategoryID], [Template], [Message], [Signature], [LastUpdated] FROM [SMSEmailTemplate] WHERE [SMSTemplateID] = " & SMSTemplateID
            mySQL = "SELECT * FROM [SMSEmailTemplate] WHERE [SMSTemplateID] = " & SMSTemplateID

            Try

                'select the database type here...
                If ACCDB Then
                    cmd = New OleDbCommand(mySQL, con)
                    If con.State = ConnectionState.Closed Then con.Open()
                    dr = CType(odr, OleDbDataReader) 'type conversion, however it is still not invoking intellisense...
                ElseIf SQLDB Then
                    cmd = New SqlCommand(mySQL, SQLCon)
                    If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
                    dr = CType(odr, SqlDataReader)
                End If

                'main code is now independent of database type
                dr = cmd.ExecuteReader()

                While dr.Read

                    If Not IsDBNull(dr("myGuid")) Then myGuid = dr("myGuid")
                    If Not IsDBNull(dr("isSMS")) Then Me.isSMSCheckBox.Checked = dr("isSMS")
                    If Not IsDBNull(dr("CategoryID")) Then CategoryID = CInt(dr("CategoryID"))
                    If Not IsDBNull(dr("Template")) Then Me.TemplateTextBox.Text = dr("Template")
                    If Not IsDBNull(dr("Message")) Then Me.MessageTextBox.Text = dr("Message")
                    If Not IsDBNull(dr("Signature")) Then Me.SignatureTextBox.Text = dr("Signature")


                End While

            Catch ex As Exception

                'close depending on the database type
                If ACCDB Then
                    If con.State = ConnectionState.Open Then con.Close()
                ElseIf SQLDB Then
                    If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
                End If

                Call ShowErrorForm(Nothing, "SMS Email Template Rows Error")

            Finally

                If Not cmd Is Nothing Then cmd.Dispose()
                If Not dr Is Nothing Then dr = Nothing
                'close depending on the database type
                If ACCDB Then
                    If con.State = ConnectionState.Open Then con.Close()
                ElseIf SQLDB Then
                    If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
                End If

            End Try

        End If

        If Me.Text.Contains(" : Clone") Then
            SMSTemplateID = 0
            myGuid = ""
        End If

        'foreign key values here...
        Call FillComboBoxes(Me.CategoryIDComboBox)

        'enable editbuttons here...
        Me.CategoryIDEditButton.Enabled = CategoryID > 0

        If Me.Text.Contains(" : Clone") Then
            SMSTemplateID = 0
            myGuid = ""
        End If

        'formated values here...

        'load images here...


    End Sub

    ''' <summary>
    ''' Fills the specified ComboBox
    ''' </summary>
    ''' <param name="combo"></param>
    ''' <remarks></remarks>
    Private Sub FillComboBoxes(ByVal combo As ComboBox)

        Select Case combo.Name
            Case Me.CategoryIDComboBox.Name
                fc.FillCombo(Me.CategoryIDComboBox, "SMSEmailCategory", "SMSCategoryID", CategoryID, "myGuid")
        End Select

    End Sub

    ''' <summary>
    ''' Validates frmShow to true when all controls of the form have been initialised; Used to control when to call other procedures
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SMSEmailTemplateDetail_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown
        frmShown = True
    End Sub


    ''' <summary>
    ''' Adds Handlers for the Controls: GotFocus, Click, DoubleClick, KeyUp, CheckedChanged
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub DAddHandlers()

        AddHandler isSMSCheckBox.GotFocus, AddressOf ControlAction
        AddHandler isSMSCheckBox.CheckedChanged, AddressOf ControlAction

        'AddHandler CategoryIDComboBox.GotFocus, AddressOf ControlAction
        AddHandler CategoryIDComboBox.SelectedIndexChanged, AddressOf ControlAction
        AddHandler CategoryIDSearchButton.Click, AddressOf ControlAction
        AddHandler CategoryIDEditButton.Click, AddressOf ControlAction
        AddHandler TemplateTextBox.GotFocus, AddressOf ControlAction
        'AddHandler TemplateTextBox.TextChanged, AddressOf ControlAction

        AddHandler MessageTextBox.GotFocus, AddressOf ControlAction
        'AddHandler MessageTextBox.TextChanged, AddressOf ControlAction

        AddHandler SignatureTextBox.GotFocus, AddressOf ControlAction
        'AddHandler SignatureTextBox.TextChanged, AddressOf ControlAction


    End Sub

    ''' <summary>
    ''' Handles Controls' GotFocus, Click, DoubleClick and TextChanged
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ControlAction(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim frm As Form = Nothing
        Dim recordID As Integer = 0

        If TypeOf (sender) Is TextBox Then

            If My.Computer.Clipboard.ContainsText Then
                PasteReset(True)
            End If

            If sender.SelectedText.Length > 0 Then
                CutCopyReset(True)
            Else
                CutCopyReset(False)
            End If

            If hasChanged < 1 Then
                If sender.Text <> sender.Tag Then
                    isDirty = True
                    hasChanged += 1
                Else
                    isDirty = False
                End If
            End If

        ElseIf TypeOf (sender) Is ComboBox AndAlso openForm = False Then

            CutCopyReset(False)
            PasteReset(False)
            'check if action has effected any change in the Tag value
            If hasChanged < 1 Then
                If sender.SelectedValue <> sender.Tag Then
                    isDirty = True
                    hasChanged += 1
                Else
                    isDirty = False
                End If
            End If

        ElseIf TypeOf (sender) Is Button Then

            'check if this is one of the editComboButtons





         




        ElseIf TypeOf (sender) Is CheckBox Then

            CutCopyReset(False)
            PasteReset(False)

            If hasChanged < 1 Then
                If sender.Checked <> sender.Tag Then
                    isDirty = True
                    hasChanged += 1
                Else
                    isDirty = False
                End If
            End If

            'this line is added for reporting purposes
            'If sender.Checked = True Then sender.Text = "True" Else sender.Text = "False"

        ElseIf TypeOf (sender) Is RadioButton Then

            CutCopyReset(False)
            PasteReset(False)

            If hasChanged < 1 Then
                If sender.Checked <> sender.Tag Then
                    isDirty = True
                    hasChanged += 1
                Else
                    isDirty = False
                End If
            End If

            'this line is added for reporting purposes
            'If sender.Checked = True Then sender.Text = "True" Else sender.Text = "False"

        ElseIf TypeOf (sender) Is DateTimePicker Then

            sender.Format = DateTimePickerFormat.Long

            CutCopyReset(False)
            PasteReset(False)

            If hasChanged < 1 Then
                If sender.Value <> sender.Tag Then
                    isDirty = True
                    hasChanged += 1
                Else
                    isDirty = False
                End If
            End If

        ElseIf TypeOf (sender) Is LinkLabel Then



        ElseIf TypeOf (sender) Is ListBox Then

            CutCopyReset(False)
            PasteReset(False)

            'If hasChanged < 1 Then
            '    If sender.Value <> sender.Tag Then
            '        isDirty = True
            '        hasChanged += 1
            '    Else
            '        isDirty = False
            '    End If
            'End If

        ElseIf TypeOf (sender) Is DataGridTextBox Then

        ElseIf TypeOf (sender) Is DataGridCell Then

        End If

        If hasChanged = 1 Then 'run this code only if it is the first time
            If isDirty Then
                SaveReset(True)
                Me.UndoTextButton.Enabled = True
                Me.UndoNavButton.Enabled = True
                'Me.RedoTextButton.Enabled = True
                'Me.RedoNavButton.Enabled = True
                PrintReset(True)
            Else
                SaveReset(False)
                Me.UndoTextButton.Enabled = False
                Me.UndoNavButton.Enabled = False
                'Me.RedoTextButton.Enabled = False
                'Me.RedoNavButton.Enabled = False
                PrintReset(False)
            End If
        End If

    End Sub
    ''' <summary>
    ''' Handles Controls' KeyUp events
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ControlKeyUp(ByVal sender As System.Object, ByVal e As KeyEventArgs)

        If TypeOf (sender) Is TextBox Then
            If sender.SelectedText.Length > 0 Then
                CutCopyReset(True)
            Else
                CutCopyReset(False)
            End If
            If hasChanged < 1 Then
                If sender.Text <> sender.Tag Then
                    isDirty = True
                Else
                    isDirty = False
                End If
            End If

        ElseIf TypeOf (sender) Is CheckBox Then
            If hasChanged < 1 Then
                If sender.Checked <> sender.Tag Then
                    isDirty = True
                Else
                    isDirty = False
                End If
            End If
        End If

        If hasChanged = 1 Then 'run this code only if it is the 
            If isDirty Then
                SaveReset(True)
                Me.UndoTextButton.Enabled = True
                Me.UndoNavButton.Enabled = True
            Else
                SaveReset(False)
                Me.UndoTextButton.Enabled = False
                Me.UndoNavButton.Enabled = False
                'Me.RedoTextButton.Enabled = False
                'Me.RedoNavButton.Enabled = False
            End If
        End If

    End Sub

    ''' <summary>
    ''' Removes form from SplitContainer.Panel1, FormsList and OpenEdits; triggered by any closing event
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SMSEmailTemplateDetail_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        frmClosing = True
        Call RemoveMe(Me)

    End Sub

    ''' <summary>
    ''' Check if any Control Values were changed
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function ChangesMade()

        isDirty = False

        For Each ctrl As System.Object In Me.mainSplitContainer.Panel1.Controls
            'Dim cTyp As Type = ctrl.GetType()
            If TypeOf (ctrl) Is TextBox Then
                If ctrl.Text <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is ComboBox Then
                If ctrl.SelectedIndex <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is CheckBox Then
                If ctrl.Checked <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is DateTimePicker Then
                If ctrl.Value <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is MonthCalendar Then
                If ctrl.Value <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is RadioButton Then
                If ctrl.Checked <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is PictureBox Then
                If ctrl.Text <> ctrl.Tag Then isDirty = True
            ElseIf TypeOf (ctrl) Is RichTextBox Then
                If ctrl.Text <> ctrl.Tag Then isDirty = True
                'ElseIf TypeOf (ctrl) Is LinkLabel Then 'if any control in other containters, change the tag
                '    If ctrl.Text <> ctrl.Tag Then isDirty = True
                'ElseIf TypeOf (ctrl) Is DataGridView Then 'if any control in other containters, change the tag
                '    If ctrl.Text <> ctrl.Tag Then isDirty = True
                'ElseIf TypeOf (ctrl) Is ListView Then 'if any control in other containters, change the tag
                '    If ctrl.Text <> ctrl.Tag Then isDirty = True
                'ElseIf TypeOf (ctrl) Is ListBox Then 'if any control in other containters, change the tag
                '    If ctrl.Text <> ctrl.Tag Then isDirty = True
            End If
        Next

        Return isDirty

    End Function

#Region "MouseKeyEvents"

    ''' <summary>
    ''' KeyDown events for 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SMSEmailTemplateDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.CapsLock Then
            '    mainMDI.CapsLockStatus.Text = "CAPS"
            ' lblcapslock.visible = Not lblCapsLock.Visible
        End If

    End Sub

    Private Sub SMSEmailTemplateDetail_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress

        If Asc(e.KeyChar) = Keys.Enter Then
            If TypeOf Me.ActiveControl Is TextBox Then
                Dim tb As TextBox = DirectCast(Me.ActiveControl, TextBox)
                If tb.Multiline = True And tb.AcceptsReturn = True Then
                    e.Handled = False
                Else
                    e.Handled = True
                    Dim frm As Form = Me.FindForm
                    frm.SelectNextControl(frm.ActiveControl, True, True, True, True)
                    frm.ActiveControl.Focus()
                End If
            End If
        End If

    End Sub

    Private Sub SMSEmailTemplateDetail_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyUp

        'note: there is a difference in handling KeyPress vs KeyDown/KeyUp
        If e.Control AndAlso e.KeyCode = Keys.A Then 'select all
        ElseIf e.Control AndAlso e.KeyCode = Keys.B Then 'bold
        ElseIf e.Control AndAlso e.KeyCode = Keys.X Then 'cut
        ElseIf e.Control AndAlso e.KeyCode = Keys.C Then 'copy
        ElseIf e.Control AndAlso e.KeyCode = Keys.V Then 'paste
        ElseIf e.Control AndAlso e.KeyCode = Keys.Z Then 'undo
        ElseIf e.Control AndAlso e.KeyCode = Keys.Insert Then 'copy selected
        ElseIf e.Control AndAlso e.KeyCode = Keys.Left Then 'move one word to left
        ElseIf e.Control AndAlso e.KeyCode = Keys.Down Then 'move to end of doc
        ElseIf e.Control AndAlso e.KeyCode = Keys.Up Then 'move to begining of doc
        ElseIf e.Control AndAlso e.KeyCode = Keys.Right Then 'move one word to right
            'MessageBox.Show("Ctrl + F")
            Exit Sub
        End If

        If e.Alt AndAlso e.KeyCode = Keys.F4 Then

            Me.Close()
            Exit Sub
        End If

        If e.Shift AndAlso e.KeyCode = Keys.D Then
            'MessageBox.Show("Delete")
            Exit Sub
        End If

        If e.KeyValue = Keys.F1 Then 'help
        ElseIf e.KeyValue = Keys.F2 Then
        ElseIf e.KeyValue = Keys.F3 Then 'search selected
        ElseIf e.KeyValue = Keys.F4 Then 'open find
        ElseIf e.KeyValue = Keys.F5 Then 'refresh
        ElseIf e.KeyValue = Keys.F6 Then
        ElseIf e.KeyValue = Keys.F7 Then
        ElseIf e.KeyValue = Keys.F8 Then
        ElseIf e.KeyValue = Keys.F9 Then
        ElseIf e.KeyValue = Keys.F10 Then 'save and close
        ElseIf e.KeyValue = Keys.F11 Then
        ElseIf e.KeyValue = Keys.F12 Then 'save and new
            ' code here to populate
            ' the default value

            'txtSearch.Focus()
            'SendKeys.Send("{End}")
            'MessageBox.Show("F3")
            Exit Sub
        End If

    End Sub

#End Region


#Region "PanelContextMenu"

    ''' <summary>
    ''' Calls PreviewProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PreviewPanelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewPanelButton.Click

        Call PreviewProc()

    End Sub

    ''' <summary>
    ''' Calls pdfProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub pdfPanelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pdfPanelButton.Click

        Call pdfProc()

    End Sub

    ''' <summary>
    ''' Calls EmailProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EmailPanelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmailPanelButton.Click


    End Sub

    ''' <summary>
    ''' Calls PrintProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PrintPanelButtonItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintPanelButton.Click

        Call PrintProc()

    End Sub

    ''' <summary>
    ''' Calls ActivateProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ActivatePanelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ActivatePanelButton.Click

        Call ActivateProc()

    End Sub

    ''' <summary>
    ''' Calls the forms reset procedure; sets form to original state
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ResetPanelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ResetPanelButton.Click

        Call ResetForm()

    End Sub

#End Region

#Region "TextContextMenu"

    ''' <summary>
    ''' Calls the CutProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CutTextButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CutTextButton.Click

        Call CutProc()

    End Sub

    ''' <summary>
    ''' Calls the CopyProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CopyTextButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CopyTextButton.Click

        Call CopyProc()

    End Sub

    ''' <summary>
    ''' Calls the PasteProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PasteNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasteNavButton.Click

        Call PasteProc()

    End Sub

    ''' <summary>
    ''' Calls the UndoProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UndoNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UndoNavButton.Click

        Call UndoProc()

    End Sub

    ''' <summary>
    ''' Calls the RedoProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RedoNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RedoNavButton.Click

        Call UndoProc()

    End Sub

#End Region

#Region "NavigationButtons"

    ''' <summary>
    ''' Calls PreviewProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PreviewNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewNavButton.Click

        Call PreviewProc()

    End Sub

    ''' <summary>
    ''' Calls pdfProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub pdfNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pdfNavButton.Click

        Call pdfProc()

    End Sub

    ''' <summary>
    ''' Calls EmailProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>

    ''' <summary>
    ''' Calls PrintProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PrintNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintNavButton.Click

        Call PrintProc()

    End Sub

    ''' <summary>
    ''' Calls CutProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CutNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CutNavButton.Click

        Call CutProc()

    End Sub

    ''' <summary>
    ''' Calls CopyProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CopyNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CopyNavButton.Click

        Call CopyProc()

    End Sub

    ''' <summary>
    ''' Calls PasteProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PasteTextButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasteTextButton.Click

        Call PasteProc()

    End Sub

    ''' <summary>
    ''' Calls UndoProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UndoTextButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UndoTextButton.Click

        Call UndoProc()

    End Sub

    ''' <summary>
    ''' Calls RedoProc()
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RedoTextButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RedoTextButton.Click

        Call RedoProc()

    End Sub

    ''' <summary>
    ''' Deletes the currently open record; should move to the next record in the BindingSource
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DelNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelNavButton.Click

        'Dim myTable As String = String.Empty
        'For Each c As IComponent In Me.components.Components
        'If TypeOf (c) Is BindingSource Then
        'myTable = DirectCast(c, BindingSource).DataMember
        'Exit For
        'End If
        'Next
        'Call DeleteRecordSQL("SMSEmailTemplate", "SMSTemplateID = " & 0)
        'If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).DeselectAll()

        Call DeleteRecordSQL("SMSEmailTemplate", "SMSTemplateID = " & 0)

    End Sub

    ''' <summary>
    ''' Sends the path of the StageVideo to the MediaPlayer 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>

    ''' <summary>
    ''' Calls Help for about the current form: SMSEmailTemplate
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub HelpNavButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HelpNavButton.Click

        'Dim Proc As New System.Diagnostics.Process
        'Proc.StartInfo.WorkingDirectory = Application.StartupPath
        ''Proc.StartInfo.WorkingDirectory = "C:\"
        'Proc.StartInfo.FileName = "\Helper.chm"
        'Proc.Start()

        'Shell("helper.chm", AppWinStyle.NormalFocus)

        HelpProvider.HelpNamespace = "CRUDHelp.chm"
        HelpProvider.SetHelpKeyword(Me, "leave")
        HelpProvider.SetHelpNavigator(Me, HelpNavigator.AssociateIndex)

    End Sub

#End Region

#Region "SideButtons"

    ''' <summary>
    ''' Calls the SMSEmailTemplateSave procedure which saves the record and closes this form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveCloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveCloseButton.Click

        Call SaveRecord("Close")

    End Sub

    ''' <summary>
    ''' Calls the SMSEmailTemplateSave procedure which saves the record and opens a new one
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveNewButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveNewButton.Click


        Call SaveRecord("New")

    End Sub

    ''' <summary>
    ''' Checks if any value changed; Cancels the edit procedure and closes the form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        If ChangesMade() = True Then
            Dim result As DialogResult
            result = MessageBox.Show("You have made changes to this record. " &
            "Would you like to save your changes?" & vbLf & vbLf &
            "Click Yes to save changes; Click No to close without saving", "Save Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            If result = Windows.Forms.DialogResult.Yes Then
                Call SaveRecord("Cancel")
            End If
        Else
            mainMDI.StatusLabel.Text = "No changes were made to the record"
        End If

        Me.Close()

    End Sub

    ''' <summary>
    ''' Resets the form to original state
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ResetButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ResetButton.Click

        Call ResetForm()

    End Sub

#End Region
#Region "ControlChanges"

    ''' <summary>
    ''' Validates text entered vs Precision length; Sets dirty true if entry is new (vs tag)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TemplateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TemplateTextBox.TextChanged

        If frmShown Then
            myPrec = 255

            If Me.TemplateTextBox.Text.ToString.Trim().Length > myPrec Then
                MessageBox.Show("The text you entered is larger than permissible" & vbLf & vbLf &
                "Please enter text not exceeding " & myPrec & " characters (including spaces)", "Data Overflow",
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            If Me.TemplateTextBox.Text.ToString.Trim() <> Me.TemplateTextBox.Tag Then

                isDirty = True
                hasChanged += 1

                SaveReset(True)
                PrintReset(True)

                Me.UndoNavButton.Enabled = True

            End If
        End If

    End Sub
    ''' <summary>
    ''' Validates text entered vs Precision length; Sets dirty true if entry is new (vs tag)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub MessageTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MessageTextBox.TextChanged

        If frmShown Then
            myPrec = 10000

            If Me.MessageTextBox.Text.ToString.Trim().Length > myPrec Then
                MessageBox.Show("The text you entered is larger than permissible" & vbLf & vbLf &
                "Please enter text not exceeding " & myPrec & " characters (including spaces)", "Data Overflow",
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            If Me.MessageTextBox.Text.ToString.Trim() <> Me.MessageTextBox.Tag Then

                isDirty = True
                hasChanged += 1

                SaveReset(True)
                PrintReset(True)

                Me.UndoNavButton.Enabled = True

            End If
        End If

    End Sub
    ''' <summary>
    ''' Validates text entered vs Precision length; Sets dirty true if entry is new (vs tag)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SignatureTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SignatureTextBox.TextChanged

        If frmShown Then
            myPrec = 255

            If Me.SignatureTextBox.Text.ToString.Trim().Length > myPrec Then
                MessageBox.Show("The text you entered is larger than permissible" & vbLf & vbLf &
                "Please enter text not exceeding " & myPrec & " characters (including spaces)", "Data Overflow",
                MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            If Me.SignatureTextBox.Text.ToString.Trim() <> Me.SignatureTextBox.Tag Then

                isDirty = True
                hasChanged += 1

                SaveReset(True)
                PrintReset(True)

                Me.UndoNavButton.Enabled = True

            End If
        End If

    End Sub

#End Region

#Region "ControlKeyUp"


    ''' <summary>
    ''' Changes SelectedIndex and Opens Option to create new SMSEmailCategory if required
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CategoryIDComboBox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles CategoryIDComboBox.SelectedIndexChanged

        If Not frmShown Or frmClosing Then Exit Sub
        If Me.CategoryIDComboBox.SelectedIndex > -1 Then

            isDirty = True
            hasChanged += 1

            Me.CategoryIDEditButton.Enabled = True

            SaveReset(True)
            PrintReset(True)

            Me.RedoNavButton.Enabled = True

            If Me.CategoryIDComboBox.SelectedIndex = Me.CategoryIDComboBox.Items.Count - 1 AndAlso Me.CategoryIDComboBox.Text.StartsWith("- Add New") Then

                If _isImport Then
                    Me.CategoryIDComboBox.SelectedIndex = -1
                    Exit Sub
                End If

             
            End If

            CategoryID = fc.SelectedID(Me.CategoryIDComboBox)

            ' Me.FieldsListBox.DataSource = dt

        End If

    End Sub

    ''' <summary>
    ''' Call Search Form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CategoryIDSearchButton_Click(sender As System.Object, e As System.EventArgs) Handles CategoryIDSearchButton.Click

        If CategoryIDComboBox.Items.Count > 1 Then
            CategoryID = SearchRecord("SMSEmailCategory", {"SMSCategoryID", "Category"}, "myGuid")
            If CategoryID > 0 Then
                fc.FillCombo(Me.CategoryIDComboBox, "SMSEmailCategory", "SMSCategoryID", CategoryID, "myGuid")
            End If
        Else
            Console.Beep()
            mainMDI.StatusLabel.ForeColor = Color.Red
            mainMDI.StatusLabel.Text = "No items to search"
        End If

    End Sub

    ''' <summary>
    ''' Opens SMSEmailCategoryForm to edit the currently selected SMSEmailCategory
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CategoryIDEditButton_Click(sender As System.Object, e As System.EventArgs) Handles CategoryIDEditButton.Click

        CategoryID = fc.SelectedID(Me.CategoryIDComboBox)

    End Sub

    ''' <summary>
    ''' Fires up the Search function
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CategoryIDComboBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CategoryIDComboBox.KeyUp

        If e.KeyCode = Keys.F3 Then
            If sender.Items.Count > 1 Then
                CategoryID = SearchRecord("SMSEmailCategory", {"SMSCategoryID", "Category"}, "myGuid")
                If CategoryID > 0 Then
                    Call FillComboBoxes(Me.CategoryIDComboBox)
                End If
            Else
                Console.Beep()
                mainMDI.StatusLabel.ForeColor = Color.Red
                mainMDI.StatusLabel.Text = "No items to search"
            End If
        End If

    End Sub

    ''' <summary>
    ''' Validates if user typed none existent value
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CategoryIDComboBox_Leave(sender As Object, e As System.EventArgs) Handles CategoryIDComboBox.Leave

        If Me.CategoryIDComboBox.Items.Contains(Me.CategoryIDComboBox.Text) Then
            Beep()
            Dim frm As DialogResult = MessageBox.Show("Sorry the value does not exist", "New Value", MessageBoxButtons.YesNo, MessageBoxIcon.Error)
            If frm = Windows.Forms.DialogResult.Yes Then
                MsgBox("A new item form will be open")
            Else
                Me.CategoryIDComboBox.Focus()
            End If
        End If

    End Sub

    ''' <summary>
    ''' Checks if the user was de/selecting text using the KeyBoard
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TemplateTextBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TemplateTextBox.KeyUp

        If Me.TemplateTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub

    ''' <summary>
    ''' Checks if the user was de/selecting text using the KeyBoard
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub MessageTextBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MessageTextBox.KeyUp

        If Me.MessageTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub

    ''' <summary>
    ''' Checks if the user was de/selecting text using the KeyBoard
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SignatureTextBox_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles SignatureTextBox.KeyUp

        If Me.SignatureTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub


#End Region

#Region "ControlMouseClick"

    ''' <summary>
    ''' Set the focus on the ComboBox and pulls down the DropDown 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CategoryIDComboBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CategoryIDComboBox.MouseClick

        'Me.CategoryIDComboBox.Focus()
        'Me.CategoryIDComboBox.DroppedDown = True

    End Sub

    ''' <summary>
    ''' Deselects text if a selection was made; Repositions cursor to click point;
    ''' Sets Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TemplateTextBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles TemplateTextBox.MouseClick

        'need to complete by working with multiline textbox; contrast with RichText TextBox
        Dim oldPos As Integer = Me.TemplateTextBox.SelectionStart
        Me.TemplateTextBox.SelectionLength = 0
        Dim newPos As Integer = (e.X \ 5) 'try converting to bytes
        Me.TemplateTextBox.SelectionStart = newPos
        'MessageBox.Show("p " & p.ToString() & " e.X " & e.X \ 5.ToString() & " e.Y " & e.Y.ToString() & " sel Len " & Me.TemplateTextBox.Text.Length.ToString())

        If My.Computer.Keyboard.ShiftKeyDown Then
            If oldPos > newPos Then
                Me.TemplateTextBox.SelectionStart = newPos
                Me.TemplateTextBox.SelectionLength = oldPos - newPos
            Else
                Me.TemplateTextBox.SelectionStart = oldPos
                Me.TemplateTextBox.SelectionLength = newPos - oldPos
            End If

        End If

        CutCopyReset(False)

    End Sub

    ''' <summary>
    ''' Deselects text if a selection was made; Repositions cursor to click point;
    ''' Sets Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub MessageTextBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MessageTextBox.MouseClick

        'need to complete by working with multiline textbox; contrast with RichText TextBox
        Dim oldPos As Integer = Me.MessageTextBox.SelectionStart
        Me.MessageTextBox.SelectionLength = 0
        Dim newPos As Integer = (e.X \ 5) 'try converting to bytes
        Me.MessageTextBox.SelectionStart = newPos
        'MessageBox.Show("p " & p.ToString() & " e.X " & e.X \ 5.ToString() & " e.Y " & e.Y.ToString() & " sel Len " & Me.MessageTextBox.Text.Length.ToString())

        If My.Computer.Keyboard.ShiftKeyDown Then
            If oldPos > newPos Then
                Me.MessageTextBox.SelectionStart = newPos
                Me.MessageTextBox.SelectionLength = oldPos - newPos
            Else
                Me.MessageTextBox.SelectionStart = oldPos
                Me.MessageTextBox.SelectionLength = newPos - oldPos
            End If

        End If

        CutCopyReset(False)

    End Sub

    ''' <summary>
    ''' Deselects text if a selection was made; Repositions cursor to click point;
    ''' Sets Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SignatureTextBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles SignatureTextBox.MouseClick

        'need to complete by working with multiline textbox; contrast with RichText TextBox
        Dim oldPos As Integer = Me.SignatureTextBox.SelectionStart
        Me.SignatureTextBox.SelectionLength = 0
        Dim newPos As Integer = (e.X \ 5) 'try converting to bytes
        Me.SignatureTextBox.SelectionStart = newPos
        'MessageBox.Show("p " & p.ToString() & " e.X " & e.X \ 5.ToString() & " e.Y " & e.Y.ToString() & " sel Len " & Me.SignatureTextBox.Text.Length.ToString())

        If My.Computer.Keyboard.ShiftKeyDown Then
            If oldPos > newPos Then
                Me.SignatureTextBox.SelectionStart = newPos
                Me.SignatureTextBox.SelectionLength = oldPos - newPos
            Else
                Me.SignatureTextBox.SelectionStart = oldPos
                Me.SignatureTextBox.SelectionLength = newPos - oldPos
            End If

        End If

        CutCopyReset(False)

    End Sub


#End Region

#Region "ControlMouseDoubleClick"

    ''' <summary>
    ''' Selects the text at the position of DoubleClick event; Sets the Edit Controls status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TemplateTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles TemplateTextBox.MouseDoubleClick

        If Me.TemplateTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Selects the text at the position of DoubleClick event; Sets the Edit Controls status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub MessageTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MessageTextBox.MouseDoubleClick

        If Me.MessageTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Selects the text at the position of DoubleClick event; Sets the Edit Controls status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SignatureTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles SignatureTextBox.MouseDoubleClick

        If Me.SignatureTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

    End Sub

#End Region

#Region "ControlGotFocus"

    ''' <summary>
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TemplateTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TemplateTextBox.GotFocus

        If Me.TemplateTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

        If My.Computer.Clipboard.ContainsText Then
            PasteReset(True)
        Else
            PasteReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub MessageTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles MessageTextBox.GotFocus

        If Me.MessageTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

        If My.Computer.Clipboard.ContainsText Then
            PasteReset(True)
        Else
            PasteReset(False)
        End If

    End Sub
    ''' <summary>
    ''' Sets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SignatureTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles SignatureTextBox.GotFocus

        If Me.SignatureTextBox.SelectedText.Length > 0 Then
            CutCopyReset(True)
        Else
            CutCopyReset(False)
        End If

        If My.Computer.Clipboard.ContainsText Then
            PasteReset(True)
        Else
            PasteReset(False)
        End If

    End Sub

#End Region

#Region "ControlLeave"

    ''' <summary>
    ''' Resets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TemplateTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TemplateTextBox.Leave

        CutCopyReset(False)
        PasteReset(False)

    End Sub

    ''' <summary>
    ''' Resets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub MessageTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MessageTextBox.Leave

        CutCopyReset(False)
        PasteReset(False)

    End Sub

    ''' <summary>
    ''' Resets the Edit Controls' status
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SignatureTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles SignatureTextBox.Leave

        CutCopyReset(False)
        PasteReset(False)

    End Sub


#End Region

#Region "ControlValidating"


#End Region


    ''' <summary>
    ''' Calls the Record Save procedure from the Module
    ''' </summary>
    ''' <remarks></remarks>
    Private Function AssignSMSEmailTemplateValues() As Boolean
        isSMS = Me.isSMSCheckBox.Checked
        If Me.CategoryIDComboBox.SelectedIndex > -1 Then
            CategoryID = fc.SelectedID(Me.CategoryIDComboBox)
        ElseIf _isImport AndAlso Not (isFKV AndAlso Me.CategoryIDComboBox.Tag Is Nothing) Then
            CategoryID = Me.CategoryIDComboBox.Tag 'Introduced for Data Importation
        Else
            Media.SystemSounds.Asterisk.Play()
            mainMDI.StatusLabel.ForeColor = Color.Red
            mainMDI.StatusLabel.Text = "Category is required"
            Me.CategoryIDComboBox.Focus()
            Return False
        End If
        Template = Me.TemplateTextBox.Text
        Message = Me.MessageTextBox.Text
        Signature = Me.SignatureTextBox.Text


        Return True

    End Function

#Region "ProceduresCollection"

    ''' <summary>
    ''' Calls the Record Save procedure from the Module
    ''' </summary>
    ''' <param name="Opt"></param>
    ''' <remarks></remarks>
    Private Sub SaveRecord(ByVal Opt As String)

        If Not AssignSMSEmailTemplateValues() Then Exit Sub


        mainMDI.StatusLabel.ForeColor = Color.Black
        If Me.Text.EndsWith(" : Clone") Then SMSTemplateID = 0

        'ReturnNewID = True ' : uncomment this line if you need ID of the new saved record returned
        'RecordNoFld = "myGuid"' : uncomment this line if you need record numbering using PK suffix

        Dim saved As Integer =
         SaveSMSEmailTemplate(SMSTemplateID, myGuid, isSMS, CategoryID, Template, Message, Signature) ', ReturnNewID) ', RecordNoFld)

        ReturnNewID = False
        RecordNoFld = String.Empty

        If saved > 0 Then
            mainMDI.StatusLabel.Text = "SMSEmailTemplate successfully saved"

            If _isImport Then Exit Sub
            If Opt = "Close" Then
                Me.Close()
            Else
                'move to new record
                SMSTemplateID = 0
                Me.Tag = 0
                Me.Text = Me.Text.Substring(0, Me.Text.IndexOf(":") - 1)
                Me.Text &= " : Add"
                Call ResetForm()
            End If
        Else
            mainMDI.StatusLabel.Text = "SMSEmailTemplate could not be saved"
            Me.Close()
        End If

    End Sub

    ''' <summary>
    ''' Sets record to Preview reports
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub PreviewProc()

    End Sub

    ''' <summary>
    ''' Saves a pdf copy of record to selected location using CyrstalReports
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub pdfProc()

    End Sub

    ''' <summary>
    ''' Emails a pdf copy of the record using CrystalReports
    ''' </summary>
    ''' <remarks></remarks>

    ''' <summary>
    ''' Sends record to defaul printer using CrystalReports
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub PrintProc()

    End Sub

    ''' <summary>
    ''' Activates the record if inactive
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub ActivateProc()

        If Me.ActiveCheckBox.Checked Then
            Me.ActiveCheckBox.Checked = False
            Me.ActivateButton.Text = "Activate"
        Else
            Me.ActiveCheckBox.Checked = True
            Me.ActivateButton.Text = "Deactivate"
        End If

    End Sub

    ''' <summary>
    ''' Cut the selected text to the ClipBoard
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CutProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Cut()
        Me.UndoTextButton.Enabled = True
        Me.UndoNavButton.Enabled = True
        hasChanged += 1

    End Sub

    ''' <summary>
    ''' Copy the selected text to the ClipBoard
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CopyProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Copy()
        hasChanged += 1

    End Sub

    ''' <summary>
    ''' Paste ClipBoard content to the TextBox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub PasteProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Paste()
        Me.UndoTextButton.Enabled = True
        Me.UndoNavButton.Enabled = True
        hasChanged += 1

    End Sub

    ''' <summary>
    ''' Undo the last edit procedure (Cut, Paste, Type)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub UndoProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Undo()
        Me.UndoTextButton.Enabled = False
        Me.UndoNavButton.Enabled = False
        Me.RedoTextButton.Enabled = True
        Me.RedoNavButton.Enabled = True

        hasChanged += 1

    End Sub

    ''' <summary>
    ''' Redo the last edit (Paste) / Undone procure)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub RedoProc()

        If TypeOf Me.ActiveControl Is TextBox Then DirectCast(Me.ActiveControl, TextBox).Undo()
        Me.UndoTextButton.Enabled = True
        Me.UndoNavButton.Enabled = True
        Me.RedoNavButton.Enabled = False
        Me.RedoTextButton.Enabled = False

        hasChanged += 1

    End Sub

#End Region

#Region "ResetButtonStatuses"

    ''' <summary>
    ''' Resets Proc, SaveCloseButton, ResetButton to status requested
    ''' </summary>
    ''' <param name="status"></param>
    ''' <remarks></remarks>
    Private Sub SaveReset(ByVal status As Boolean)

        Me.SaveCloseButton.Enabled = status
        Me.SaveNewButton.Enabled = status
        Me.ResetButton.Enabled = status

    End Sub

    ''' <summary>
    ''' Resets CutNavButton, CutPanelButton, CopyNavPanel, CopyPanelButton to status requested
    ''' </summary>
    ''' <param name="status"></param>
    ''' <remarks></remarks>
    Private Sub CutCopyReset(ByVal status As Boolean)

        Me.CutNavButton.Enabled = status
        Me.CutTextButton.Enabled = status
        Me.CopyNavButton.Enabled = status
        Me.CopyTextButton.Enabled = status

    End Sub

    ''' <summary>
    ''' Resets PreviewNavButton, PreviewPanelButton, pdfNavButton, pdfPanelButton,
    ''' EmailNavButton, EmailPanelButton, PrintNavButton, PrintPanelButton to status requested
    ''' </summary>
    ''' <param name="status"></param>
    ''' <remarks></remarks>
    Private Sub PrintReset(ByVal status As Boolean)

        Me.PreviewNavButton.Enabled = status
        Me.PreviewPanelButton.Enabled = status
        Me.pdfNavButton.Enabled = status
        Me.pdfPanelButton.Enabled = status
        Me.EmailNavButton.Enabled = status
        Me.EmailPanelButton.Enabled = status
        Me.PrintNavButton.Enabled = status
        Me.PrintPanelButton.Enabled = status

    End Sub

    ''' <summary>
    ''' Resets PasteNavButton, PastePanelButton to status requested
    ''' </summary>
    ''' <param name="status"></param>
    ''' <remarks></remarks>
    Private Sub PasteReset(ByVal status As Boolean)
        Me.PasteNavButton.Enabled = status
        Me.PasteTextButton.Enabled = status
    End Sub

#End Region









End Class
