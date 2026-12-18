Imports System.Windows.Forms
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Public Class AccountsReportsForm

    Dim TryPath As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

    Private Sub ReportsForm_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub ReportsForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub


    Private Sub AssetsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AssetsButton.Click

        Try

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub LiabilitiesButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LiabilitiesButton.Click

        Try

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub TrialBalanceButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TrialBalanceButton.Click

        Try

            rptDateSelectRlt = 0

            SelectDate.ShowDialog()

            If rptDateSelectRlt = 1 Then

                frmTrialBalance.Close()

                ''call the form with the report
                Call OpenChildForm(frmTrialBalance)

                MainMDI.StatusLabel.Text = "Trial Balance as from " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                MainMDI.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub IncomeStatementButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IncomeStatementButton.Click

        Try

            rptDateSelectRlt = 0

            SelectDate.ShowDialog()

            If rptDateSelectRlt = 1 Then

                frmPnLsingle.Close()

                ''call the form with the report
                Call OpenChildForm(frmPnLsingle)

                MainMDI.StatusLabel.Text = "Income Statement as from " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                MainMDI.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub BalanceSheetButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BalanceSheetButton.Click

        Try

            rptDateSelectRlt = 0

            SelectDate.ShowDialog()

            If rptDateSelectRlt = 1 Then

                frmBalanceSheet.Close()

                ''call the form with the report
                Call OpenChildForm(frmBalanceSheet)

                MainMDI.StatusLabel.Text = "Balance Sheet as from " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                MainMDI.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub CashFlowStatementButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashFlowStatementButton.Click

        Try

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub TaxStatementButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TaxStatementButton.Click

        Try

            rptDateSelectRlt = 0

            SelectDate.ShowDialog()

            If rptDateSelectRlt = 1 Then

                frmTaxStatement.Close()

                ''call the form with the report
                Call OpenChildForm(frmTaxStatement)

                MainMDI.StatusLabel.Text = "Tax Statement as from " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                MainMDI.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub AuditTrailButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AuditTrailButton.Click

        Try

            rptDateSelectRlt = 0

            SelectDate.ShowDialog()

            If rptDateSelectRlt = 1 Then

                frmAuditTrail.Close()

                ''call the form with the report
                Call OpenChildForm(frmAuditTrail)

                MainMDI.StatusLabel.Text = "Audit Trail as from " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                MainMDI.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub BudgetVarianceButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Try

            frmVarianceAnalysis.Close()
            Call OpenChildForm(frmVarianceAnalysis)

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

End Class