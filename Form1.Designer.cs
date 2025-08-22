namespace AsyncBookFinder
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.headerPanel = new System.Windows.Forms.Panel();
            this.progressBusqueda = new System.Windows.Forms.ProgressBar();
            this.lblTitle = new System.Windows.Forms.Label();

            this.toolbarPanel = new System.Windows.Forms.Panel();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.txtQueryApi = new System.Windows.Forms.TextBox();
            this.btnCargarJson = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnTodo = new System.Windows.Forms.Button();
            this.btnExportarJson = new System.Windows.Forms.Button();
            this.btnCalcularScore = new System.Windows.Forms.Button();
            this.btnBuscarApi = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();

            this.detailPanel = new System.Windows.Forms.Panel();
            this.lblDetailHeader = new System.Windows.Forms.Label();
            this.picCoverLarge = new System.Windows.Forms.PictureBox();
            this.btnOpenOL = new System.Windows.Forms.Button();
            this.lblDetTitle = new System.Windows.Forms.Label();
            this.lblDetAuthor = new System.Windows.Forms.Label();
            this.lblDetYear = new System.Windows.Forms.Label();

            this.dgvResultados = new System.Windows.Forms.DataGridView();

            this.headerPanel.SuspendLayout();
            this.detailPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCoverLarge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).BeginInit();
            this.SuspendLayout();

            // header
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(44, 102, 230);
            this.headerPanel.Controls.Add(this.progressBusqueda);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1280, 60);

            this.progressBusqueda.Location = new System.Drawing.Point(1048, 18);
            this.progressBusqueda.Size = new System.Drawing.Size(208, 20);

            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 16);
            this.lblTitle.Text = "AsyncBookFinder — Buscador de Libros";

            // toolbarPanel (vacío; lo arma Form1.cs)
            this.toolbarPanel.Location = new System.Drawing.Point(0, 60);
            this.toolbarPanel.Name = "toolbarPanel";
            this.toolbarPanel.Size = new System.Drawing.Size(1280, 96);
            // crear los controles para que existan (Form1.cs los reubica)
            this.txtBuscar.Name = "txtBuscar";
            this.txtQueryApi.Name = "txtQueryApi";
            this.btnCargarJson.Name = "btnCargarJson"; this.btnCargarJson.Text = "Cargar JSON";
            this.btnLimpiar.Name = "btnLimpiar"; this.btnLimpiar.Text = "Limpiar";
            this.btnTodo.Name = "btnTodo"; this.btnTodo.Text = "TODO (1 click)";
            this.btnExportarJson.Name = "btnExportarJson"; this.btnExportarJson.Text = "Exportar";
            this.btnCalcularScore.Name = "btnCalcularScore"; this.btnCalcularScore.Text = "Calcular";
            this.btnBuscarApi.Name = "btnBuscarApi"; this.btnBuscarApi.Text = "Buscar API";
            this.btnCancelar.Name = "btnCancelar"; this.btnCancelar.Text = "Cancelar";
            this.toolbarPanel.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.txtBuscar,this.txtQueryApi,this.btnCargarJson,this.btnLimpiar,this.btnTodo,
                this.btnExportarJson,this.btnCalcularScore,this.btnBuscarApi,this.btnCancelar
            });

            // detail
            this.detailPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.detailPanel.Controls.Add(this.lblDetYear);
            this.detailPanel.Controls.Add(this.lblDetAuthor);
            this.detailPanel.Controls.Add(this.lblDetTitle);
            this.detailPanel.Controls.Add(this.btnOpenOL);
            this.detailPanel.Controls.Add(this.picCoverLarge);
            this.detailPanel.Controls.Add(this.lblDetailHeader);
            this.detailPanel.Location = new System.Drawing.Point(860, 156);
            this.detailPanel.Size = new System.Drawing.Size(420, 604);
            this.detailPanel.Padding = new System.Windows.Forms.Padding(12);

            this.lblDetailHeader.AutoSize = true;
            this.lblDetailHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblDetailHeader.Location = new System.Drawing.Point(12, 12);
            this.lblDetailHeader.Text = "Detalle del libro";

            this.picCoverLarge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCoverLarge.Location = new System.Drawing.Point(16, 72);
            this.picCoverLarge.Size = new System.Drawing.Size(380, 480);
            this.picCoverLarge.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.btnOpenOL.Location = new System.Drawing.Point(16, 486);
            this.btnOpenOL.Size = new System.Drawing.Size(384, 28);
            this.btnOpenOL.Text = "Abrir en OpenLibrary";

            this.lblDetTitle.AutoSize = true; this.lblDetTitle.Location = new System.Drawing.Point(16, 520); this.lblDetTitle.Text = "Título";
            this.lblDetAuthor.AutoSize = true; this.lblDetAuthor.Location = new System.Drawing.Point(16, 548); this.lblDetAuthor.Text = "Autor";
            this.lblDetYear.AutoSize = true; this.lblDetYear.Location = new System.Drawing.Point(16, 574); this.lblDetYear.Text = "Año: —";

            // grid
            this.dgvResultados.BackgroundColor = System.Drawing.Color.White;
            this.dgvResultados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvResultados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvResultados.Location = new System.Drawing.Point(0, 156);
            this.dgvResultados.MultiSelect = false;
            this.dgvResultados.RowHeadersVisible = false;
            this.dgvResultados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResultados.Size = new System.Drawing.Size(860, 604);

            // form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.dgvResultados);
            this.Controls.Add(this.detailPanel);
            this.Controls.Add(this.toolbarPanel);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AsyncBookFinder — Buscador de Libros";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.detailPanel.ResumeLayout(false);
            this.detailPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCoverLarge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.ProgressBar progressBusqueda;
        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Panel toolbarPanel;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.TextBox txtQueryApi;
        private System.Windows.Forms.Button btnCargarJson;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnTodo;
        private System.Windows.Forms.Button btnExportarJson;
        private System.Windows.Forms.Button btnCalcularScore;
        private System.Windows.Forms.Button btnBuscarApi;
        private System.Windows.Forms.Button btnCancelar;

        private System.Windows.Forms.Panel detailPanel;
        private System.Windows.Forms.Label lblDetailHeader;
        private System.Windows.Forms.PictureBox picCoverLarge;
        private System.Windows.Forms.Button btnOpenOL;
        private System.Windows.Forms.Label lblDetTitle;
        private System.Windows.Forms.Label lblDetAuthor;
        private System.Windows.Forms.Label lblDetYear;

        private System.Windows.Forms.DataGridView dgvResultados;
    }
}