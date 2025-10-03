Public Class Form1

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        ' خروج 
        x = " هل تريد الخروج من المشروع ؟  "
        y = "تحذير  "
        k = MsgBox(x, MsgBoxStyle.YesNo + MsgBoxStyle.Critical +
            MsgBoxStyle.MsgBoxRight, y)
        If k = 6 Then End

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub


    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        'الشمروع حول 
        w = Chr(13) + Chr(10)
        x = " جامعة الملك سعود " + w
        x = x + "  مركز التدريب لخدمة المجتمع " + w
        x = x + " دبلوم الحاسب الالي " + w
        x = x + " اعداد الاستاذ حذيفة عبدالرحمن " + w
        x = x + "   للعام الدراسي 1442هه "
        y = " حول المشروع "
        MsgBox(x, MsgBoxStyle.Information + MsgBoxStyle.MsgBoxRight, y)
    End Sub


    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        ' صندوق ادخال الالوان  
        i = InputBox("15 الرجاء ادخال عدد بين الصفر و ", " صندوق الادخال ")
        'الاجراء من الخروج 
        If i >= 0 And i <= 15 Then
            Me.BackColor = System.Drawing.ColorTranslator.FromOle(QBColor(Val(i)))
        Else
            MsgBox(" الادخال الخاطئ ", , "تنبية  ")
        End If

    End Sub


    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        ' الالوان العشوائية  
        Randomize()
        Me.BackColor = System.Drawing.ColorTranslator.FromOle(RGB(Rnd() *
                  255, Rnd() * 255, Rnd() * 255))

    End Sub


    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        ' الكتابة على عدة اسطر  
        w = Chr(13) + Chr(10)
        TextBox1.Text = " الحمدلله " + w + "  رب العالمين "
        Label1.Text = " الحمدلله " + w + " رب العالمين"

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub
End Class
