Public Class frmReportes
    Private Sub btnMostrarReporte_Click(sender As Object, e As EventArgs) Handles btnMostrarReporte.Click
        If rbClientes.Checked Then
            Dim reporte As New RepoorteCliente()
            reporte.MdiParent = Me.MdiParent ' importante: usamos el mismo MDI
            AddHandler reporte.FormClosed, Sub(s, args) Me.Show()
            Me.Hide()
            reporte.Show()

        ElseIf rbVendedores.Checked Then
            Dim reporte As New ReporteVendedor()
            reporte.MdiParent = Me.MdiParent
            AddHandler reporte.FormClosed, Sub(s, args) Me.Show()
            Me.Hide()
            reporte.Show()

        ElseIf rbProductos.Checked Then
            Dim reporte As New ReporteProducto()
            reporte.MdiParent = Me.MdiParent
            AddHandler reporte.FormClosed, Sub(s, args) Me.Show()
            Me.Hide()
            reporte.Show()

        Else
            MessageBox.Show("Por favor selecciona una opción de reporte.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub frmReportes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Estilo general
        Me.BackColor = Color.White
        Me.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        Me.Text = "Reportes del sistema"

        ' Título decorativo
        lblTitulo.Text = "📊 GENERADOR DE REPORTES"
        lblTitulo.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitulo.ForeColor = Color.FromArgb(33, 37, 41)
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter
        lblTitulo.Dock = DockStyle.Top
        lblTitulo.Height = 60



        ' GroupBox
        GroupBox1.BackColor = Color.WhiteSmoke
        GroupBox1.ForeColor = Color.Black
        GroupBox1.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        GroupBox1.Text = "Seleccione una opción de reporte"
        GroupBox1.Padding = New Padding(10)

        ' Estilo de radios
        EstilizarRadioButton(rbClientes)
        EstilizarRadioButton(rbVendedores)
        EstilizarRadioButton(rbProductos)

        ' Botón
        EstilizarBoton(btnMostrarReporte, Color.FromArgb(0, 123, 255)) ' Bootstrap primary
        btnMostrarReporte.Text = "📄 Mostrar Reporte"
        btnMostrarReporte.Width = 180
        btnMostrarReporte.Height = 40

    End Sub

    Private Sub EstilizarBoton(boton As Button, colorFondo As Color)
        boton.BackColor = colorFondo
        boton.FlatStyle = FlatStyle.Flat
        boton.FlatAppearance.BorderSize = 0
        boton.ForeColor = Color.White
        boton.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        boton.Cursor = Cursors.Hand
    End Sub

    Private Sub EstilizarRadioButton(radio As RadioButton)
        radio.ForeColor = Color.FromArgb(33, 37, 41)
        radio.Font = New Font("Segoe UI", 10)
        radio.AutoSize = True
    End Sub
End Class