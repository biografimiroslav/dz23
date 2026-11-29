namespace dz;

public class UserEditForm : Form
{
    private readonly IUserRepository _repository;
    private readonly User? _existingUser;

    private TextBox _txtLogin = null!;
    private TextBox _txtPassword = null!;
    private TextBox _txtAddress = null!;
    private TextBox _txtPhone = null!;
    private CheckBox _chkIsAdmin = null!;
    private Button _btnSave = null!;
    private Button _btnCancel = null!;

    public User? ResultUser { get; private set; }

    public UserEditForm(IUserRepository repository, User? existingUser = null)
    {
        _repository = repository;
        _existingUser = existingUser;

        InitializeComponent();
        LoadUserData();
    }

    private void InitializeComponent()
    {
        Text = _existingUser == null ? "Додавання нового користувача" : "Редагування користувача";
        Width = 420;
        Height = 360;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;

        var lblLogin = new Label { Text = "Логін:", Left = 25, Top = 25, Width = 100 };
        _txtLogin = new TextBox { Left = 135, Top = 22, Width = 230 };

        var lblPassword = new Label { Text = "Пароль:", Left = 25, Top = 65, Width = 100 };
        _txtPassword = new TextBox { Left = 135, Top = 62, Width = 230, PasswordChar = '•' };

        var lblAddress = new Label { Text = "Адреса:", Left = 25, Top = 105, Width = 100 };
        _txtAddress = new TextBox { Left = 135, Top = 102, Width = 230 };

        var lblPhone = new Label { Text = "Телефон:", Left = 25, Top = 145, Width = 100 };
        _txtPhone = new TextBox { Left = 135, Top = 142, Width = 230 };

        _chkIsAdmin = new CheckBox 
        { 
            Text = "Ознака адміністратора (Адмін)", 
            Left = 135, 
            Top = 185, 
            Width = 240,
            AutoSize = true 
        };

        _btnSave = new Button { Text = "Зберегти", Left = 135, Top = 240, Width = 110, Height = 32 };
        _btnCancel = new Button { Text = "Скасувати", Left = 255, Top = 240, Width = 110, Height = 32 };

        _btnSave.Click += OnSaveClick;
        _btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.Add(lblLogin);
        Controls.Add(_txtLogin);
        Controls.Add(lblPassword);
        Controls.Add(_txtPassword);
        Controls.Add(lblAddress);
        Controls.Add(_txtAddress);
        Controls.Add(lblPhone);
        Controls.Add(_txtPhone);
        Controls.Add(_chkIsAdmin);
        Controls.Add(_btnSave);
        Controls.Add(_btnCancel);

        AcceptButton = _btnSave;
        CancelButton = _btnCancel;
    }

    private void LoadUserData()
    {
        if (_existingUser != null)
        {
            _txtLogin.Text = _existingUser.Login;
            _txtPassword.Text = _existingUser.Password;
            _txtAddress.Text = _existingUser.Address;
            _txtPhone.Text = _existingUser.Phone;
            _chkIsAdmin.Checked = _existingUser.IsAdmin;
        }
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        string login = _txtLogin.Text.Trim();
        string password = _txtPassword.Text;
        string address = _txtAddress.Text.Trim();
        string phone = _txtPhone.Text.Trim();

        if (string.IsNullOrWhiteSpace(login) || 
            string.IsNullOrWhiteSpace(password) || 
            string.IsNullOrWhiteSpace(address) || 
            string.IsNullOrWhiteSpace(phone))
        {
            MessageBox.Show("Будь ласка, заповніть усі обов'язкові поля!", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int? excludeId = _existingUser?.Id;
        if (_repository.IsLoginTaken(login, excludeId))
        {
            MessageBox.Show($"Логін '{login}' вже зайнятий! Будь ласка, виберіть інший логін.", "Логін зайнятий", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _txtLogin.Focus();
            _txtLogin.SelectAll();
            return;
        }

        ResultUser = new User
        {
            Id = _existingUser?.Id ?? 0,
            Login = login,
            Password = password,
            Address = address,
            Phone = phone,
            IsAdmin = _chkIsAdmin.Checked
        };

        DialogResult = DialogResult.OK;
        Close();
    }
}
