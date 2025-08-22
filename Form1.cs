using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AsyncBookFinder.Models;
using AsyncBookFinder.Services;

namespace AsyncBookFinder
{
    public partial class Form1 : Form
    {
        // tamaños únicos para todo
        const int GRID_THUMB_W = 140, GRID_THUMB_H = 210;
        const int ROW_H = 180, HEADER_H = 44;
        const int DETAIL_PANEL_W = 420, COVER_W = 380, COVER_H = 570;

        readonly OpenLibraryService _api = new();
        readonly CoverService _covers = new();
        readonly ScoreService _score = new();
        CancellationTokenSource? _searchCts;
        List<Book> _all = new();
        readonly BindingList<Book> _view = new();

        public Form1()
        {
            InitializeComponent();
            this.Font = new Font("Segoe UI", 11F);

            ForceDocking();
            Style();
            BuildToolbarLayout();
            Grid();
            Wire();
            ApplyLayoutTweaks();

            dgvResultados.DataSource = _view;

            // ✅ Foco seguro cuando el form ya tiene handle
            this.Shown += (s, e) => txtBuscar.Focus();
        }

        void ForceDocking()
        {
            headerPanel.Dock = DockStyle.Top;
            toolbarPanel.Dock = DockStyle.Top;
            detailPanel.Dock = DockStyle.Right;
            dgvResultados.Dock = DockStyle.Fill;
        }

        void Style()
        {
            foreach (var b in new[] { btnCargarJson, btnLimpiar, btnBuscarApi, btnCancelar, btnExportarJson, btnCalcularScore, btnTodo, btnOpenOL })
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderColor = Color.FromArgb(210, 214, 220);
                b.FlatAppearance.BorderSize = 1;
                b.AutoSize = true;
                b.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                b.Margin = new Padding(6, 4, 0, 4);
            }

            txtBuscar.PlaceholderText = "Filtrar por título o autor";
            txtQueryApi.PlaceholderText = "Título o autor (coma para varias búsquedas)";

            typeof(DataGridView).InvokeMember("DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null, dgvResultados, new object[] { true });
        }

        // 2 columnas: [textbox 100%] [botones autosize]
        void BuildToolbarLayout()
        {
            toolbarPanel.Controls.Clear();

            var tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(8),
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var row1 = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            row1.Controls.AddRange(new Control[] { btnCargarJson, btnLimpiar, btnTodo, btnExportarJson });

            var row2 = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            row2.Controls.AddRange(new Control[] { btnCalcularScore, btnBuscarApi, btnCancelar });

            txtBuscar.Dock = DockStyle.Fill; txtBuscar.Margin = new Padding(0, 4, 8, 4);
            txtQueryApi.Dock = DockStyle.Fill; txtQueryApi.Margin = new Padding(0, 4, 8, 4);

            tlp.Controls.Add(txtBuscar, 0, 0);
            tlp.Controls.Add(row1, 1, 0);
            tlp.Controls.Add(txtQueryApi, 0, 1);
            tlp.Controls.Add(row2, 1, 1);

            toolbarPanel.Controls.Add(tlp);

            // ❌ NO usar BeginInvoke aquí (aún no hay handle). El foco se pone en Shown.
        }

        void Grid()
        {
            dgvResultados.AutoGenerateColumns = false;
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.ReadOnly = true;
            dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultados.Columns.Clear();

            var imgCol = new DataGridViewImageColumn
            {
                DataPropertyName = nameof(Book.CoverImage),
                HeaderText = "Portada",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = GRID_THUMB_W
            };
            imgCol.DefaultCellStyle.NullValue = null;

            var titleCol = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Book.Title),
                HeaderText = "Título",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                MinimumWidth = 320
            };
            var authorCol = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Book.Author),
                HeaderText = "Autor",
                Width = 240
            };
            var yearCol = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Book.Year),
                HeaderText = "Año",
                Width = 80
            };

            dgvResultados.Columns.AddRange(new DataGridViewColumn[] { imgCol, titleCol, authorCol, yearCol });
            dgvResultados.RowTemplate.Height = ROW_H;
            dgvResultados.ColumnHeadersHeight = HEADER_H;
            dgvResultados.SelectionChanged += (s, e) => ShowDetail(Current());
        }

        void Wire()
        {
            btnCargarJson.Click += async (s, e) => await LoadJson();
            btnLimpiar.Click += (s, e) => { _all.Clear(); _view.Clear(); txtBuscar.Clear(); ShowDetail(null); };
            txtBuscar.TextChanged += (s, e) => ApplyFilter(txtBuscar.Text);

            btnBuscarApi.Click += async (s, e) => await SearchApi();
            btnCancelar.Click += (s, e) => _searchCts?.Cancel();

            btnExportarJson.Click += async (s, e) => await ExportJson();
            btnCalcularScore.Click += (s, e) => StartScore();
            btnTodo.Click += async (s, e) => await RunAll();

            btnOpenOL.Click += (s, e) =>
            {
                var b = Current(); if (b == null || string.IsNullOrWhiteSpace(b.WorkKey)) return;
                try { Process.Start(new ProcessStartInfo("https://openlibrary.org" + b.WorkKey) { UseShellExecute = true }); } catch { }
            };

            _score.ProgressChanged += (s, p) =>
            {

                if (progressBusqueda.InvokeRequired)
                {
                    progressBusqueda.Invoke(new Action(() =>
                    {
                        progressBusqueda.Style = ProgressBarStyle.Blocks;
                        progressBusqueda.Value = Math.Max(0, Math.Min(100, p));
                    }));
                }
                else
                {
                    progressBusqueda.Style = ProgressBarStyle.Blocks;
                    progressBusqueda.Value = Math.Max(0, Math.Min(100, p));
                }
            };
            _score.Completed += (s, e) =>
            {
                _score.Completed += (s, e) =>
                {
                    if (btnCalcularScore.InvokeRequired)
                    {
                        btnCalcularScore.Invoke(new Action(() =>
                        {
                            btnCalcularScore.Enabled = true;
                            _view.ResetBindings();
                            progressBusqueda.Value = 0;
                        }));
                    }
                    else
                    {
                        btnCalcularScore.Enabled = true;
                        _view.ResetBindings();
                        progressBusqueda.Value = 0;
                    }
                };
            };
            
        }

        void ApplyLayoutTweaks()
        {
            this.MinimumSize = new Size(1280, 780);
            this.WindowState = FormWindowState.Maximized;

            detailPanel.Width = DETAIL_PANEL_W;
            picCoverLarge.Size = new Size(COVER_W, COVER_H);

            dgvResultados.RowTemplate.Height = ROW_H;
            dgvResultados.ColumnHeadersHeight = HEADER_H;
            if (dgvResultados.Columns.Count > 0 && dgvResultados.Columns[0] is DataGridViewImageColumn ic)
                ic.Width = GRID_THUMB_W;
        }

        async Task RunAll()
        {
            try
            {
                btnTodo.Enabled = false; progressBusqueda.Style = ProgressBarStyle.Marquee;
                if (string.IsNullOrWhiteSpace(txtQueryApi.Text)) await LoadJson(); else await SearchApi();
                await EnsureCoversAsync();
                StartScore();
            }
            finally { progressBusqueda.Style = ProgressBarStyle.Blocks; btnTodo.Enabled = true; }
        }

        async Task LoadJson()
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SimData", "books_sample.json");
            _all = await JsonRepository.LoadAsync(path);
            Refresh(_all);
            await EnsureCoversAsync();
        }

        async Task ExportJson()
        {
            using var sfd = new SaveFileDialog { Filter = "JSON|*.json", FileName = "export_books.json" };
            if (sfd.ShowDialog(this) == DialogResult.OK) await JsonRepository.SaveAsync(sfd.FileName, _all);
        }

        void ApplyFilter(string q)
        {
            if (_all.Count == 0) return;
            q = (q ?? "").Trim();
            var filtered = string.IsNullOrEmpty(q) ? _all : _all.Where(b =>
                (b.Title ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) ||
                (b.Author ?? "").Contains(q, StringComparison.OrdinalIgnoreCase));
            Refresh(filtered);
        }

        void Refresh(IEnumerable<Book> src)
        {
            _view.RaiseListChangedEvents = false;
            _view.Clear();
            foreach (var b in src) _view.Add(b);
            _view.RaiseListChangedEvents = true;
            _view.ResetBindings();

            if (_view.Count > 0)
            {
                dgvResultados.ClearSelection();
                dgvResultados.Rows[0].Selected = true;
                ShowDetail(_view[0]);
            }
            else ShowDetail(null);
        }

        async Task SearchApi()
        {
            var q = (txtQueryApi.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(q)) { MessageBox.Show("Escribe una o varias consultas separadas por coma."); return; }

            btnBuscarApi.Enabled = false; btnCancelar.Enabled = true; progressBusqueda.Style = ProgressBarStyle.Marquee;
            _searchCts = new CancellationTokenSource();
            try
            {
                var queries = q.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                _all = await _api.SearchAsync(queries, _searchCts.Token);
                Refresh(_all);
                await EnsureCoversAsync();
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            finally
            {
                progressBusqueda.Style = ProgressBarStyle.Blocks; btnCancelar.Enabled = false; btnBuscarApi.Enabled = true;
                _searchCts?.Dispose(); _searchCts = null;
            }
        }

        async Task EnsureCoversAsync()
        {
            if (_all.Count == 0) return;
            if (_all.All(b => b.CoverImage != null && b.CoverLarge != null)) return;

            progressBusqueda.Style = ProgressBarStyle.Marquee;
            try
            {
                using var cts = new CancellationTokenSource();
                await _covers.DownloadAndApplyAsync(_all, GRID_THUMB_W, GRID_THUMB_H, COVER_W, COVER_H, cts.Token);
                _view.ResetBindings(); ShowDetail(Current());
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
            finally { progressBusqueda.Style = ProgressBarStyle.Blocks; }
        }

        void StartScore()
        {
            if (_all.Count == 0) { MessageBox.Show("Carga resultados primero."); return; }
            btnCalcularScore.Enabled = false; progressBusqueda.Style = ProgressBarStyle.Blocks; progressBusqueda.Value = 0; _score.Start(_all);
        }

        Book? Current() => dgvResultados.CurrentRow?.DataBoundItem as Book;

        void ShowDetail(Book? b)
        {
            picCoverLarge.Image = b?.CoverLarge;
            lblDetTitle.Text = b?.Title ?? "—";
            lblDetAuthor.Text = b?.Author ?? "";
            lblDetYear.Text = b?.Year != null ? $"Año: {b.Year}" : "Año: —";
            btnOpenOL.Enabled = b != null && !string.IsNullOrWhiteSpace(b.WorkKey);
        }

        private void Form1_Load(object sender, EventArgs e) { }
    }
}