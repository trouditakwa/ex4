<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        txtphn = New TextBox()
        txtph = New TextBox()
        btn2 = New Button()
        btn1 = New Button()
        btn3 = New Button()
        btn5 = New Button()
        btn4 = New Button()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(91, 50)
        Label1.Name = "Label1"
        Label1.Size = New Size(194, 28)
        Label1.TabIndex = 0
        Label1.Text = "Analyse d'une chaine"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(104, 97)
        Label2.Name = "Label2"
        Label2.Size = New Size(129, 20)
        Label2.TabIndex = 1
        Label2.Text = "Entrez une phrase:"
        ' 
        ' txtphn
        ' 
        txtphn.Location = New Point(263, 259)
        txtphn.Name = "txtphn"
        txtphn.Size = New Size(220, 27)
        txtphn.TabIndex = 2
        ' 
        ' txtph
        ' 
        txtph.Location = New Point(263, 90)
        txtph.Name = "txtph"
        txtph.Size = New Size(232, 27)
        txtph.TabIndex = 3
        ' 
        ' btn2
        ' 
        btn2.Location = New Point(274, 144)
        btn2.Name = "btn2"
        btn2.Size = New Size(94, 29)
        btn2.TabIndex = 4
        btn2.Text = "miniscule"
        btn2.UseVisualStyleBackColor = True
        ' 
        ' btn1
        ' 
        btn1.Location = New Point(139, 144)
        btn1.Name = "btn1"
        btn1.Size = New Size(94, 29)
        btn1.TabIndex = 5
        btn1.Text = "majuscule"
        btn1.UseVisualStyleBackColor = True
        ' 
        ' btn3
        ' 
        btn3.Location = New Point(427, 144)
        btn3.Name = "btn3"
        btn3.Size = New Size(94, 29)
        btn3.TabIndex = 6
        btn3.Text = "longeur"
        btn3.UseVisualStyleBackColor = True
        ' 
        ' btn5
        ' 
        btn5.Location = New Point(337, 199)
        btn5.Name = "btn5"
        btn5.Size = New Size(94, 29)
        btn5.TabIndex = 7
        btn5.Text = "découper"
        btn5.UseVisualStyleBackColor = True
        ' 
        ' btn4
        ' 
        btn4.Location = New Point(205, 199)
        btn4.Name = "btn4"
        btn4.Size = New Size(94, 29)
        btn4.TabIndex = 8
        btn4.Text = "remplacer"
        btn4.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(116, 262)
        Label3.Name = "Label3"
        Label3.Size = New Size(65, 20)
        Label3.TabIndex = 9
        Label3.Text = "Résultat:"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label3)
        Controls.Add(btn4)
        Controls.Add(btn5)
        Controls.Add(btn3)
        Controls.Add(btn1)
        Controls.Add(btn2)
        Controls.Add(txtph)
        Controls.Add(txtphn)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtphn As TextBox
    Friend WithEvents txtph As TextBox
    Friend WithEvents btn2 As Button
    Friend WithEvents btn1 As Button
    Friend WithEvents btn3 As Button
    Friend WithEvents btn5 As Button
    Friend WithEvents btn4 As Button
    Friend WithEvents Label3 As Label

End Class
