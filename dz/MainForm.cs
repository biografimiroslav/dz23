namespace dz;

public class MainForm : Form
{
    private readonly IUserRepository _repository;
    private DataGridView _grid = null!;
    private CheckBox _chkOnlyAdmins = null!;
    private Button _btnAdd = null!;
    private Button _btnEdit = null!;
    private Button _btnDelete = null!;
    private Button _btnRefresh = null!;

    public MainForm()
    {
        _repository = new UserRepository();
        InitializeComponent();
        LoadUsers();
    }

    private void InitializeComponent()
    {
        Text = "Управління користувачами";
        Width = 850;
        Height = 520;
        StartPosition = FormStartPosition.CenterScreen;

        var topPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 55,
            Padding = new Padding(10)
        };

        _btnAdd = new Button
        {
            Text = "Додати",
            Left = 12,
            Top = 12,
            Width = 100,
            Height = 32
        };
        _btnAdd.Click += OnAddClick;

        _btnEdit = new Button
        {
            Text = "Редагувати",
            Left = 122,
            Top = 12,
            Width = 110,
            Height = 32
        };
        _btnEdit.Click += OnEditClick;

        _btnDelete = new Button
        {
            Text = "Видалити",
            Left = 242,
            Top = 12,
            Width = 100,
            Height = 32
        };
        _btnDelete.Click += OnDeleteClick;

        _btnRefresh = new Button
        {
            Text = "Оновити",
            Left = 352,
            Top = 12,
            Width = 100,
            Height = 32
        };
        _btnRefresh.Click += (s, e) => LoadUsers();

        _chkOnlyAdmins = new CheckBox
        {
            Text = "Тільки адміністратори",
            Left = 475,
            Top = 17,
            Width = 200,
            AutoSize = true,
            Font = new Font(Font.FontFamily, 9.5f, FontStyle.Regular)
        };
        _chkOnlyAdmins.CheckedChanged += (s, e) => LoadUsers();

        topPanel.Controls.Add(_btnAdd);
        topPanel.Controls.Add(_btnEdit);
        topPanel.Controls.Add(_btnDelete);
        topPanel.Controls.Add(_btnRefresh);
        topPanel.Controls.Add(_chkOnlyAdmins);

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White
        };

        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Id",
            HeaderText = "ID",
            Width = 50,
            FillWeight = 30
        });

        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Login",
            HeaderText = "Логін",
            FillWeight = 80
        });

        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Password",
            HeaderText = "Пароль",
            FillWeight = 70
        });

        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Address",
            HeaderText = "Адреса",
            FillWeight = 120
        });

        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Phone",
            HeaderText = "Телефон",
            FillWeight = 80
        });

        _grid.Columns.Add(new DataGridViewCheckBoxColumn
        {
            DataPropertyName = "IsAdmin",
            HeaderText = "Адміністратор",
            Width = 100,
            FillWeight = 50
        });

        _grid.CellDoubleClick += (s, e) =>
        {
            if (e.RowIndex >= 0)
            {
                OnEditClick(s, e);
            }
        };

        Controls.Add(_grid);
        Controls.Add(topPanel);
    }

    private void LoadUsers()
    {
        try
        {
            bool onlyAdmins = _chkOnlyAdmins.Checked;
            var users = _repository.GetAll(onlyAdmins);
            _grid.DataSource = null;
            _grid.DataSource = users;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Помилка завантаження даних: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private User? GetSelectedUser()
    {
        if (_grid.CurrentRow?.DataBoundItem is User user)
        {
            return user;
        }

        return null;
    }

    private void OnAddClick(object? sender, EventArgs e)
    {
        using var form = new UserEditForm(_repository);
        if (form.ShowDialog(this) == DialogResult.OK && form.ResultUser != null)
        {
            try
            {
                _repository.Add(form.ResultUser);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка збереження: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void OnEditClick(object? sender, EventArgs e)
    {
        var user = GetSelectedUser();
        if (user == null)
        {
            MessageBox.Show("Будь ласка, оберіть користувача для редагування.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new UserEditForm(_repository, user);
        if (form.ShowDialog(this) == DialogResult.OK && form.ResultUser != null)
        {
            try
            {
                _repository.Update(form.ResultUser);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка оновлення: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void OnDeleteClick(object? sender, EventArgs e)
    {
        var user = GetSelectedUser();
        if (user == null)
        {
            MessageBox.Show("Будь ласка, оберіть користувача для видалення.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Ви дійсно бажаєте видалити користувача '{user.Login}'?",
            "Підтвердження видалення",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            try
            {
                _repository.Delete(user.Id);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка видалення: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
