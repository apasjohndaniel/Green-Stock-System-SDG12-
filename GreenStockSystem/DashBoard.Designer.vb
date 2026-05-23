<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DashBoard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DashBoard))
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.btnDashboard = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.btnProducts = New System.Windows.Forms.Button()
        Me.btnReports = New System.Windows.Forms.Button()
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.lblDashboard = New System.Windows.Forms.Label()
        Me.lblProductstext = New System.Windows.Forms.Label()
        Me.lblLowStockstext = New System.Windows.Forms.Label()
        Me.pnlMain = New System.Windows.Forms.Panel()
        Me.lblLowStocks = New System.Windows.Forms.Label()
        Me.lblTotalProducts = New System.Windows.Forms.Label()
        Me.pnlLowStockstext = New System.Windows.Forms.Panel()
        Me.pnlTotalProducts = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.pnlSidebar.SuspendLayout()
        Me.pnlTop.SuspendLayout()
        Me.pnlMain.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.Color.DarkGreen
        Me.pnlSidebar.Controls.Add(Me.PictureBox1)
        Me.pnlSidebar.Controls.Add(Me.btnDashboard)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSidebar.Controls.Add(Me.btnProducts)
        Me.pnlSidebar.Controls.Add(Me.btnReports)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Margin = New System.Windows.Forms.Padding(4)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(220, 461)
        Me.pnlSidebar.TabIndex = 0
        '
        'btnDashboard
        '
        Me.btnDashboard.BackColor = System.Drawing.Color.ForestGreen
        Me.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDashboard.ForeColor = System.Drawing.Color.White
        Me.btnDashboard.Location = New System.Drawing.Point(13, 125)
        Me.btnDashboard.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Size = New System.Drawing.Size(200, 45)
        Me.btnDashboard.TabIndex = 9
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.ForestGreen
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.Location = New System.Drawing.Point(13, 354)
        Me.btnLogout.Margin = New System.Windows.Forms.Padding(4)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(200, 45)
        Me.btnLogout.TabIndex = 7
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'btnProducts
        '
        Me.btnProducts.BackColor = System.Drawing.Color.ForestGreen
        Me.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnProducts.ForeColor = System.Drawing.Color.White
        Me.btnProducts.Location = New System.Drawing.Point(13, 203)
        Me.btnProducts.Margin = New System.Windows.Forms.Padding(4)
        Me.btnProducts.Name = "btnProducts"
        Me.btnProducts.Size = New System.Drawing.Size(200, 45)
        Me.btnProducts.TabIndex = 5
        Me.btnProducts.Text = "Products"
        Me.btnProducts.UseVisualStyleBackColor = False
        '
        'btnReports
        '
        Me.btnReports.BackColor = System.Drawing.Color.ForestGreen
        Me.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReports.ForeColor = System.Drawing.Color.White
        Me.btnReports.Location = New System.Drawing.Point(13, 278)
        Me.btnReports.Margin = New System.Windows.Forms.Padding(4)
        Me.btnReports.Name = "btnReports"
        Me.btnReports.Size = New System.Drawing.Size(200, 45)
        Me.btnReports.TabIndex = 6
        Me.btnReports.Text = "Reports"
        Me.btnReports.UseVisualStyleBackColor = False
        '
        'pnlTop
        '
        Me.pnlTop.BackColor = System.Drawing.Color.ForestGreen
        Me.pnlTop.Controls.Add(Me.lblDashboard)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(220, 0)
        Me.pnlTop.Margin = New System.Windows.Forms.Padding(4)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New System.Drawing.Size(564, 70)
        Me.pnlTop.TabIndex = 1
        '
        'lblDashboard
        '
        Me.lblDashboard.AutoSize = True
        Me.lblDashboard.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDashboard.ForeColor = System.Drawing.Color.White
        Me.lblDashboard.Location = New System.Drawing.Point(98, 23)
        Me.lblDashboard.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblDashboard.Name = "lblDashboard"
        Me.lblDashboard.Size = New System.Drawing.Size(350, 34)
        Me.lblDashboard.TabIndex = 2
        Me.lblDashboard.Text = "GREENSTOCK DASHBOARD"
        '
        'lblProductstext
        '
        Me.lblProductstext.AutoSize = True
        Me.lblProductstext.Location = New System.Drawing.Point(304, 151)
        Me.lblProductstext.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblProductstext.Name = "lblProductstext"
        Me.lblProductstext.Size = New System.Drawing.Size(93, 17)
        Me.lblProductstext.TabIndex = 3
        Me.lblProductstext.Text = "TotalProducts"
        '
        'lblLowStockstext
        '
        Me.lblLowStockstext.AutoSize = True
        Me.lblLowStockstext.Location = New System.Drawing.Point(612, 151)
        Me.lblLowStockstext.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblLowStockstext.Name = "lblLowStockstext"
        Me.lblLowStockstext.Size = New System.Drawing.Size(72, 17)
        Me.lblLowStockstext.TabIndex = 4
        Me.lblLowStockstext.Text = "LowStocks"
        '
        'pnlMain
        '
        Me.pnlMain.AutoSize = True
        Me.pnlMain.BackColor = System.Drawing.Color.WhiteSmoke
        Me.pnlMain.Controls.Add(Me.lblLowStocks)
        Me.pnlMain.Controls.Add(Me.lblTotalProducts)
        Me.pnlMain.Controls.Add(Me.pnlLowStockstext)
        Me.pnlMain.Controls.Add(Me.pnlTotalProducts)
        Me.pnlMain.Controls.Add(Me.Panel1)
        Me.pnlMain.Controls.Add(Me.lblProductstext)
        Me.pnlMain.Controls.Add(Me.lblLowStockstext)
        Me.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMain.Location = New System.Drawing.Point(0, 0)
        Me.pnlMain.Margin = New System.Windows.Forms.Padding(4)
        Me.pnlMain.Name = "pnlMain"
        Me.pnlMain.Size = New System.Drawing.Size(784, 461)
        Me.pnlMain.TabIndex = 5
        '
        'lblLowStocks
        '
        Me.lblLowStocks.AutoSize = True
        Me.lblLowStocks.Location = New System.Drawing.Point(638, 168)
        Me.lblLowStocks.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblLowStocks.Name = "lblLowStocks"
        Me.lblLowStocks.Size = New System.Drawing.Size(15, 17)
        Me.lblLowStocks.TabIndex = 9
        Me.lblLowStocks.Text = "0"
        '
        'lblTotalProducts
        '
        Me.lblTotalProducts.AutoSize = True
        Me.lblTotalProducts.Location = New System.Drawing.Point(341, 168)
        Me.lblTotalProducts.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTotalProducts.Name = "lblTotalProducts"
        Me.lblTotalProducts.Size = New System.Drawing.Size(15, 17)
        Me.lblTotalProducts.TabIndex = 8
        Me.lblTotalProducts.Text = "0"
        '
        'pnlLowStockstext
        '
        Me.pnlLowStockstext.BackColor = System.Drawing.Color.OrangeRed
        Me.pnlLowStockstext.Location = New System.Drawing.Point(522, 185)
        Me.pnlLowStockstext.Name = "pnlLowStockstext"
        Me.pnlLowStockstext.Size = New System.Drawing.Size(250, 120)
        Me.pnlLowStockstext.TabIndex = 7
        '
        'pnlTotalProducts
        '
        Me.pnlTotalProducts.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.pnlTotalProducts.Location = New System.Drawing.Point(233, 185)
        Me.pnlTotalProducts.Name = "pnlTotalProducts"
        Me.pnlTotalProducts.Size = New System.Drawing.Size(250, 120)
        Me.pnlTotalProducts.TabIndex = 6
        '
        'Panel1
        '
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(200, 100)
        Me.Panel1.TabIndex = 5
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(48, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(121, 103)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 10
        Me.PictureBox1.TabStop = False
        '
        'DashBoard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(784, 461)
        Me.Controls.Add(Me.pnlTop)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.pnlMain)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "DashBoard"
        Me.Text = "GreenStock DashBoard"
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.pnlMain.ResumeLayout(False)
        Me.pnlMain.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents pnlTop As Panel
    Friend WithEvents lblDashboard As Label
    Friend WithEvents lblProductstext As Label
    Friend WithEvents lblLowStockstext As Label
    Friend WithEvents btnProducts As Button
    Friend WithEvents btnReports As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents pnlMain As Panel
    Friend WithEvents pnlLowStockstext As Panel
    Friend WithEvents pnlTotalProducts As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTotalProducts As Label
    Friend WithEvents lblLowStocks As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
