
Public Class ProjectDialog

    Private _projectID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property ProjectID() As Integer
        Get
            Return _projectID
        End Get
        Set(ByVal value As Integer)
            _projectID = value
        End Set

    End Property

#End Region

    Dim _fromAnotherForm As String = ""

    Public Property FromAnotherForm() As String
        Get
            Return _fromAnotherForm
        End Get
        Set(ByVal value As String)
            _fromAnotherForm = value
        End Set
    End Property

    Private Sub ProjectDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub ProjectDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ProjectTableAdapter.Fill(Me.MyDataSet.Project)


        If _projectID > 0 Then

            'tableadapter to refill the dialog fields
            Me.ProjectTableAdapter.Fill(Me.MyDataSet.Project)

            With Me.ProjectBindingSource
                .DataSource = MyDataSet
                .DataMember = "Project"
                .Filter = "ProjectID = " & _projectID.ToString()
                .ResetBindings(True)
            End With

        End If


    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.ProjectTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Project"
            Me.ProjectTextBox.Focus()
            Exit Sub
        End If

        Dim ProjectRow As MainDataSet.ProjectRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _projectID = 0
        End If

        'check if it is a new record or edit
        If _projectID = 0 Then 'new record
            ProjectRow = MyDataSet.Project.NewProjectRow()

            With ProjectRow

                .Project = Me.ProjectTextBox.Text
                .ProjectCode = Me.ProjectCodeTextBox.Text
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.Project.AddProjectRow(ProjectRow)

            Try
                rowsAffected = Me.ProjectTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Project: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            ProjectRow = MyDataSet.Project.FindByProjectID(_projectID)

            With ProjectRow

                .BeginEdit()

                .Project = Me.ProjectTextBox.Text
                .ProjectCode = Me.ProjectCodeTextBox.Text
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()

            End With

            Try
                rowsAffected = Me.ProjectTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Project: " & ex.Message)
            End Try

        End If

        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

    Private Sub ProjectTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProjectTextBox.TextChanged

        MainMDI.StatusLabel.Text = "Ready"

    End Sub
End Class