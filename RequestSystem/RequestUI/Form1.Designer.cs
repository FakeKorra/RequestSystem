namespace RequestUI;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private Panel        panelTop;
    private Panel        panelSide;
    private DataGridView dataGridView1;
    private TextBox      txtTitle, txtAuthor, txtDescription;
    private TextBox      txtAssigned, txtSearch, txtId;
    private Label        lblId, lblTitle, lblAuthor, lblDesc;
    private Label        lblPriority, lblStatus, lblAssigned;
    private Label        lblSearch, lblCount;
    private ComboBox     cboPriority, cboStatus;
    private Button       btnAdd, btnDelete, btnChangeStatus;
    private Button       btnRefresh, btnSearch, btnClear;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        Text          = "Система учёта заявок пользователей";
        Size          = new Size(1140, 700);
        MinimumSize   = new Size(950, 580);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor     = Color.FromArgb(240, 242, 245);
        Font          = new Font("Segoe UI", 9.5f);

        panelSide = new Panel
        {
            Dock       = DockStyle.Right,
            Width      = 300,
            BackColor  = Color.White,
            Padding    = new Padding(12),
            AutoScroll = true
        };

        int y = 12;

        lblId = MakeLbl("ID выбранной заявки:", y); y += 22;
        txtId = new TextBox
        {
            Location        = new Point(12, y), Width = 264,
            ReadOnly        = true,
            BackColor       = Color.FromArgb(248, 249, 250),
            ForeColor       = Color.FromArgb(108, 117, 125),
            Font            = new Font("Courier New", 7.5f),
            PlaceholderText = "выберите заявку из списка"
        }; y += 28;

        var sep1 = new Label
        {
            Location  = new Point(12, y), Width = 264, Height = 1,
            BackColor = Color.FromArgb(222, 226, 230)
        }; y += 10;

        lblTitle = MakeLbl("Тема заявки *", y); y += 22;
        txtTitle = MakeTxt(y, "О чём заявка? Например: не работает принтер"); y += 28;

        lblAuthor = MakeLbl("Автор *", y); y += 22;
        txtAuthor = MakeTxt(y, "Фамилия и имя сотрудника"); y += 28;

        lblDesc = MakeLbl("Описание проблемы", y); y += 22;
        txtDescription = new TextBox
        {
            Location        = new Point(12, y), Width = 264, Height = 72,
            Multiline       = true, ScrollBars = ScrollBars.Vertical,
            Font            = new Font("Segoe UI", 9f),
            PlaceholderText = "Опишите проблему подробнее..."
        }; y += 80;

        lblPriority = MakeLbl("Приоритет", y); y += 22;
        cboPriority = new ComboBox
        {
            Location      = new Point(12, y), Width = 264,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font          = new Font("Segoe UI", 9f)
        };
        cboPriority.Items.AddRange(
            new[] { "Обычный", "Низкий", "Высокий", "Критический" });
        cboPriority.SelectedIndex = 0; y += 30;

        lblAssigned = MakeLbl("Исполнитель", y); y += 22;
        txtAssigned = MakeTxt(y, "Кто будет выполнять (необязательно)"); y += 36;

        btnAdd = MakeBtn("Добавить заявку", y, Color.FromArgb(40, 167, 69)); y += 40;
        btnAdd.Click += btnAdd_Click;

        var sep2 = new Label
        {
            Location  = new Point(12, y), Width = 264, Height = 1,
            BackColor = Color.FromArgb(222, 226, 230)
        }; y += 10;

        lblStatus = MakeLbl("Сменить статус:", y); y += 22;
        cboStatus = new ComboBox
        {
            Location      = new Point(12, y), Width = 264,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font          = new Font("Segoe UI", 9f)
        };
        cboStatus.Items.AddRange(
            new[] { "Новая", "В работе", "Выполнена", "Отменена" });
        cboStatus.SelectedIndex = 0; y += 30;

        btnChangeStatus = MakeBtn("Сменить статус", y,
            Color.FromArgb(0, 123, 255)); y += 40;
        btnChangeStatus.Click += btnChangeStatus_Click;

        btnDelete = MakeBtn("Удалить заявку", y, Color.FromArgb(220, 53, 69));
        btnDelete.Click += btnDelete_Click;

        panelSide.Controls.AddRange(new Control[]
        {
            lblId, txtId, sep1,
            lblTitle, txtTitle,
            lblAuthor, txtAuthor,
            lblDesc, txtDescription,
            lblPriority, cboPriority,
            lblAssigned, txtAssigned,
            btnAdd, sep2,
            lblStatus, cboStatus, btnChangeStatus,
            btnDelete
        });

        panelTop = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 48,
            BackColor = Color.FromArgb(52, 73, 94),
            Padding   = new Padding(8)
        };

        var lblSearchLbl = new Label
        {
            Text      = "Поиск:",
            ForeColor = Color.White,
            Location  = new Point(10, 15),
            AutoSize  = true,
            Font      = new Font("Segoe UI", 10f)
        };

        txtSearch = new TextBox
        {
            Location        = new Point(65, 11), Width = 270,
            Font            = new Font("Segoe UI", 10f),
            PlaceholderText = "Поиск по теме, автору или описанию..."
        };

        btnSearch = new Button
        {
            Text      = "Найти",
            Location  = new Point(343, 10), Width = 80, Height = 28,
            FlatStyle = FlatStyle.Flat, ForeColor = Color.White,
            BackColor = Color.FromArgb(52, 152, 219),
            Font      = new Font("Segoe UI", 9f)
        };
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.Click += btnSearch_Click;

        btnClear = new Button
        {
            Text      = "Сброс",
            Location  = new Point(431, 10), Width = 70, Height = 28,
            FlatStyle = FlatStyle.Flat, ForeColor = Color.White,
            BackColor = Color.FromArgb(108, 117, 125),
            Font      = new Font("Segoe UI", 9f)
        };
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.Click += async (s, e) =>
        {
            txtSearch.Clear();
            await LoadDataAsync();
        };

        btnRefresh = new Button
        {
            Text      = "Обновить",
            Location  = new Point(509, 10), Width = 90, Height = 28,
            FlatStyle = FlatStyle.Flat, ForeColor = Color.White,
            BackColor = Color.FromArgb(39, 174, 96),
            Font      = new Font("Segoe UI", 9f)
        };
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.Click += btnRefresh_Click;

        lblCount = new Label
        {
            Text      = "Всего заявок: 0",
            ForeColor = Color.FromArgb(189, 195, 199),
            Location  = new Point(615, 15),
            AutoSize  = true,
            Font      = new Font("Segoe UI", 9f)
        };

        panelTop.Controls.AddRange(new Control[]
            { lblSearchLbl, txtSearch, btnSearch, btnClear, btnRefresh, lblCount });

        dataGridView1 = new DataGridView
        {
            Dock                        = DockStyle.Fill,
            ReadOnly                    = true,
            AllowUserToAddRows          = false,
            SelectionMode               = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect                 = false,
            RowHeadersVisible           = false,
            AutoSizeColumnsMode         = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor             = Color.White,
            BorderStyle                 = BorderStyle.None,
            Font                        = new Font("Segoe UI", 9.5f),
            ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight         = 36,
            RowTemplate                 = { Height = 28 }
        };
        dataGridView1.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(44, 62, 80),
            ForeColor = Color.White,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleCenter
        };
        dataGridView1.AlternatingRowsDefaultCellStyle =
            new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 249, 250) };
        dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;

        this.Load += Form1_Load;
        Controls.Add(dataGridView1);
        Controls.Add(panelSide);
        Controls.Add(panelTop);
    }

    private Label MakeLbl(string text, int y) => new Label
    {
        Text      = text, AutoSize  = true,
        Location  = new Point(12, y),
        Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
        ForeColor = Color.FromArgb(52, 73, 94)
    };

    private TextBox MakeTxt(int y, string placeholder) => new TextBox
    {
        Location        = new Point(12, y), Width = 264,
        Font            = new Font("Segoe UI", 9f),
        PlaceholderText = placeholder
    };

    private Button MakeBtn(string text, int y, Color bg) => new Button
    {
        Text      = text, Location = new Point(12, y),
        Width     = 264, Height = 34,
        FlatStyle = FlatStyle.Flat,
        BackColor = bg, ForeColor = Color.White,
        Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
        Cursor    = Cursors.Hand
    };
}