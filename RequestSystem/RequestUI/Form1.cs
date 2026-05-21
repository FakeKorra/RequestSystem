namespace RequestUI;

public partial class Form1 : Form
{
    private readonly ApiClient _api = new();
    private List<UserRequest> _allRequests = new();

    public Form1()
    {
        InitializeComponent();
    }

    private async void Form1_Load(object sender, EventArgs e)
        => await LoadDataAsync();

    private async Task LoadDataAsync()
    {
        try
        {
            _allRequests = await _api.GetAllAsync();
            RefreshGrid(_allRequests);
            lblCount.Text = $"Всего заявок: {_allRequests.Count}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Нет связи с API.\n{ex.Message}\n\nПроверьте что RequestAPI запущен.",
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshGrid(List<UserRequest> requests)
    {
        dataGridView1.DataSource = null;
        dataGridView1.DataSource = requests.Select(r => new
        {
            ID          = r.Id.ToString()[..8] + "...",
            Тема        = r.Title,
            Автор       = r.AuthorName,
            Приоритет   = r.Priority,
            Статус      = r.Status.GetDisplayName(),
            Создана     = r.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
            Исполнитель = r.AssignedTo ?? "-",
            _FullId     = r.Id.ToString()
        }).ToList();

        if (dataGridView1.Columns["_FullId"] != null)
            dataGridView1.Columns["_FullId"]!.Visible = false;
    }

    private void dataGridView1_SelectionChanged(object sender, EventArgs e)
    {
        var selected = GetSelectedRequest();
        if (selected is null) return;

        txtId.Text          = selected.Id.ToString();
        txtTitle.Text       = selected.Title;
        txtAuthor.Text      = selected.AuthorName;
        txtDescription.Text = selected.Description;
        cboPriority.Text    = selected.Priority;
        cboStatus.Text      = selected.Status.GetDisplayName();
        txtAssigned.Text    = selected.AssignedTo ?? "";
    }

    private async void btnAdd_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitle.Text))
        {
            MessageBox.Show("Введите тему заявки.", "Обязательное поле",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(txtAuthor.Text))
        {
            MessageBox.Show("Введите автора.", "Обязательное поле",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var request = new UserRequest
        {
            Title       = txtTitle.Text.Trim(),
            AuthorName  = txtAuthor.Text.Trim(),
            Description = txtDescription.Text.Trim(),
            Priority    = cboPriority.Text,
            AssignedTo  = string.IsNullOrWhiteSpace(txtAssigned.Text)
                          ? null : txtAssigned.Text.Trim()
        };

        try
        {
            await _api.CreateAsync(request);
            ClearInputs();
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при добавлении:\n{ex.Message}",
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnChangeStatus_Click(object sender, EventArgs e)
    {
        var selected = GetSelectedRequest();
        if (selected is null)
        {
            MessageBox.Show("Выберите заявку в таблице.", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var map = new Dictionary<string, RequestStatus>
        {
            { "Новая",     RequestStatus.Новая     },
            { "В работе",  RequestStatus.ВРаботе   },
            { "Выполнена", RequestStatus.Выполнена },
            { "Отменена",  RequestStatus.Отменена  }
        };

        if (!map.TryGetValue(cboStatus.Text, out var newStatus)) return;

        try
        {
            await _api.ChangeStatusAsync(selected.Id, newStatus);
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void btnDelete_Click(object sender, EventArgs e)
    {
        var selected = GetSelectedRequest();
        if (selected is null)
        {
            MessageBox.Show("Выберите заявку.", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Удалить заявку \"{selected.Title}\"?",
            "Подтверждение", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            await _api.DeleteAsync(selected.Id);
            ClearInputs();
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
        => await LoadDataAsync();

    private async void btnSearch_Click(object sender, EventArgs e)
    {
        var results = await _api.SearchAsync(txtSearch.Text);
        RefreshGrid(results);
        lblCount.Text = $"Найдено: {results.Count}";
    }

    private UserRequest? GetSelectedRequest()
    {
        if (dataGridView1.CurrentRow is null) return null;
        var cell = dataGridView1.CurrentRow.Cells["_FullId"];
        if (cell?.Value is null) return null;
        if (!Guid.TryParse(cell.Value.ToString(), out var id)) return null;
        return _allRequests.FirstOrDefault(r => r.Id == id);
    }

    private void ClearInputs()
    {
        txtId.Text = txtTitle.Text = txtAuthor.Text =
        txtDescription.Text = txtAssigned.Text = "";
        cboPriority.SelectedIndex = cboStatus.SelectedIndex = 0;
    }
}