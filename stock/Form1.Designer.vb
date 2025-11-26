<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtcode = New System.Windows.Forms.TextBox()
        Me.Textqt = New System.Windows.Forms.TextBox()
        Me.Textprix = New System.Windows.Forms.TextBox()
        Me.txtdt = New System.Windows.Forms.TextBox()
        Me.btajout = New System.Windows.Forms.Button()
        Me.btefface = New System.Windows.Forms.Button()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Coral
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(71, 64)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(149, 33)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "code"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Coral
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(71, 114)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(149, 34)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "designation"
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Coral
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.SeaShell
        Me.Label3.Location = New System.Drawing.Point(71, 242)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(149, 29)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "quantite"
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Coral
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(71, 178)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(143, 33)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "prix"
        '
        'txtcode
        '
        Me.txtcode.Location = New System.Drawing.Point(214, 64)
        Me.txtcode.Multiline = True
        Me.txtcode.Name = "txtcode"
        Me.txtcode.Size = New System.Drawing.Size(269, 33)
        Me.txtcode.TabIndex = 4
        '
        'Textqt
        '
        Me.Textqt.Location = New System.Drawing.Point(214, 242)
        Me.Textqt.Multiline = True
        Me.Textqt.Name = "Textqt"
        Me.Textqt.Size = New System.Drawing.Size(269, 29)
        Me.Textqt.TabIndex = 5
        '
        'Textprix
        '
        Me.Textprix.Location = New System.Drawing.Point(214, 178)
        Me.Textprix.Multiline = True
        Me.Textprix.Name = "Textprix"
        Me.Textprix.Size = New System.Drawing.Size(269, 33)
        Me.Textprix.TabIndex = 6
        '
        'txtdt
        '
        Me.txtdt.Location = New System.Drawing.Point(214, 114)
        Me.txtdt.Multiline = True
        Me.txtdt.Name = "txtdt"
        Me.txtdt.Size = New System.Drawing.Size(269, 34)
        Me.txtdt.TabIndex = 7
        '
        'btajout
        '
        Me.btajout.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btajout.ForeColor = System.Drawing.Color.OrangeRed
        Me.btajout.Location = New System.Drawing.Point(621, 122)
        Me.btajout.Name = "btajout"
        Me.btajout.Size = New System.Drawing.Size(108, 57)
        Me.btajout.TabIndex = 8
        Me.btajout.Text = "ajouter"
        Me.btajout.UseVisualStyleBackColor = True
        '
        'btefface
        '
        Me.btefface.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btefface.ForeColor = System.Drawing.Color.OrangeRed
        Me.btefface.Location = New System.Drawing.Point(621, 185)
        Me.btefface.Name = "btefface"
        Me.btefface.Size = New System.Drawing.Size(108, 55)
        Me.btefface.TabIndex = 9
        Me.btefface.Text = "effacer"
        Me.btefface.UseVisualStyleBackColor = True
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btefface)
        Me.Controls.Add(Me.btajout)
        Me.Controls.Add(Me.txtdt)
        Me.Controls.Add(Me.Textprix)
        Me.Controls.Add(Me.Textqt)
        Me.Controls.Add(Me.txtcode)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.ForeColor = System.Drawing.Color.Honeydew
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtcode As TextBox
    Friend WithEvents Textqt As TextBox
    Friend WithEvents Textprix As TextBox
    Friend WithEvents txtdt As TextBox
    Friend WithEvents btajout As Button
    Friend WithEvents btefface As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider
End Class
