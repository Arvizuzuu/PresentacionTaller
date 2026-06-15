namespace PresentacionTaller
{
    partial class Form_Principal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPage_categoria = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.dataGridView_categoria = new System.Windows.Forms.DataGridView();
            this.btn_altacategoria = new System.Windows.Forms.Button();
            this.btn_Modificar_categoria = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.dataGridView_productos = new System.Windows.Forms.DataGridView();
            this.dataGridView_Movimientos = new System.Windows.Forms.DataGridView();
            this.dataGridView_Inventarios = new System.Windows.Forms.DataGridView();
            this.dataGridView_almacenes = new System.Windows.Forms.DataGridView();
            this.btn_alta_inventario = new System.Windows.Forms.Button();
            this.btn_alta_almacen = new System.Windows.Forms.Button();
            this.btn_alta_Movimientos = new System.Windows.Forms.Button();
            this.btn_eliminar_producto = new System.Windows.Forms.Button();
            this.btn_modificar_producto = new System.Windows.Forms.Button();
            this.btn_alta_producto = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabPage_categoria.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_categoria)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_productos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Movimientos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Inventarios)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_almacenes)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPage_categoria);
            this.tabControl.Controls.Add(this.tabPage2);
            this.tabControl.Controls.Add(this.tabPage3);
            this.tabControl.Controls.Add(this.tabPage4);
            this.tabControl.Controls.Add(this.tabPage5);
            this.tabControl.Location = new System.Drawing.Point(12, 12);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(668, 274);
            this.tabControl.TabIndex = 0;
            // 
            // tabPage_categoria
            // 
            this.tabPage_categoria.Controls.Add(this.button3);
            this.tabPage_categoria.Controls.Add(this.btn_Modificar_categoria);
            this.tabPage_categoria.Controls.Add(this.btn_altacategoria);
            this.tabPage_categoria.Controls.Add(this.dataGridView_categoria);
            this.tabPage_categoria.Location = new System.Drawing.Point(4, 22);
            this.tabPage_categoria.Name = "tabPage_categoria";
            this.tabPage_categoria.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_categoria.Size = new System.Drawing.Size(660, 248);
            this.tabPage_categoria.TabIndex = 0;
            this.tabPage_categoria.Text = "Categorias";
            this.tabPage_categoria.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btn_alta_producto);
            this.tabPage2.Controls.Add(this.btn_modificar_producto);
            this.tabPage2.Controls.Add(this.btn_eliminar_producto);
            this.tabPage2.Controls.Add(this.dataGridView_productos);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(660, 248);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Productos";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.btn_alta_almacen);
            this.tabPage3.Controls.Add(this.dataGridView_almacenes);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(660, 248);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Almacenes";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.btn_alta_inventario);
            this.tabPage4.Controls.Add(this.dataGridView_Inventarios);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(660, 248);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Inventarios";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.btn_alta_Movimientos);
            this.tabPage5.Controls.Add(this.dataGridView_Movimientos);
            this.tabPage5.Location = new System.Drawing.Point(4, 22);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(660, 248);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Movimientos";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // dataGridView_categoria
            // 
            this.dataGridView_categoria.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_categoria.Location = new System.Drawing.Point(4, 34);
            this.dataGridView_categoria.Name = "dataGridView_categoria";
            this.dataGridView_categoria.Size = new System.Drawing.Size(650, 208);
            this.dataGridView_categoria.TabIndex = 0;
            // 
            // btn_altacategoria
            // 
            this.btn_altacategoria.Location = new System.Drawing.Point(295, 6);
            this.btn_altacategoria.Name = "btn_altacategoria";
            this.btn_altacategoria.Size = new System.Drawing.Size(99, 23);
            this.btn_altacategoria.TabIndex = 1;
            this.btn_altacategoria.Text = "Altas Categoria";
            this.btn_altacategoria.UseVisualStyleBackColor = true;
            // 
            // btn_Modificar_categoria
            // 
            this.btn_Modificar_categoria.Location = new System.Drawing.Point(400, 6);
            this.btn_Modificar_categoria.Name = "btn_Modificar_categoria";
            this.btn_Modificar_categoria.Size = new System.Drawing.Size(125, 23);
            this.btn_Modificar_categoria.TabIndex = 2;
            this.btn_Modificar_categoria.Text = "Modificar categoria";
            this.btn_Modificar_categoria.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(531, 6);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(123, 23);
            this.button3.TabIndex = 3;
            this.button3.Text = "Eliminar categoria";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // dataGridView_productos
            // 
            this.dataGridView_productos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_productos.Location = new System.Drawing.Point(7, 42);
            this.dataGridView_productos.Name = "dataGridView_productos";
            this.dataGridView_productos.Size = new System.Drawing.Size(647, 200);
            this.dataGridView_productos.TabIndex = 0;
            // 
            // dataGridView_Movimientos
            // 
            this.dataGridView_Movimientos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Movimientos.Location = new System.Drawing.Point(3, 40);
            this.dataGridView_Movimientos.Name = "dataGridView_Movimientos";
            this.dataGridView_Movimientos.Size = new System.Drawing.Size(654, 205);
            this.dataGridView_Movimientos.TabIndex = 0;
            // 
            // dataGridView_Inventarios
            // 
            this.dataGridView_Inventarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Inventarios.Location = new System.Drawing.Point(4, 44);
            this.dataGridView_Inventarios.Name = "dataGridView_Inventarios";
            this.dataGridView_Inventarios.Size = new System.Drawing.Size(653, 208);
            this.dataGridView_Inventarios.TabIndex = 0;
            // 
            // dataGridView_almacenes
            // 
            this.dataGridView_almacenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_almacenes.Location = new System.Drawing.Point(4, 47);
            this.dataGridView_almacenes.Name = "dataGridView_almacenes";
            this.dataGridView_almacenes.Size = new System.Drawing.Size(650, 201);
            this.dataGridView_almacenes.TabIndex = 0;
            // 
            // btn_alta_inventario
            // 
            this.btn_alta_inventario.Location = new System.Drawing.Point(542, 15);
            this.btn_alta_inventario.Name = "btn_alta_inventario";
            this.btn_alta_inventario.Size = new System.Drawing.Size(100, 23);
            this.btn_alta_inventario.TabIndex = 1;
            this.btn_alta_inventario.Text = "Alta Inventario";
            this.btn_alta_inventario.UseVisualStyleBackColor = true;
            // 
            // btn_alta_almacen
            // 
            this.btn_alta_almacen.Location = new System.Drawing.Point(534, 12);
            this.btn_alta_almacen.Name = "btn_alta_almacen";
            this.btn_alta_almacen.Size = new System.Drawing.Size(108, 23);
            this.btn_alta_almacen.TabIndex = 1;
            this.btn_alta_almacen.Text = "Alta Almacen";
            this.btn_alta_almacen.UseVisualStyleBackColor = true;
            // 
            // btn_alta_Movimientos
            // 
            this.btn_alta_Movimientos.Location = new System.Drawing.Point(547, 11);
            this.btn_alta_Movimientos.Name = "btn_alta_Movimientos";
            this.btn_alta_Movimientos.Size = new System.Drawing.Size(110, 23);
            this.btn_alta_Movimientos.TabIndex = 2;
            this.btn_alta_Movimientos.Text = "Alta Movimiento";
            this.btn_alta_Movimientos.UseVisualStyleBackColor = true;
            // 
            // btn_eliminar_producto
            // 
            this.btn_eliminar_producto.Location = new System.Drawing.Point(554, 13);
            this.btn_eliminar_producto.Name = "btn_eliminar_producto";
            this.btn_eliminar_producto.Size = new System.Drawing.Size(100, 23);
            this.btn_eliminar_producto.TabIndex = 1;
            this.btn_eliminar_producto.Text = "Eliminar Producto";
            this.btn_eliminar_producto.UseVisualStyleBackColor = true;
            // 
            // btn_modificar_producto
            // 
            this.btn_modificar_producto.Location = new System.Drawing.Point(441, 13);
            this.btn_modificar_producto.Name = "btn_modificar_producto";
            this.btn_modificar_producto.Size = new System.Drawing.Size(107, 23);
            this.btn_modificar_producto.TabIndex = 2;
            this.btn_modificar_producto.Text = "Modificar Producto";
            this.btn_modificar_producto.UseVisualStyleBackColor = true;
            // 
            // btn_alta_producto
            // 
            this.btn_alta_producto.Location = new System.Drawing.Point(345, 13);
            this.btn_alta_producto.Name = "btn_alta_producto";
            this.btn_alta_producto.Size = new System.Drawing.Size(90, 23);
            this.btn_alta_producto.TabIndex = 3;
            this.btn_alta_producto.Text = "Alta Producto";
            this.btn_alta_producto.UseVisualStyleBackColor = true;
            // 
            // Form_Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(693, 302);
            this.Controls.Add(this.tabControl);
            this.Name = "Form_Principal";
            this.Text = "Form1";
            this.tabControl.ResumeLayout(false);
            this.tabPage_categoria.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_categoria)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_productos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Movimientos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Inventarios)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_almacenes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPage_categoria;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.DataGridView dataGridView_categoria;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btn_Modificar_categoria;
        private System.Windows.Forms.Button btn_altacategoria;
        private System.Windows.Forms.DataGridView dataGridView_productos;
        private System.Windows.Forms.Button btn_alta_almacen;
        private System.Windows.Forms.DataGridView dataGridView_almacenes;
        private System.Windows.Forms.Button btn_alta_inventario;
        private System.Windows.Forms.DataGridView dataGridView_Inventarios;
        private System.Windows.Forms.DataGridView dataGridView_Movimientos;
        private System.Windows.Forms.Button btn_alta_producto;
        private System.Windows.Forms.Button btn_modificar_producto;
        private System.Windows.Forms.Button btn_eliminar_producto;
        private System.Windows.Forms.Button btn_alta_Movimientos;
    }
}

