namespace GestionTareasPendientes
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtTarea = new System.Windows.Forms.TextBox();
            this.btnAgregarTarea = new System.Windows.Forms.Button();
            this.lstTareas = new System.Windows.Forms.ListBox();
            this.btnEliminarTarea = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnLimpiarLista = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtTarea
            // 
            this.txtTarea.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.txtTarea.Location = new System.Drawing.Point(55, 93);
            this.txtTarea.Margin = new System.Windows.Forms.Padding(5);
            this.txtTarea.Name = "txtTarea";
            this.txtTarea.Size = new System.Drawing.Size(538, 34);
            this.txtTarea.TabIndex = 0;
            this.txtTarea.TextChanged += new System.EventHandler(this.txtTarea_TextChanged);
            // 
            // btnAgregarTarea
            // 
            this.btnAgregarTarea.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnAgregarTarea.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnAgregarTarea.Image = global::GestionTareasPendientes.Properties.Resources.task_list_business_checklist_feedback_survey_icon_251480;
            this.btnAgregarTarea.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAgregarTarea.Location = new System.Drawing.Point(55, 137);
            this.btnAgregarTarea.Margin = new System.Windows.Forms.Padding(5);
            this.btnAgregarTarea.Name = "btnAgregarTarea";
            this.btnAgregarTarea.Size = new System.Drawing.Size(248, 68);
            this.btnAgregarTarea.TabIndex = 1;
            this.btnAgregarTarea.Text = "Agregar Tareas";
            this.btnAgregarTarea.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAgregarTarea.UseVisualStyleBackColor = false;
            this.btnAgregarTarea.Click += new System.EventHandler(this.btnAgregarTarea_Click);
            // 
            // lstTareas
            // 
            this.lstTareas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstTareas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.lstTareas.FormattingEnabled = true;
            this.lstTareas.ItemHeight = 29;
            this.lstTareas.Location = new System.Drawing.Point(55, 215);
            this.lstTareas.Margin = new System.Windows.Forms.Padding(5);
            this.lstTareas.Name = "lstTareas";
            this.lstTareas.Size = new System.Drawing.Size(538, 350);
            this.lstTareas.TabIndex = 2;
            this.lstTareas.SelectedIndexChanged += new System.EventHandler(this.lstTareas_SelectedIndexChanged);
            // 
            // btnEliminarTarea
            // 
            this.btnEliminarTarea.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnEliminarTarea.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnEliminarTarea.Image = global::GestionTareasPendientes.Properties.Resources.blue_refuse_remove_delete_12601;
            this.btnEliminarTarea.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEliminarTarea.Location = new System.Drawing.Point(55, 568);
            this.btnEliminarTarea.Margin = new System.Windows.Forms.Padding(5);
            this.btnEliminarTarea.Name = "btnEliminarTarea";
            this.btnEliminarTarea.Size = new System.Drawing.Size(231, 61);
            this.btnEliminarTarea.TabIndex = 3;
            this.btnEliminarTarea.Text = "Eliminar Tarea";
            this.btnEliminarTarea.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEliminarTarea.UseVisualStyleBackColor = false;
            this.btnEliminarTarea.Click += new System.EventHandler(this.btnEliminarTarea_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.label1.Location = new System.Drawing.Point(167, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(425, 32);
            this.label1.TabIndex = 4;
            this.label1.Text = "Gestion de tareas de pendientes";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnLimpiarLista
            // 
            this.btnLimpiarLista.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnLimpiarLista.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnLimpiarLista.Image = global::GestionTareasPendientes.Properties.Resources.accessoriessystemcleaner_103364;
            this.btnLimpiarLista.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLimpiarLista.Location = new System.Drawing.Point(373, 568);
            this.btnLimpiarLista.Margin = new System.Windows.Forms.Padding(5);
            this.btnLimpiarLista.Name = "btnLimpiarLista";
            this.btnLimpiarLista.Size = new System.Drawing.Size(220, 61);
            this.btnLimpiarLista.TabIndex = 4;
            this.btnLimpiarLista.Text = "Limpiar Lista";
            this.btnLimpiarLista.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLimpiarLista.UseVisualStyleBackColor = false;
            this.btnLimpiarLista.Click += new System.EventHandler(this.btnLimpiarLista_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::GestionTareasPendientes.Properties.Resources._1486504829_clipboard_tasks_report_business_checking_verification_list_81387;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(645, 643);
            this.Controls.Add(this.btnLimpiarLista);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnEliminarTarea);
            this.Controls.Add(this.lstTareas);
            this.Controls.Add(this.btnAgregarTarea);
            this.Controls.Add(this.txtTarea);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Menu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTarea;
        private System.Windows.Forms.Button btnAgregarTarea;
        private System.Windows.Forms.ListBox lstTareas;
        private System.Windows.Forms.Button btnEliminarTarea;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLimpiarLista;
    }
}

