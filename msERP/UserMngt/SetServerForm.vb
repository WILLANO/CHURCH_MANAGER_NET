Imports System.Reflection
Imports System.IO

Public Class SetServerForm

    Dim ex As String = "eg: \\Server\msPayroll\Database"
    Dim dbPath As String = ""

    Private Sub SetServerForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If My.Settings.dataPath = "" Then
            Me.pathTextBox.Text = Directory.GetParent(Application.ExecutablePath).ToString() & "\AppData"
            Me.OneRadioButton.Checked = True
            My.Settings.noComp = 1
        Else
            Me.pathTextBox.Text = My.Settings.dataPath
            If My.Settings.noComp > 1 Then
                Me.OneRadioButton.Checked = False
                Me.SeveralRadioButton.Checked = True
                Me.pathTextBox.Text = My.Settings.dataPath
            End If
        End If

        ' If pathTextBox.Text = "" Then pathTextBox.Text = ex
        'If Me.OneRadioButton.Checked = False AndAlso Me.SeveralRadioButton.Checked = False Then Me.SaveButton.Enabled = False
        Me.EditButton.Enabled = False
        Me.pathButton.Enabled = False

        AddHandler Me.OneRadioButton.CheckedChanged, AddressOf multipleControls        AddHandler Me.SeveralRadioButton.CheckedChanged, AddressOf multipleControls
    End Sub

    Private Sub pathTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        'if it is default, clear the textbox when user clicks on it
        If Me.pathTextBox.Text = ex Then Me.pathTextBox.Text = ""

    End Sub

    ''' <summary>
    ''' Determine the value of pathTextBox based on which of the radio buttons is clicked
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub multipleControls()

        If Me.OneRadioButton.Checked = True Then

            Me.YesRadioButton.Checked = False
            Me.NoRadioButton.Checked = False

            Me.SaveButton.Enabled = True
            Me.NoTextBox.Enabled = False
            Me.NoTextBox.Text = 1
            Me.ServerGroupBox.Enabled = False
            Me.pathTextBox.Text = Application.StartupPath & "\AppData"

            Me.EditButton.Enabled = False
            Me.pathButton.Enabled = False

        End If

        If Me.SeveralRadioButton.Checked = True Then
            Me.SaveButton.Enabled = False
            Me.NoTextBox.Text = 3
            Me.NoTextBox.Enabled = True
            Me.NoTextBox.Focus()
            Me.ServerGroupBox.Enabled = True
            Me.pathTextBox.Text = ex
        End If

    End Sub

    Private Sub ServerControls()

        If Me.YesRadioButton.Checked Then

            Me.SaveButton.Enabled = True
            Me.pathTextBox.Text = Application.StartupPath & "\AppData"
            Me.NoLabel.Visible = False

        Else

            Me.NoLabel.Visible = True
            'Select the folder location here
            Me.SaveButton.Enabled = True
            Dim fld As New FolderBrowserDialog()
            fld.ShowNewFolderButton = True

            fld.Description = "Select the folder to contain " & Application.ProductName & " Resources" & vbCr & _
                "Note that this folder will be shared and All users will have full control to use the software"
            Dim type As Type = fld.[GetType]
            ' Get Fieldinfo for rootfolder.
            Dim fieldInfo As Reflection.FieldInfo = type.GetField("rootFolder", BindingFlags.NonPublic Or BindingFlags.Instance)
            '' Now set the value for Folder Dialog using DirectCast
            '' 18 = Network Neighborhood is the root
            fieldInfo.SetValue(fld, DirectCast(18, Environment.SpecialFolder))

            If fld.ShowDialog() = DialogResult.OK Then
                Me.pathTextBox.Focus()
                Me.pathTextBox.Text = fld.SelectedPath
                'Me.pathTextBox.Text = Directory.GetDirectoryRoot(fld.SelectedPath)
                'Me.pathTextBox.Text = Environment.GetFolderPath(fld.SelectedPath).ToString()
                'Me.pathTextBox.Text = fld.SelectedPath


            Else
                '    Me.pathTextBox.Text = ""
                If Me.NoRadioButton.Checked Then

                    If Not Me.pathTextBox.Text.StartsWith("\\") Then

                        Me.SaveButton.Enabled = False

                        Dim er As DialogResult = _
        MessageBox.Show("You have chosen a networked installation of " & My.Application.Info.ProductName & vbCr & _
                        "You must provide the server location of the 'Shared Resources' folder, " & vbCr & _
                        "eg: '\\Server\" & My.Application.Info.AssemblyName & " Shared Resources'" & vbCr & vbCr & _
                        "Click Retry to reset the folder location" & vbCr & _
                        "Click Cancel to close " & My.Application.Info.ProductName, _
                        "Invalid Path", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.pathTextBox.Text = ex
                        Me.pathTextBox.ReadOnly = False
                        Me.pathTextBox.Focus()

                        ' If er = Windows.Forms.DialogResult.Retry Then Call ServerControls()

                    End If

                End If

            End If

        End If

    End Sub

    Private Sub NoTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NoTextBox.TextChanged

        ValidateMe(Me.NoTextBox)

    End Sub

    Private Sub YesRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles YesRadioButton.CheckedChanged

        If Me.YesRadioButton.Checked Then
            Call ServerControls()
            Me.EditButton.Enabled = True
            Me.pathButton.Enabled = True
        End If

    End Sub

    Private Sub NoRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NoRadioButton.CheckedChanged

        If Me.NoRadioButton.Checked Then
            Call ServerControls()
            Me.EditButton.Enabled = True
            Me.pathButton.Enabled = True
        End If

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        Me.pathTextBox.ReadOnly = False
        Me.pathTextBox.Focus()

    End Sub

    Private Sub pathButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pathButton.Click

        'Select the folder location here
        Dim fld As New FolderBrowserDialog()
        fld.ShowNewFolderButton = True
        fld.Description = "Select or Make the 'Shared Resources' folder" & vbCr & _
            "Note: this folder will be shared and All " & My.Application.Info.ProductName & " users will be assigned Full Control to it"
        Dim type As Type = fld.[GetType]
        ' Get Fieldinfo for rootfolder.
        Dim fieldInfo As Reflection.FieldInfo = type.GetField("rootFolder", BindingFlags.NonPublic Or BindingFlags.Instance)

        If YesRadioButton.Checked Then
            Dim cDialog As DialogResult = Nothing
            cDialog = MessageBox.Show("Would you like to select a location in this computer or in a remote (network) computer?" & vbCr & vbCr & _
                                      "Click Yes to select local location" & vbCr & _
                                      "Click No to select a remote location", _
                                      "Local or Remote Location", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)

            If cDialog = Windows.Forms.DialogResult.Yes Then

                fld.RootFolder = Environment.SpecialFolder.MyComputer

            Else
                '' Now set the value for Folder Dialog using DirectCast
                '' 18 = Network Neighborhood is the root
                fieldInfo.SetValue(fld, DirectCast(18, Environment.SpecialFolder))
            End If

        Else
            '' Now set the value for Folder Dialog using DirectCast
            '' 18 = Network Neighborhood is the root
            fieldInfo.SetValue(fld, DirectCast(18, Environment.SpecialFolder))

        End If

        If fld.ShowDialog() = DialogResult.OK Then
            Me.pathTextBox.Focus()
            Me.pathTextBox.Text = fld.SelectedPath
            Me.SaveButton.Enabled = True
        Else
            '    Me.pathTextBox.Text = ""
            If Me.NoRadioButton.Checked Then

                If Not Me.pathTextBox.Text.StartsWith("\\") Then
                    Dim er As DialogResult = _
    MessageBox.Show("You have chosen a networked installation of " & My.Application.Info.ProductName & vbCr & _
                    "You must provide the server location of the 'Shared Resources' folder, " & vbCr & _
                    "eg: '\\Server\" & My.Application.Info.AssemblyName & " Shared Resources'" & vbCr & vbCr & _
                    "Click Retry to reset the folder location" & vbCr & _
                    "Click Cancel to close " & My.Application.Info.ProductName, _
                    "Invalid Path", MessageBoxButtons.RetryCancel, MessageBoxIcon.Exclamation)
                    If er = Windows.Forms.DialogResult.Retry Then Call ServerControls()

                End If

            End If

        End If
    End Sub

    Private Sub pathTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles pathTextBox.Leave

        If Me.pathTextBox.Text = "" Then Me.pathTextBox.Text = ex
        If Me.pathTextBox.ReadOnly = False Then Me.pathTextBox.ReadOnly = True

        If Me.SeveralRadioButton.Checked AndAlso Not (Me.YesRadioButton.Focused Or Me.OneRadioButton.Focused) Then

            If Not Me.pathTextBox.Text.StartsWith("\\") Then

                Me.SaveButton.Enabled = False
                Dim er As DialogResult = _
                    MessageBox.Show("You have chosen a networked installation of " & My.Application.Info.ProductName & vbCr & _
                                    "You must provide the server location of the 'Shared Resources' folder, " & vbCr & _
                                    "eg: '\\Server\" & My.Application.Info.AssemblyName & " Shared Resources'" & vbCr & vbCr & _
                                    "Click Retry to reset the folder location" & vbCr & _
                                    "Click Cancel to close " & My.Application.Info.ProductName, _
                                    "Invalid Path", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.pathTextBox.ReadOnly = False
                Me.pathTextBox.Focus()

                'If er = Windows.Forms.DialogResult.Retry Then Call ServerControls()

            Else

                Me.SaveButton.Enabled = True

            End If

        End If

    End Sub

    Private Sub pathTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pathTextBox.TextChanged

        Me.SaveButton.Enabled = True

        'If Me.pathTextBox.Text = "" Then

        '    Me.SaveButton.Enabled = False

        'Else

        'End If

        'Dim rst As DialogResult = _
        'MsgBox("Please select/create the folder for " & _
        '       My.Application.Info.AssemblyName & " Shared Resources" & vbCr & vbCr & _
        '       "Click OK to select folder" & vbCr & _
        '       "Click Cancel to close " & My.Application.Info.ProductName, _
        '    MsgBoxStyle.OkCancel, "Missing Resources Folder")
        'If rst = DialogResult.OK Then
        '    Call CheckServer()
        'Else
        '    foundDB = False
        'End If

        'If Me.pathTextBox.Text = ex Then Me.pathTextBox.Text = ""


    End Sub

End Class