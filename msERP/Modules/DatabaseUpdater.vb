Imports System.Data.OleDb
Imports System.IO

Public Class DatabaseUpdater

    ' Database path - change this to your actual file path
    Private Const DB_PATH As String = "D:\1. PROJECTS\1. PROJECTS\5. Church Manager\msERP\bin\Debug\AppData\Accounts.accdb"



    Public Sub UpdateAllApprovedStatus()
        ' Step 1: Clear any existing lock file
        ClearLockFile(DB_PATH)

        ' Step 2: Attempt update with exclusive access
        Dim success As Boolean = False
        Dim attempts As Integer = 0
        Dim maxAttempts As Integer = 3

        While Not success AndAlso attempts < maxAttempts
            attempts += 1
            success = TryUpdateDatabase(attempts = maxAttempts)

            If Not success AndAlso attempts < maxAttempts Then
                System.Threading.Thread.Sleep(1000) ' Wait 1 second before retry
            End If
        End While
    End Sub

    Private Sub ClearLockFile(ByVal dbPath As String)
        Try
            Dim lockFile As String = Path.ChangeExtension(dbPath, ".laccdb")
            If File.Exists(lockFile) Then
                File.Delete(lockFile)
            End If
        Catch ex As Exception
            ' Lock file couldn't be cleared - we'll try anyway
            Debug.WriteLine("Warning: Could not clear lock file - " & ex.Message)
        End Try
    End Sub

    Private Function TryUpdateDatabase(ByVal isFinalAttempt As Boolean) As Boolean
        Dim connectionString As String = GetConString()


        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Using cmd As New OleDbCommand("UPDATE ActPosting SET [Approved] = True", conn)
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    MessageBox.Show("Successfully updated {rowsAffected} records.", "Update Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return True
                End Using
            End Using

        Catch ex As Exception
            If isFinalAttempt Then
                MessageBox.Show("Failed to update after multiple attempts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            Return False
        End Try
    End Function
End Class