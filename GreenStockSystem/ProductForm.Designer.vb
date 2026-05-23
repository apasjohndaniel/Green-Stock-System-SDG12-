<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ProductForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.LProductname = New System.Windows.Forms.Label()
        Me.LPrice = New System.Windows.Forms.Label()
        Me.LCategory = New System.Windows.Forms.Label()
        Me.numQuantity = New System.Windows.Forms.NumericUpDown()
        Me.dtpExpiration = New System.Windows.Forms.DateTimePicker()
        Me.dgvProducts = New System.Windows.Forms.DataGridView()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnLoad = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.LExpiration = New System.Windows.Forms.Label()
        Me.LQuantity = New System.Windows.Forms.Label()
        Me.txtProduct = New System.Windows.Forms.TextBox()
        Me.txtCategory = New System.Windows.Forms.TextBox()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.pnlLeft = New System.Windows.Forms.Panel()
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.txtSearchbox = New System.Windows.Forms.TextBox()
        Me.btnsearch = New System.Windows.Forms.Button()
        CType(Me.numQuantity, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvProducts, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlLeft.SuspendLayout()
        Me.pnlTop.SuspendLayout()
        Me.SuspendLayout()
        '
        'LProductname
        '
        Me.LProductname.AutoSize = True
        Me.LProductname.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LProductname.ForeColor = System.Drawing.Color.White
        Me.LProductname.Location = New System.Drawing.Point(10, 72)
        Me.LProductname.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LProductname.Name = "LProductname"
        Me.LProductname.Size = New System.Drawing.Size(90, 17)
        Me.LProductname.TabIndex = 0
        Me.LProductname.Text = "Product Name:"
        '
        'LPrice
        '
        Me.LPrice.AutoSize = True
        Me.LPrice.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LPrice.ForeColor = System.Drawing.Color.White
        Me.LPrice.Location = New System.Drawing.Point(13, 172)
        Me.LPrice.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LPrice.Name = "LPrice"
        Me.LPrice.Size = New System.Drawing.Size(39, 17)
        Me.LPrice.TabIndex = 1
        Me.LPrice.Text = "Price:"
        '
        'LCategory
        '
        Me.LCategory.AutoSize = True
        Me.LCategory.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LCategory.ForeColor = System.Drawing.Color.White
        Me.LCategory.Location = New System.Drawing.Point(13, 122)
        Me.LCategory.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LCategory.Name = "LCategory"
        Me.LCategory.Size = New System.Drawing.Size(60, 17)
        Me.LCategory.TabIndex = 2
        Me.LCategory.Text = "Category:"
        '
        'numQuantity
        '
        Me.numQuantity.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.numQuantity.Location = New System.Drawing.Point(13, 243)
        Me.numQuantity.Margin = New System.Windows.Forms.Padding(4)
        Me.numQuantity.Name = "numQuantity"
        Me.numQuantity.Size = New System.Drawing.Size(140, 22)
        Me.numQuantity.TabIndex = 3
        '
        'dtpExpiration
        '
        Me.dtpExpiration.Location = New System.Drawing.Point(13, 290)
        Me.dtpExpiration.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpExpiration.Name = "dtpExpiration"
        Me.dtpExpiration.Size = New System.Drawing.Size(213, 25)
        Me.dtpExpiration.TabIndex = 4
        '
        'dgvProducts
        '
        Me.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvProducts.Location = New System.Drawing.Point(242, 58)
        Me.dgvProducts.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvProducts.Name = "dgvProducts"
        Me.dgvProducts.Size = New System.Drawing.Size(531, 396)
        Me.dgvProducts.TabIndex = 5
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.Green
        Me.btnSave.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(19, 329)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(90, 35)
        Me.btnSave.TabIndex = 6
        Me.btnSave.Text = "SAVE"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnLoad
        '
        Me.btnLoad.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnLoad.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoad.ForeColor = System.Drawing.Color.White
        Me.btnLoad.Location = New System.Drawing.Point(19, 373)
        Me.btnLoad.Margin = New System.Windows.Forms.Padding(4)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(90, 35)
        Me.btnLoad.TabIndex = 7
        Me.btnLoad.Text = "LOAD"
        Me.btnLoad.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.Red
        Me.btnDelete.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(73, 417)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(90, 35)
        Me.btnDelete.TabIndex = 8
        Me.btnDelete.Text = "DELETE"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'LExpiration
        '
        Me.LExpiration.AutoSize = True
        Me.LExpiration.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LExpiration.ForeColor = System.Drawing.Color.White
        Me.LExpiration.Location = New System.Drawing.Point(13, 269)
        Me.LExpiration.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LExpiration.Name = "LExpiration"
        Me.LExpiration.Size = New System.Drawing.Size(65, 17)
        Me.LExpiration.TabIndex = 9
        Me.LExpiration.Text = "Expiration:"
        '
        'LQuantity
        '
        Me.LQuantity.AutoSize = True
        Me.LQuantity.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LQuantity.ForeColor = System.Drawing.Color.White
        Me.LQuantity.Location = New System.Drawing.Point(13, 222)
        Me.LQuantity.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LQuantity.Name = "LQuantity"
        Me.LQuantity.Size = New System.Drawing.Size(56, 17)
        Me.LQuantity.TabIndex = 10
        Me.LQuantity.Text = "Quantity:"
        '
        'txtProduct
        '
        Me.txtProduct.Location = New System.Drawing.Point(13, 93)
        Me.txtProduct.Margin = New System.Windows.Forms.Padding(4)
        Me.txtProduct.Name = "txtProduct"
        Me.txtProduct.Size = New System.Drawing.Size(213, 25)
        Me.txtProduct.TabIndex = 12
        '
        'txtCategory
        '
        Me.txtCategory.Location = New System.Drawing.Point(13, 143)
        Me.txtCategory.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCategory.Name = "txtCategory"
        Me.txtCategory.Size = New System.Drawing.Size(213, 25)
        Me.txtCategory.TabIndex = 13
        '
        'txtPrice
        '
        Me.txtPrice.Location = New System.Drawing.Point(13, 193)
        Me.txtPrice.Margin = New System.Windows.Forms.Padding(4)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(140, 25)
        Me.txtPrice.TabIndex = 14
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.Blue
        Me.btnUpdate.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.ForeColor = System.Drawing.Color.White
        Me.btnUpdate.Location = New System.Drawing.Point(124, 373)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(4)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(90, 35)
        Me.btnUpdate.TabIndex = 15
        Me.btnUpdate.Text = "UPDATE"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(10, 2)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(192, 68)
        Me.Label2.TabIndex = 19
        Me.Label2.Text = "PRODUCT " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "INFORMATION"
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Silver
        Me.btnClear.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.Location = New System.Drawing.Point(124, 329)
        Me.btnClear.Margin = New System.Windows.Forms.Padding(4)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(90, 35)
        Me.btnClear.TabIndex = 21
        Me.btnClear.Text = "CLEAR"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'pnlLeft
        '
        Me.pnlLeft.BackColor = System.Drawing.Color.DarkGreen
        Me.pnlLeft.Controls.Add(Me.Label2)
        Me.pnlLeft.Controls.Add(Me.btnDelete)
        Me.pnlLeft.Controls.Add(Me.numQuantity)
        Me.pnlLeft.Controls.Add(Me.btnUpdate)
        Me.pnlLeft.Controls.Add(Me.btnClear)
        Me.pnlLeft.Controls.Add(Me.txtProduct)
        Me.pnlLeft.Controls.Add(Me.btnLoad)
        Me.pnlLeft.Controls.Add(Me.LProductname)
        Me.pnlLeft.Controls.Add(Me.btnSave)
        Me.pnlLeft.Controls.Add(Me.LCategory)
        Me.pnlLeft.Controls.Add(Me.LExpiration)
        Me.pnlLeft.Controls.Add(Me.LQuantity)
        Me.pnlLeft.Controls.Add(Me.txtPrice)
        Me.pnlLeft.Controls.Add(Me.txtCategory)
        Me.pnlLeft.Controls.Add(Me.dtpExpiration)
        Me.pnlLeft.Controls.Add(Me.LPrice)
        Me.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlLeft.Location = New System.Drawing.Point(0, 0)
        Me.pnlLeft.Name = "pnlLeft"
        Me.pnlLeft.Size = New System.Drawing.Size(230, 461)
        Me.pnlLeft.TabIndex = 22
        '
        'pnlTop
        '
        Me.pnlTop.BackColor = System.Drawing.Color.ForestGreen
        Me.pnlTop.Controls.Add(Me.lblSearch)
        Me.pnlTop.Controls.Add(Me.txtSearchbox)
        Me.pnlTop.Controls.Add(Me.btnsearch)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(230, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New System.Drawing.Size(554, 51)
        Me.pnlTop.TabIndex = 23
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSearch.ForeColor = System.Drawing.Color.White
        Me.lblSearch.Location = New System.Drawing.Point(9, 19)
        Me.lblSearch.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(57, 17)
        Me.lblSearch.TabIndex = 19
        Me.lblSearch.Text = "SEARCH:"
        '
        'txtSearchbox
        '
        Me.txtSearchbox.Location = New System.Drawing.Point(74, 15)
        Me.txtSearchbox.Margin = New System.Windows.Forms.Padding(4)
        Me.txtSearchbox.Name = "txtSearchbox"
        Me.txtSearchbox.Size = New System.Drawing.Size(373, 25)
        Me.txtSearchbox.TabIndex = 17
        '
        'btnsearch
        '
        Me.btnsearch.BackColor = System.Drawing.Color.Gray
        Me.btnsearch.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsearch.ForeColor = System.Drawing.Color.White
        Me.btnsearch.Location = New System.Drawing.Point(455, 12)
        Me.btnsearch.Margin = New System.Windows.Forms.Padding(4)
        Me.btnsearch.Name = "btnsearch"
        Me.btnsearch.Size = New System.Drawing.Size(85, 30)
        Me.btnsearch.TabIndex = 18
        Me.btnsearch.Text = "Search"
        Me.btnsearch.UseVisualStyleBackColor = False
        '
        'ProductForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(784, 461)
        Me.Controls.Add(Me.pnlTop)
        Me.Controls.Add(Me.dgvProducts)
        Me.Controls.Add(Me.pnlLeft)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "ProductForm"
        Me.Text = "ProductForm"
        CType(Me.numQuantity, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvProducts, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlLeft.ResumeLayout(False)
        Me.pnlLeft.PerformLayout()
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents LProductname As Label
    Friend WithEvents LPrice As Label
    Friend WithEvents LCategory As Label
    Friend WithEvents numQuantity As NumericUpDown
    Friend WithEvents dtpExpiration As DateTimePicker
    Friend WithEvents dgvProducts As DataGridView
    Friend WithEvents btnSave As Button
    Friend WithEvents btnLoad As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents LExpiration As Label
    Friend WithEvents LQuantity As Label
    Friend WithEvents txtProduct As TextBox
    Friend WithEvents txtCategory As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents pnlLeft As Panel
    Friend WithEvents pnlTop As Panel
    Friend WithEvents lblSearch As Label
    Friend WithEvents btnsearch As Button
    Friend WithEvents txtSearchbox As TextBox
End Class