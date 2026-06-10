using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace lab27
{
    public class MainForm : Form
    {
        private ListBox menuListBox;
        private Button orderButton;
        private Label balanceLabel;
        private NumericUpDown quantitySelector;
        private DataGridView ordersGridView;
        private ComboBox employeeSelector;
        private RichTextBox historyTextBox;
        private StatusStrip statusStrip;

        private List<Employee> employees;
        private List<Dish> dishes;
        private List<Order> orders;
        private int currentEmployeeId = 1;

        private bool isDarkTheme = false;

        public class Employee
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public decimal SubsidyAmount { get; set; }
        }

        public class Dish
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public decimal Price { get; set; }
            public string DisplayName => $"{Category}: {Name} - {Price:F2} руб";
        }

        public class OrderDish
        {
            public string DishName { get; set; }
            public int Quantity { get; set; }
        }

        public class Order
        {
            public int Id { get; set; }
            public int EmployeeId { get; set; }
            public DateTime OrderDate { get; set; }
            public decimal TotalPrice { get; set; }
            public List<OrderDish> Dishes { get; set; } = new List<OrderDish>();
        }

        public MainForm()
        {
            LoadMockData();
            InitializeUI();
            LoadEmployees();
            LoadMenu();
            LoadOrders();
            UpdateBalance();

            // ВАЖНО: Включаем обработку клавиш на форме
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }

        // ГЛАВНЫЙ ОБРАБОТЧИК ГОРЯЧИХ КЛАВИШ
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            // F2 - Заказать
            if (e.KeyCode == Keys.F2)
            {
                e.Handled = true;
                if (orderButton.Enabled)
                {
                    OrderButton_Click(null, null);
                }
                else
                {
                    statusStrip.Items[0].Text = "Сначала выберите блюдо из меню";
                }
            }

            // F5 - Обновить
            else if (e.KeyCode == Keys.F5)
            {
                e.Handled = true;
                RefreshAllData();
                statusStrip.Items[0].Text = "Данные обновлены";
            }

            // Ctrl+L - Светлая тема
            else if (e.Control && e.KeyCode == Keys.L)
            {
                e.Handled = true;
                isDarkTheme = false;
                ToggleTheme();
                statusStrip.Items[0].Text = "Светлая тема";
            }

            // Ctrl+D - Темная тема
            else if (e.Control && e.KeyCode == Keys.D)
            {
                e.Handled = true;
                isDarkTheme = true;
                ToggleTheme();
                statusStrip.Items[0].Text = "Темная тема";
            }

            // Ctrl+O - Сменить сотрудника
            else if (e.Control && e.KeyCode == Keys.O)
            {
                e.Handled = true;
                ChangeEmployee();
            }

            // F1 - Справка
            else if (e.KeyCode == Keys.F1)
            {
                e.Handled = true;
                ShowHelp();
            }

            // Ctrl+R - Быстрый заказ последнего блюда
            else if (e.Control && e.KeyCode == Keys.R)
            {
                e.Handled = true;
                if (menuListBox.SelectedItem != null)
                {
                    OrderButton_Click(null, null);
                }
                else if (menuListBox.Items.Count > 0)
                {
                    menuListBox.SelectedIndex = 0;
                    OrderButton_Click(null, null);
                }
            }
        }

        private void RefreshAllData()
        {
            LoadMenu();
            LoadOrders();
            UpdateBalance();
        }

        private void ChangeEmployee()
        {
            var dialog = new Form
            {
                Text = "Выбор сотрудника",
                Size = new Size(300, 200),
                StartPosition = FormStartPosition.CenterParent
            };

            var listBox = new ListBox { Dock = DockStyle.Fill };
            foreach (var emp in employees)
                listBox.Items.Add(new { emp.Id, emp.FullName, emp.SubsidyAmount });
            listBox.DisplayMember = "FullName";

            var btn = new Button { Text = "Выбрать", Dock = DockStyle.Bottom, Height = 40 };
            btn.Click += (s, ev) => {
                if (listBox.SelectedItem != null)
                {
                    dynamic selected = listBox.SelectedItem;
                    currentEmployeeId = selected.Id;
                    dialog.Close();
                    LoadOrders();
                    UpdateBalance();
                    statusStrip.Items[0].Text = $"Сотрудник: {selected.FullName} | Субсидия: {selected.SubsidyAmount} руб";
                }
            };

            dialog.Controls.Add(listBox);
            dialog.Controls.Add(btn);
            dialog.ShowDialog(this);
        }

        private void ShowHelp()
        {
            MessageBox.Show(
                "═══════════════════════════════════════\n" +
                "     lab27 - Горячие клавиши\n" +
                "═══════════════════════════════════════\n\n" +
                "  F2          →  Заказать выбранное блюдо\n" +
                "  F5          →  Обновить все данные\n" +
                "  Ctrl + L    →  Светлая тема\n" +
                "  Ctrl + D    →  Темная тема\n" +
                "  Ctrl + O    →  Сменить сотрудника\n" +
                "  Ctrl + R    →  Быстрый заказ\n" +
                "  F1          →  Эта справка\n\n" +
                "═══════════════════════════════════════\n" +
                "  Совет: Дважды кликните по заказу\n" +
                "  для просмотра деталей\n" +
                "═══════════════════════════════════════",
                "Справка - Горячие клавиши",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void LoadMockData()
        {
            employees = new List<Employee>
            {
                new Employee { Id = 1, FullName = "Иванов Иван", SubsidyAmount = 500 },
                new Employee { Id = 2, FullName = "Петрова Мария", SubsidyAmount = 600 },
                new Employee { Id = 3, FullName = "Сидоров Алексей", SubsidyAmount = 500 }
            };

            dishes = new List<Dish>
            {
                new Dish { Id = 1, Name = "Борщ", Category = "Суп", Price = 120 },
                new Dish { Id = 2, Name = "Солянка", Category = "Суп", Price = 130 },
                new Dish { Id = 3, Name = "Котлета с пюре", Category = "Горячее", Price = 250 },
                new Dish { Id = 4, Name = "Плов", Category = "Горячее", Price = 230 },
                new Dish { Id = 5, Name = "Цезарь", Category = "Салат", Price = 150 },
                new Dish { Id = 6, Name = "Чай", Category = "Напиток", Price = 40 }
            };

            orders = new List<Order>
            {
                new Order { Id = 1, EmployeeId = 1, OrderDate = DateTime.Now.AddDays(-2), TotalPrice = 370,
                    Dishes = new List<OrderDish> { new OrderDish { DishName = "Борщ", Quantity = 1 }, new OrderDish { DishName = "Котлета с пюре", Quantity = 1 } } }
            };
        }

        private void InitializeUI()
        {
            this.Text = "lab27 - Корпоративное питание";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Верхняя панель
            var topPanel = new Panel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(10) };

            var welcomeLabel = new Label
            {
                Text = "Корпоративное питание",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(10, 25),
                AutoSize = true
            };

            var balanceTitle = new Label { Text = "Доступная субсидия:", Location = new Point(350, 15), AutoSize = true };
            balanceLabel = new Label
            {
                Text = "0 руб",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Green,
                Location = new Point(350, 40),
                AutoSize = true
            };

            var empLabel = new Label { Text = "Сотрудник:", Location = new Point(650, 15), AutoSize = true };
            employeeSelector = new ComboBox
            {
                Location = new Point(650, 40),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            employeeSelector.SelectedIndexChanged += (s, e) => {
                dynamic selected = employeeSelector.SelectedItem;
                currentEmployeeId = selected.Id;
                LoadOrders();
                UpdateBalance();
            };

            topPanel.Controls.AddRange(new Control[] { welcomeLabel, balanceTitle, balanceLabel, empLabel, employeeSelector });

            // Разделитель
            var splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 400
            };

            // Левая панель - меню
            var leftPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var menuTitle = new Label
            {
                Text = "Меню на сегодня",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter
            };

            menuListBox = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11),
                DisplayMember = "DisplayName"
            };
            menuListBox.SelectedIndexChanged += (s, e) => orderButton.Enabled = menuListBox.SelectedItem != null;

            var orderPanel = new Panel { Dock = DockStyle.Bottom, Height = 60 };

            var qtyLabel = new Label { Text = "Количество:", Location = new Point(10, 18), AutoSize = true };
            quantitySelector = new NumericUpDown { Minimum = 1, Maximum = 10, Value = 1, Location = new Point(100, 15), Width = 60 };
            orderButton = new Button
            {
                Text = "Заказать (F2)",
                Location = new Point(200, 12),
                Width = 130,
                Height = 35,
                BackColor = Color.LightGreen,
                Enabled = false
            };
            orderButton.Click += OrderButton_Click;

            orderPanel.Controls.AddRange(new Control[] { qtyLabel, quantitySelector, orderButton });

            leftPanel.Controls.Add(menuListBox);
            leftPanel.Controls.Add(menuTitle);
            leftPanel.Controls.Add(orderPanel);

            // Правая панель - история
            var rightPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var historyTitle = new Label
            {
                Text = "История заказов",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter
            };

            ordersGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            var detailsLabel = new Label
            {
                Text = "Детали заказа (двойной клик по строке):",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 25
            };

            historyTextBox = new RichTextBox
            {
                Dock = DockStyle.Bottom,
                Height = 150,
                ReadOnly = true,
                BackColor = Color.LightYellow
            };

            rightPanel.Controls.Add(ordersGridView);
            rightPanel.Controls.Add(detailsLabel);
            rightPanel.Controls.Add(historyTextBox);
            rightPanel.Controls.Add(historyTitle);

            splitContainer.Panel1.Controls.Add(leftPanel);
            splitContainer.Panel2.Controls.Add(rightPanel);

            // Нижняя панель статуса
            statusStrip = new StatusStrip();
            statusStrip.Items.Add("Готов к работе | F1 - Справка");

            // Сборка формы
            this.Controls.Add(splitContainer);
            this.Controls.Add(topPanel);
            this.Controls.Add(statusStrip);
        }

        private void LoadEmployees()
        {
            employeeSelector.Items.Clear();
            foreach (var emp in employees)
                employeeSelector.Items.Add(new { emp.Id, emp.FullName });
            employeeSelector.DisplayMember = "FullName";
            if (employeeSelector.Items.Count > 0)
                employeeSelector.SelectedIndex = 0;
        }

        private void LoadMenu()
        {
            menuListBox.Items.Clear();
            foreach (var dish in dishes)
                menuListBox.Items.Add(new { dish.Id, dish.Name, dish.Price, dish.DisplayName });
            menuListBox.DisplayMember = "DisplayName";
        }

        private void LoadOrders()
        {
            var employeeOrders = orders.Where(o => o.EmployeeId == currentEmployeeId).OrderByDescending(o => o.OrderDate).ToList();

            var dt = new System.Data.DataTable();
            dt.Columns.Add("Дата", typeof(string));
            dt.Columns.Add("Сумма", typeof(string));
            dt.Columns.Add("Состав", typeof(string));

            foreach (var order in employeeOrders)
            {
                string dishesStr = string.Join(", ", order.Dishes.Select(d => $"{d.DishName} x{d.Quantity}"));
                dt.Rows.Add(order.OrderDate.ToString("dd.MM.yyyy"), $"{order.TotalPrice:F2} руб", dishesStr);
            }

            ordersGridView.DataSource = dt;

            ordersGridView.CellDoubleClick += (s, e) => {
                if (e.RowIndex >= 0 && e.RowIndex < employeeOrders.Count)
                {
                    var order = employeeOrders[e.RowIndex];
                    string detail = $"═══════════════════════════════════\n";
                    detail += $"Заказ #{order.Id}\n";
                    detail += $"Дата: {order.OrderDate:dd.MM.yyyy HH:mm}\n";
                    detail += $"Сумма: {order.TotalPrice:F2} руб\n";
                    detail += $"───────────────────────────────────\n";
                    detail += $"Состав заказа:\n";
                    detail += string.Join("\n", order.Dishes.Select(d => $"  • {d.DishName} x{d.Quantity}"));
                    detail += $"\n═══════════════════════════════════";
                    historyTextBox.Text = detail;
                }
            };
        }

        private void OrderButton_Click(object sender, EventArgs e)
        {
            if (menuListBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите блюдо из меню", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dynamic selected = menuListBox.SelectedItem;
            decimal total = selected.Price * quantitySelector.Value;
            decimal balance = GetCurrentBalance();

            if (total > balance)
            {
                MessageBox.Show($"Недостаточно средств!\nДоступно: {balance:F2} руб\nНужно: {total:F2} руб",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Заказать {selected.Name} x{quantitySelector.Value} на сумму {total:F2} руб?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var newOrder = new Order
                {
                    Id = orders.Count > 0 ? orders.Max(o => o.Id) + 1 : 1,
                    EmployeeId = currentEmployeeId,
                    OrderDate = DateTime.Now,
                    TotalPrice = total,
                    Dishes = new List<OrderDish> { new OrderDish { DishName = selected.Name, Quantity = (int)quantitySelector.Value } }
                };
                orders.Add(newOrder);
                LoadOrders();
                UpdateBalance();
                statusStrip.Items[0].Text = $"✓ Заказ оформлен! Сумма: {total:F2} руб | Спасибо!";

                // Сброс выбора после заказа
                menuListBox.SelectedIndex = -1;
                quantitySelector.Value = 1;
            }
        }

        private decimal GetCurrentBalance()
        {
            var employee = employees.First(e => e.Id == currentEmployeeId);
            decimal spent = orders.Where(o => o.EmployeeId == currentEmployeeId).Sum(o => o.TotalPrice);
            return employee.SubsidyAmount - spent;
        }

        private void UpdateBalance()
        {
            decimal balance = GetCurrentBalance();
            balanceLabel.Text = $"{balance:F2} руб";
            balanceLabel.ForeColor = balance < 0 ? Color.Red : (balance < 100 ? Color.Orange : Color.Green);
        }

        private void ToggleTheme()
        {
            Color backColor = isDarkTheme ? Color.FromArgb(45, 45, 48) : Color.White;
            Color foreColor = isDarkTheme ? Color.White : Color.Black;
            Color gridBack = isDarkTheme ? Color.FromArgb(60, 60, 65) : Color.White;
            Color gridFore = isDarkTheme ? Color.White : Color.Black;

            this.BackColor = backColor;
            this.ForeColor = foreColor;

            menuListBox.BackColor = gridBack;
            menuListBox.ForeColor = gridFore;

            ordersGridView.BackgroundColor = gridBack;
            ordersGridView.ForeColor = gridFore;
            ordersGridView.GridColor = isDarkTheme ? Color.Gray : Color.LightGray;

            historyTextBox.BackColor = isDarkTheme ? Color.FromArgb(50, 50, 55) : Color.LightYellow;
            historyTextBox.ForeColor = foreColor;

            statusStrip.BackColor = isDarkTheme ? Color.FromArgb(60, 60, 65) : SystemColors.Control;
            statusStrip.ForeColor = foreColor;

            orderButton.BackColor = isDarkTheme ? Color.DarkGreen : Color.LightGreen;
        }
    }
}