Imports System.Text.RegularExpressions
Imports Microsoft.Office.Interop.Word
Imports Microsoft.Win32

Public Class ThisAddIn

    Private Sub ThisAddIn_Startup() Handles Me.Startup
        ' Kiểm tra bản mới chạy nền, 30 giây sau khi mở Word, mỗi ngày một lần.
        HenKiemTraKhiKhoiDong()
    End Sub

    ' Soát lỗi trước khi in (xem SoatLoi.vb). Có lỗi thì hỏi "In tiếp" hay "Dừng in để sửa";
    ' lỗi trong lúc soát không bao giờ chặn việc in.
    Private Sub Application_DocumentBeforePrint(Doc As Document, ByRef Cancel As Boolean) Handles Application.DocumentBeforePrint
        SoatKhiInVanBan(Doc, Cancel)
    End Sub

End Class

Module RegistryHelper
    Private ReadOnly CompanyName As String = "YourCompanyName" ' Replace with your actual company name
    Private ReadOnly AddInName As String = "YourWordAddInName" ' Replace with your add-in's name

    Private ReadOnly BaseRegistryPath As String = $"Software\{CompanyName}\{AddInName}"

    ''' <summary>
    ''' Reads a string value from the HKEY_CURRENT_USER registry for this add-in.
    ''' </summary>
    ''' <param name="keyName">The name of the registry key.</param>
    ''' <param name="defaultValue">The value to return if the key is not found.</param>
    ''' <returns>The string value from the registry or the default value.</returns>
    Public Function GetRegistrySetting(keyName As String, defaultValue As String) As String
        Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(BaseRegistryPath)
            If key IsNot Nothing Then
                Return key.GetValue(keyName, defaultValue)?.ToString() ' Using ?.ToString() to handle null if value is null
            Else
                Return defaultValue
            End If
        End Using
    End Function

    ''' <summary>
    ''' Reads a boolean value from the HKEY_CURRENT_USER registry for this add-in.
    ''' </summary>
    ''' <param name="keyName">The name of the registry key.</param>
    ''' <param name="defaultValue">The value to return if the key is not found.</param>
    ''' <returns>The boolean value from the registry or the default value.</returns>
    Public Function GetRegistrySetting(keyName As String, defaultValue As Boolean) As Boolean
        Dim value As Object = Nothing
        Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(BaseRegistryPath)
            If key IsNot Nothing Then
                value = key.GetValue(keyName, Nothing)
            End If
        End Using

        If value IsNot Nothing AndAlso Boolean.TryParse(value.ToString(), defaultValue) Then
            Return defaultValue
        End If
        Return defaultValue
    End Function


    ''' <summary>
    ''' Writes a string value to the HKEY_CURRENT_USER registry for this add-in.
    ''' </summary>
    ''' <param name="keyName">The name of the registry key.</param>
    ''' <param name="value">The string value to write.</param>
    Public Sub SetRegistrySetting(keyName As String, value As String)
        Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(BaseRegistryPath) ' Creates the key if it doesn't exist
            key.SetValue(keyName, value)
        End Using
    End Sub

    ''' <summary>
    ''' Writes a boolean value to the HKEY_CURRENT_USER registry for this add-in.
    ''' </summary>
    ''' <param name="keyName">The name of the registry key.</param>
    ''' <param name="value">The boolean value to write.</param>
    Public Sub SetRegistrySetting(keyName As String, value As Boolean)
        Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(BaseRegistryPath)
            key.SetValue(keyName, value.ToString()) ' Store boolean as string
        End Using
    End Sub
End Module
Module CcvSettings
    ' Danh sách công chứng viên, mỗi tên một dòng, lưu trong registry của người dùng.
    Private Const RegKeyCcvList As String = "CcvList"

    Public Function LoadCcvNames() As List(Of String)
        Dim raw As String = RegistryHelper.GetRegistrySetting(RegKeyCcvList, "")
        If raw Is Nothing Then Return New List(Of String)
        Return CleanCcvNames(raw.Split({vbCrLf, vbLf, vbCr}, StringSplitOptions.RemoveEmptyEntries))
    End Function

    Public Sub SaveCcvNames(names As IEnumerable(Of String))
        RegistryHelper.SetRegistrySetting(RegKeyCcvList, String.Join(vbLf, CleanCcvNames(names)))
    End Sub

    ' Bỏ dòng trống, khoảng trắng thừa và tên trùng; giữ nguyên thứ tự.
    Private Function CleanCcvNames(names As IEnumerable(Of String)) As List(Of String)
        Return names.Select(Function(n) Regex.Replace(n, "\s+", " ").Trim()) _
                    .Where(Function(n) n <> "") _
                    .Distinct() _
                    .ToList()
    End Function
End Module
Module SharedFunction
    Public Function NumtoStr(strIn As String) As String

        Dim sc() As String = {"không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín", "mười", "lăm"}
        Dim a As Integer, b As Integer, C As Integer, k As Integer
        Dim s1 As String, s2 As String, s3 As String, mns As String

        Dim iResult As String = ""

        Dim instrNum As Double = Double.Parse(strIn)
        Dim strInFormated As String

        a = Len(strIn)
        If (a Mod 3) <> 0 Then
            C = (a \ 3 + 1) * 3
            strInFormated = instrNum.ToString(StrDup(C, "0"))
        Else
            strInFormated = instrNum.ToString(StrDup(a, "0"))
        End If

        C = Len(strInFormated) / 3
        k = 0

        For i = C To 1 Step -1

            b = i * 3 - 2
            k += 1

            mns = Mid(strInFormated, b, 3)
            s1 = Mid(mns, 1, 1) : s2 = Mid(mns, 2, 1) : s3 = Mid(mns, 3, 1)

            Select Case k
                Case 1 : If (i <> C) Then iResult = "tỷ " & Trim(iResult)
                Case 2 : If mns <> "000" Then iResult = "nghìn " & Trim(iResult)
                Case 3 : If mns <> "000" Then iResult = "triệu " & Trim(iResult)
            End Select

            Select Case Integer.Parse(s3)
                Case 0
                Case 5
                    Select Case Integer.Parse(s2)
                        Case 0 : iResult = "năm " & Trim(iResult)
                        Case Else : iResult = "lăm " & Trim(iResult)
                    End Select
                Case 1
                    Select Case Integer.Parse(s2)
                        Case 0, 1 : iResult = "một " & Trim(iResult)
                        Case Else : iResult = "mốt " & Trim(iResult)
                    End Select
                Case Else
                    iResult = sc(s3) & Space(1) & Trim(iResult)
            End Select

            Select Case Integer.Parse(s2)
                Case 0
                    Select Case Integer.Parse(s3)
                        Case Is <> 0
                            Select Case i
                                Case 1 : Select Case Integer.Parse(s1) : Case 0 : Case Else : iResult = "lẻ " & Trim(iResult) : End Select
                                Case Else : iResult = "lẻ " & Trim(iResult)
                            End Select
                    End Select
                Case 1 : iResult = "mười " & Trim(iResult)
                Case Else : iResult = sc(s2) & " mươi " & Trim(iResult)
            End Select

            Select Case Integer.Parse(s1)
                Case 0
                    If (Mid(strInFormated, 1, b)) <> 0 And (s2 <> 0 Or s3 <> 0) Then iResult = "không trăm " & Trim(iResult)
                Case Else
                    iResult = sc(s1) & " trăm " & Trim(iResult)
            End Select

            If k = 3 Then k = 0

        Next i

        Return iResult
    End Function
    Public Function RemoveSpace(strIn As String) As String
        RemoveSpace = Regex.Replace(strIn, "\s+", "")
    End Function
    Public Function SearchDocRegexs(regexes As List(Of Regex)) As Integer
        Dim findcount As Integer = 0
        'Dim oRx As New Regex(inPattern, RegexOptions.IgnoreCase = IgnoreCase)
        Dim ActiveDocument As Word.Document = Globals.ThisAddIn.Application.ActiveDocument

        Dim paragraph As Word.Paragraph
        For Each paragraph In ActiveDocument.Paragraphs
            If CheckMultiplePatterns(paragraph.Range.Text, regexes) Then
                paragraph.Range.Select()
                findcount += 1
            End If
        Next

        Return findcount
    End Function
    Public Function CheckMultiplePatterns(inputText As String, regexes As List(Of Regex)) As Boolean
        If inputText = "" Then Return False

        For Each regex As Regex In regexes
            If Not regex.IsMatch(inputText) Then
                Return False
            End If
        Next
        Return True
    End Function
    Public Function CalculateExactDateDifference(startDate As DateTime, endDate As DateTime) As String
        Dim years As Integer = endDate.Year - startDate.Year
        Dim months As Integer = endDate.Month - startDate.Month
        Dim days As Integer = endDate.Day - startDate.Day

        ' Adjust the year, month, and day values based on the actual number of days in each month and the leap year.
        If days < 0 Then
            days += DateTime.DaysInMonth(endDate.Year, endDate.Month)
            months -= 1
        End If
        If months < 0 Then
            months += 12
            years -= 1
        End If
        Return years & " năm " & months & " tháng " & days & " ngày"
        ' Display the results.
    End Function

End Module
