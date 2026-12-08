using System.Data;
using System.Drawing.Drawing2D;
using HotelComplexApp.Data;
using HotelComplexApp.Models;
using HotelComplexApp.Services;

namespace HotelComplexApp;

// Универсальная форма справочника / таблицы: просмотр, добавление, изменение, удаление, поиск.
// Встраивается в рабочую область главного окна.
public class TableForm : Form
{
    private const string AllColumns = "Все столбцы";
    private const string SearchAllName = "__sall";

    private readonly TableDef _def;
    private readonly AppUser _user;
    private readonly string _ops;

    private const int MinCardWidth = 1060;  // самая узкая «карточка»: в одну строку кнопки слева и поиск справа
    private const int CardMargin = 12;      // отступ карточки от краёв окна, когда вокруг неё картинка
    private const int CardRadius = 12;      // скругление углов карточки (0 - прямые углы)

    private readonly Panel _card = new();    // содержимое: ширина по таблице, стоит по центру
    private int _contentWidth;
    private readonly Panel _gridFrame = new();   // рамка вокруг таблицы (её цвет задаёт тема)
    private Control? _toolbar;

    private Button? _btnAdd, _btnEdit, _btnRefresh;

    private readonly DataGridView _grid = new();
    private readonly ComboBox _searchColumn = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
    private readonly TextBox _search = new() { Width = 190, PlaceholderText = "Поиск…" };
    private readonly Label _count = new();
    private readonly ToolTip _tip = new();
    private readonly System.Windows.Forms.Timer _searchTimer = new() { Interval = 300 };

    private DataView? _view;
    private int _total;
    private bool _loading;

    public TableForm(TableDef def)
    {
        _def = def;
        _user = Session.Current!;
        _ops = Permissions.TableOps(def.Table);

        Text = $"{def.Title} — {Permissions.RoleTitle(_user.Role)}";

        DoubleBuffered = true;     // фон-картинка без мерцания
        ResizeRedraw = true;

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.MultiSelect = false;
        GridNumbering.Enable(_grid);   // столбец «№»
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        _grid.BackgroundColor = SystemColors.Window;
        _grid.DataBindingComplete += (_, _) => FormatColumns();
        _grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && _ops.Contains('U')) EditRecord();
        };

        _count.Dock = DockStyle.Top;
        _count.Height = 28;
        _count.TextAlign = ContentAlignment.MiddleLeft;
        _count.Padding = new Padding(2, 0, 0, 0);

        _search.TextChanged += (_, _) =>
        {
            _searchTimer.Stop();
            _searchTimer.Start();           
        };
        //_search.KeyDown += (_, e) =>
        //{
        //    if (e.KeyCode != Keys.Enter) return;
        //    e.SuppressKeyPress = true;
        //    _searchTimer.Stop();
        //    ApplyFilter();
        //};
        _searchColumn.SelectedIndexChanged += (_, _) =>
        {
            if (!_loading) ApplyFilter();
        };
        _searchTimer.Tick += (_, _) =>
        {
            _searchTimer.Stop();
            ApplyFilter();
        };

        // Всё лежит в «карточке»: её ширина подстраивается под таблицу, она стоит по центру окна
        // Сверху вниз: панель кнопок, таблица (высота по числу строк), счётчик записей
        _gridFrame.Dock = DockStyle.Top;
        _gridFrame.Padding = new Padding(1);       // толщина рамки таблицы (0 - без рамки)
        _gridFrame.Controls.Add(_grid);
        _toolbar = BuildToolbar();
        _card.Controls.Add(_count);
        _card.Controls.Add(_gridFrame);
        _card.Controls.Add(_toolbar);
        Controls.Add(_card);
        Resize += (_, _) => LayoutCard();

        Load += (_, _) =>
        {
            LayoutCard();
            LoadData();
        };
        FormClosed += (_, _) =>
        {
            _searchTimer.Dispose();
            _tip.Dispose();
        };
        AppSettings.Apply(this);
        StyleActionButtons();
        

    }

    // Одна строка: кнопки действий слева (по левому краю таблицы), поиск справа (по правому краю)
    private Control BuildToolbar()
    {
        var bar = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(0, 10, 0, 10)
        };
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        FlowLayoutPanel MakeGroup(AnchorStyles anchor, int column)
        {
            var group = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Anchor = anchor,                      // без Top/Bottom: группа по центру строки
                Margin = Padding.Empty,
                BackColor = Color.Transparent
            };
            bar.Controls.Add(group, column, 0);
            return group;
        }

        void Add(FlowLayoutPanel group, Control c, Padding margin)
        {
            c.Anchor = AnchorStyles.Left;             // по центру группы по вертикали
            c.Margin = margin;
            group.Controls.Add(c);
        }

        var left = MakeGroup(AnchorStyles.Left, 0);
        var right = MakeGroup(AnchorStyles.Right, 2);
        var leftMargin = new Padding(0, 2, 8, 2);
        var rightMargin = new Padding(8, 2, 0, 2);

        if (_ops.Contains('C')) Add(left, _btnAdd = MakeButton("Добавить", AddRecord, "Добавить запись (Insert)"), leftMargin);
        if (_ops.Contains('U')) Add(left, _btnEdit = MakeButton("Изменить", EditRecord, "Изменить выбранную запись (F2)"), leftMargin);
        if (_ops.Contains('D')) Add(left, MakeButton("Удалить", DeleteRecord, "Удалить выбранную запись (Delete)"), leftMargin);
        Add(left, _btnRefresh = MakeButton("Обновить", LoadData, "Перечитать данные из базы (F5)"), leftMargin);

        Add(right, _searchColumn, rightMargin);
        Add(right, _search, rightMargin);
        Add(right, MakeButton("Найти", ApplyFilter, "Найти (Enter)", 90), rightMargin);
        Add(right, MakeButton("Очистить", ClearSearch, "Показать все записи", 100), rightMargin);

        _tip.SetToolTip(_search, "Введите текст и нажмите Enter (Ctrl+F — переход к поиску)");
        _tip.SetToolTip(_searchColumn, "В каком столбце искать");
        return bar;
    }

    // Цвета кнопок действий: «Добавить» зелёная, «Изменить» коричневая, «Обновить» золотая
    // («Удалить» красная по теме)
    private void StyleActionButtons()
    {
        var p = AppTheme.Current;

        static void Recolor(Button? b, Color back, Color fore)
        {
            if (b == null) return;
            b.BackColor = back;
            b.ForeColor = fore;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(back, 0.08f);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(back, 0.16f);
        }

        // Рамка таблицы: цвет задаёт тема (системная рамка DataGridView цвет не меняет)
        _grid.BorderStyle = BorderStyle.None;
        _gridFrame.BackColor = p.Accent;

        // С картинкой на фоне кнопки, поиск и счётчик лежат прямо на ней (без бежевой подложки)
        if (SectionBackground.HasImage)
        {
            _card.BackColor = Color.Transparent;
            if (_toolbar != null) _toolbar.BackColor = Color.Transparent;
            _count.BackColor = Color.Transparent;
            _count.ForeColor = Color.FromArgb(245, 235, 220);   // светлый текст на тёмной картинке
        }

        Recolor(_btnAdd, Color.FromArgb(107, 123, 69), Color.White);
        Recolor(_btnEdit, p.Accent, Color.White);
        Recolor(_btnRefresh, Color.FromArgb(209, 164, 100), Color.FromArgb(43, 31, 22));
    }

    // Ширина карточки = ширина столбцов таблицы (не уже минимума и не шире окна), по центру
    private void LayoutCard()
    {
        int available = ClientSize.Width - 24;
        if (available <= 0) return;

        int width = Math.Min(Math.Max(MinCardWidth, _contentWidth), available);
        _card.SetBounds((ClientSize.Width - width) / 2, CardTop, width, Math.Max(0, ClientSize.Height - CardTop));
        FitGridHeight();
    }

    // Когда вокруг таблицы картинка, карточка отступает от верхнего края окна
    private int CardTop => SectionBackground.HasImage ? CardMargin : 0;

    // Фон формы: картинка вокруг карточки (если файла нет, обычный цвет темы)
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (SectionBackground.HasImage) SectionBackground.Paint(e.Graphics, ClientSize);
        else base.OnPaintBackground(e);
    }

    // Высота таблицы по числу строк: рамка заканчивается сразу под последней строкой
    private void FitGridHeight()
    {
        if (_toolbar == null) return;

        int rows = Math.Max(_grid.Rows.Count, 1);
        int wanted = _grid.ColumnHeadersHeight + rows * _grid.RowTemplate.Height + _gridFrame.Padding.Vertical + 2;
        if (_contentWidth > _card.Width) wanted += SystemInformation.HorizontalScrollBarHeight;

        int availableHeight = ClientSize.Height - CardTop - (SectionBackground.HasImage ? CardMargin : 0);
        int max = availableHeight - _toolbar.Height - _count.Height - 4;
        _gridFrame.Height = Math.Max(80, Math.Min(wanted, max));

        // С картинкой карточка заканчивается под счётчиком записей, ниже видна картинка
        _card.Height = SectionBackground.HasImage
            ? Math.Min(_toolbar.Height + _gridFrame.Height + _count.Height + 4, Math.Max(0, availableHeight))
            : Math.Max(0, availableHeight);

        RoundCard();
    }

    // Скруглённые углы карточки (только когда вокруг неё картинка)
    private void RoundCard()
    {
        if (!SectionBackground.HasImage || CardRadius <= 0 || _card.Width <= 0 || _card.Height <= 0)
        {
            _card.Region = null;
            return;
        }

        int d = CardRadius * 2;
        using var path = new GraphicsPath();
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(_card.Width - d, 0, d, d, 270, 90);
        path.AddArc(_card.Width - d, _card.Height - d, d, d, 0, 90);
        path.AddArc(0, _card.Height - d, d, d, 90, 90);
        path.CloseFigure();

        var old = _card.Region;
        _card.Region = new Region(path);
        old?.Dispose();
    }

    private Button MakeButton(string text, Action onClick, string tip, int width = 110)
    {
        var b = new RoundedButton { Text = text, Width = width, Height = 34, CornerRadius = 4 };
        b.Click += (_, _) => onClick();
        _tip.SetToolTip(b, tip);
        return b;
    }

    private void ClearSearch()
    {
        _search.Clear();
        _searchTimer.Stop();
        ApplyFilter();
        _search.Focus();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.F5:
                LoadData();
                return true;
            case Keys.Control | Keys.F:
                _search.Focus();
                _search.SelectAll();
                return true;
            case Keys.Insert when _ops.Contains('C'):
                AddRecord();
                return true;
            case Keys.F2 when _ops.Contains('U'):
                EditRecord();
                return true;
            case Keys.Delete when _grid.Focused && _ops.Contains('D'):
                DeleteRecord();
                return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    // Загрузка данных. Сортировка, поисковая строка и выбранная запись сохраняются.
    private void LoadData()
    {
        try
        {
            string? sort = _view?.Sort;
            object?[]? selectedKeys = Selected() is { } current ? KeysOf(current) : null;

            var table = TableRepository.Load(_def);
            PrepareSearch(table);
            _total = table.Rows.Count;

            _view = table.DefaultView;
            if (!string.IsNullOrEmpty(sort))
            {
                try { _view.Sort = sort; } catch { /* столбец мог измениться */ }
            }

            _grid.DataSource = _view;
            ApplyFilter();
            RestoreSelection(selectedKeys);
        }
        catch (Exception ex)
        {
            AuditLogger.Log(_user.Id, "ERROR", $"Загрузка {_def.Table}: {ex.Message}");
            MessageBox.Show("Не удалось загрузить данные:\n" + DbErrors.Explain(ex), "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // К таблице добавляются скрытые столбцы с текстом так, как его видит пользователь
    // (даты дд.мм.гггг, суммы с разделителями): поиск идёт именно по ним.
    private void PrepareSearch(DataTable table)
    {
        var visible = table.Columns.Cast<DataColumn>()
            .Where(c => !c.ColumnName.StartsWith("__"))
            .ToList();

        for (int i = 0; i < visible.Count; i++)
            table.Columns.Add($"__s{i}", typeof(string));
        table.Columns.Add(SearchAllName, typeof(string));

        foreach (DataRow row in table.Rows)
        {
            var parts = new string[visible.Count];
            for (int i = 0; i < visible.Count; i++)
            {
                parts[i] = DisplayText(row[visible[i]]);
                row[$"__s{i}"] = parts[i];
            }
            row[SearchAllName] = string.Join("\u0001", parts);
        }

        _loading = true;
        try
        {
            string? selected = _searchColumn.SelectedItem as string;
            _searchColumn.Items.Clear();
            _searchColumn.Items.Add(AllColumns);
            foreach (var c in visible) _searchColumn.Items.Add(c.ColumnName);

            int index = selected == null ? -1 : _searchColumn.Items.IndexOf(selected);
            _searchColumn.SelectedIndex = index >= 0 ? index : 0;
        }
        finally
        {
            _loading = false;
        }
    }

    private static string DisplayText(object? value)
    {
        if (value == null || value is DBNull) return "";

        switch (value)
        {
            case DateTime d:
                return d.ToString("dd.MM.yyyy").ToLowerInvariant();
            case DateOnly d:
                return d.ToString("dd.MM.yyyy").ToLowerInvariant();
            case bool b:
                return b ? "да" : "нет";
            case decimal m:
            {
                string shown = m.ToString("N2");
                string compact = shown.Replace("\u00A0", "").Replace(" ", "");
                return $"{shown} {compact} {compact.Replace(',', '.')}".ToLowerInvariant();
            }
            default:
                return (Convert.ToString(value) ?? "").ToLowerInvariant();
        }
    }

    private void FormatColumns()
    {
        foreach (DataGridViewColumn col in _grid.Columns)
        {
            if (col.Name.StartsWith("__"))
            {
                col.Visible = false;
                continue;
            }
            if (col.ValueType == typeof(DateTime)) col.DefaultCellStyle.Format = "dd.MM.yyyy";
            else if (col.ValueType == typeof(decimal)) col.DefaultCellStyle.Format = "N2";
        }

        // Ширина карточки считается по столбцам; последний столбец заполняет остаток
        var visibleColumns = _grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
        if (visibleColumns.Count > 0)
        {
            int total = _grid.RowHeadersWidth + SystemInformation.VerticalScrollBarWidth + 4;
            foreach (var c in visibleColumns)
                total += c.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true);
            _contentWidth = total;

            var last = visibleColumns[^1];
            last.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            last.MinimumWidth = Math.Min(600, Math.Max(100,
                last.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true)));
        }
        LayoutCard();

        if (_grid.CurrentCell == null && _grid.Rows.Count > 0)
        {
            var firstVisible = _grid.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.Visible);
            if (firstVisible != null)
                _grid.CurrentCell = _grid.Rows[0].Cells[firstVisible.Index];
        }
    }

    private void ApplyFilter()
    {
        if (_view == null) return;

        string text = _search.Text.Trim().ToLowerInvariant();
        string filter = "";

        if (text.Length > 0)
        {
            string column = _searchColumn.SelectedIndex > 0
                ? $"__s{_searchColumn.SelectedIndex - 1}"
                : SearchAllName;

            // Каждое слово должно встретиться в строке (в любом порядке)
            var conditions = text
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(w => w.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]"))
                .Select(w => $"[{column}] LIKE '%{w}%'");
            filter = string.Join(" AND ", conditions);
        }

        try
        {
            _view.RowFilter = filter;
        }
        catch (Exception ex)
        {
            _view.RowFilter = "";
            MessageBox.Show("Не удалось выполнить поиск. Измените запрос.\n" + ex.Message, "Поиск",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        _count.Text = text.Length == 0
            ? $"Записей: {_view.Count}"
            : $"Найдено: {_view.Count} из {_total}";
        FitGridHeight();
    }

    private void RestoreSelection(object?[]? keys)
    {
        if (keys == null || _grid.Rows.Count == 0) return;

        var firstVisible = _grid.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.Visible);
        if (firstVisible == null) return;

        foreach (DataGridViewRow row in _grid.Rows)
        {
            if (row.DataBoundItem is not DataRowView view) continue;

            var current = KeysOf(view);
            if (current.Length == keys.Length &&
                current.Zip(keys, (a, b) => Equals(a, b)).All(same => same))
            {
                _grid.CurrentCell = row.Cells[firstVisible.Index];
                return;
            }
        }
    }

    private DataRowView? Selected()
    {
        DataGridViewRow? gridRow = _grid.CurrentRow;
        if (gridRow == null && _grid.SelectedRows.Count > 0)
            gridRow = _grid.SelectedRows[0];
        return gridRow?.DataBoundItem as DataRowView;
    }

    private object?[] KeysOf(DataRowView row)
        => _def.Pk.Select((_, i) => (object?)row[$"__pk{i}"]).ToArray();

    private void AddRecord()
    {
        if (!_ops.Contains('C')) return;

        try
        {
            using var form = new RecordForm(_def, null, values => TableRepository.Insert(_def, values));
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                AuditLogger.Log(_user.Id, "INSERT", _def.Table);
                LoadData();
            }
        }
        catch (Exception ex)
        {
            ShowFormError("добавления", ex);
        }
    }

    private void EditRecord()
    {
        if (!_ops.Contains('U')) return;

        var row = Selected();
        if (row == null)
        {
            MessageBox.Show("Выберите запись в таблице.", "Изменение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            var keys = KeysOf(row);
            using var form = new RecordForm(_def, row, values => TableRepository.Update(_def, keys, values));
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                AuditLogger.Log(_user.Id, "UPDATE", $"{_def.Table}: {string.Join(", ", keys)}");
                LoadData();
            }
        }
        catch (Exception ex)
        {
            ShowFormError("изменения", ex);
        }
    }

    private void DeleteRecord()
    {
        if (!_ops.Contains('D')) return;

        var row = Selected();
        if (row == null)
        {
            MessageBox.Show("Выберите запись в таблице.", "Удаление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var answer = MessageBox.Show(
            "Удалить выбранную запись?\nДействие нельзя отменить.",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        var keys = KeysOf(row);
        try
        {
            TableRepository.Delete(_def, keys);
            AuditLogger.Log(_user.Id, "DELETE", $"{_def.Table}: {string.Join(", ", keys)}");
            LoadData();
        }
        catch (Exception ex)
        {
            AuditLogger.Log(_user.Id, "ERROR", $"Удаление {_def.Table}: {ex.Message}");
            MessageBox.Show(DbErrors.Explain(ex), "Не удалось удалить",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowFormError(string action, Exception ex)
    {
        AuditLogger.Log(_user.Id, "ERROR", $"Окно {action} {_def.Table}: {ex.Message}");
        MessageBox.Show(
            $"Не удалось открыть окно {action}:\n{ex.GetType().Name}: {ex.Message}",
            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
