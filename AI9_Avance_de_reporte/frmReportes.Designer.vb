<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReportes
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.rbClientes = New System.Windows.Forms.RadioButton()
        Me.rbVendedores = New System.Windows.Forms.RadioButton()
        Me.rbProductos = New System.Windows.Forms.RadioButton()
        Me.btnMostrarReporte = New System.Windows.Forms.Button()
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rbProductos)
        Me.GroupBox1.Controls.Add(Me.rbVendedores)
        Me.GroupBox1.Controls.Add(Me.rbClientes)
        Me.GroupBox1.Location = New System.Drawing.Point(42, 52)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(393, 103)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Seleccione el reporte"
        '
        'rbClientes
        '
        Me.rbClientes.AutoSize = True
        Me.rbClientes.Location = New System.Drawing.Point(24, 35)
        Me.rbClientes.Name = "rbClientes"
        Me.rbClientes.Size = New System.Drawing.Size(62, 17)
        Me.rbClientes.TabIndex = 0
        Me.rbClientes.TabStop = True
        Me.rbClientes.Text = "Clientes"
        Me.rbClientes.UseVisualStyleBackColor = True
        '
        'rbVendedores
        '
        Me.rbVendedores.AutoSize = True
        Me.rbVendedores.Location = New System.Drawing.Point(140, 35)
        Me.rbVendedores.Name = "rbVendedores"
        Me.rbVendedores.Size = New System.Drawing.Size(82, 17)
        Me.rbVendedores.TabIndex = 1
        Me.rbVendedores.TabStop = True
        Me.rbVendedores.Text = "Vendedores"
        Me.rbVendedores.UseVisualStyleBackColor = True
        '
        'rbProductos
        '
        Me.rbProductos.AutoSize = True
        Me.rbProductos.Location = New System.Drawing.Point(267, 35)
        Me.rbProductos.Name = "rbProductos"
        Me.rbProductos.Size = New System.Drawing.Size(73, 17)
        Me.rbProductos.TabIndex = 2
        Me.rbProductos.TabStop = True
        Me.rbProductos.Text = "Productos"
        Me.rbProductos.UseVisualStyleBackColor = True
        '
        'btnMostrarReporte
        '
        Me.btnMostrarReporte.Location = New System.Drawing.Point(81, 187)
        Me.btnMostrarReporte.Name = "btnMostrarReporte"
        Me.btnMostrarReporte.Size = New System.Drawing.Size(103, 30)
        Me.btnMostrarReporte.TabIndex = 1
        Me.btnMostrarReporte.Text = "Mostrar Reporte"
        Me.btnMostrarReporte.UseVisualStyleBackColor = True
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Location = New System.Drawing.Point(57, 21)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(39, 13)
        Me.lblTitulo.TabIndex = 2
        Me.lblTitulo.Text = "Label1"
        '
        'frmReportes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblTitulo)
        Me.Controls.Add(Me.btnMostrarReporte)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmReportes"
        Me.Text = "frmReportes"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rbProductos As RadioButton
    Friend WithEvents rbVendedores As RadioButton
    Friend WithEvents rbClientes As RadioButton
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnMostrarReporte As Button
    Friend WithEvents lblTitulo As Label
End Class
