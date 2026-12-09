using FitnessClub.Models;
using FitnessClub.Services;

namespace FitnessClub.Forms
{
    public class MainForm : Form
    {
        private readonly MemberService memberService;
        private readonly PaymentService paymentService;

        private readonly DataGridView grid = new();
        private readonly TextBox txtName = new();
        private readonly TextBox txtPhone = new();
        private readonly TextBox txtEmail = new();
        private readonly TextBox txtSearch = new();

        private readonly ComboBox cmbPlan = new();
        private readonly DateTimePicker startDate = new();
        private readonly DateTimePicker endDate = new();

        private readonly Label lblTotal = new();
        private readonly Label lblActive = new();
        private readonly Label lblRevenue = new();

        public MainForm()
        {
            Text = "Fitness Club Management System";
            Width = 1100;
            Height = 750;
            StartPosition = FormStartPosition.CenterScreen;

            var dataService = new JsonDataService();
            memberService = new MemberService(dataService);
            paymentService = new PaymentService(dataService);

            BuildInterface();
            RefreshGrid();
        }

        private void BuildInterface()
        {
            var header = new Label
            {
                Text = "FITNESS CLUB MANAGEMENT",
                Font = new Font("Arial", 20, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.DarkSlateBlue,
                ForeColor = Color.White
            };

            Controls.Add(header);

            var dashboard = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 75,
                Padding = new Padding(15)
            };

            lblTotal.Width = 220;
            lblActive.Width = 220;
            lblRevenue.Width = 250;

            dashboard.Controls.Add(lblTotal);
            dashboard.Controls.Add(lblActive);
            dashboard.Controls.Add(lblRevenue);

            Controls.Add(dashboard);

            var searchPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 45,
                Padding = new Padding(10)
            };

            txtSearch.Width = 300;
            txtSearch.PlaceholderText = "Нэр, утас, имэйлээр хайх";

            var btnSearch = new Button
            {
                Text = "Хайх",
                Width = 90
            };
            btnSearch.Click += (s, e) => SearchMembers();

            var btnAll = new Button
            {
                Text = "Бүгд",
                Width = 90
            };
            btnAll.Click += (s, e) =>
            {
                txtSearch.Clear();
                RefreshGrid();
            };

            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnAll);

            Controls.Add(searchPanel);

            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.MultiSelect = false;

            grid.SelectionChanged += (s, e) => LoadSelectedMember();

            Controls.Add(grid);

            var bottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 240,
                Padding = new Padding(15)
            };

            Controls.Add(bottom);

            AddLabel(bottom, "Овог нэр:", 15, 15);
            txtName.SetBounds(110, 12, 220, 27);
            bottom.Controls.Add(txtName);

            AddLabel(bottom, "Утас:", 360, 15);
            txtPhone.SetBounds(420, 12, 180, 27);
            bottom.Controls.Add(txtPhone);

            AddLabel(bottom, "Имэйл:", 630, 15);
            txtEmail.SetBounds(690, 12, 250, 27);
            bottom.Controls.Add(txtEmail);

            AddLabel(bottom, "Багц:", 15, 60);

            cmbPlan.SetBounds(110, 57, 220, 27);
            cmbPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlan.Items.AddRange(new object[]
            {
                "1 сарын эрх",
                "3 сарын эрх",
                "6 сарын эрх",
                "12 сарын эрх"
            });
            cmbPlan.SelectedIndex = 0;
            cmbPlan.SelectedIndexChanged += (s, e) =>
                UpdateEndDate();

            bottom.Controls.Add(cmbPlan);

            AddLabel(bottom, "Эхлэх:", 360, 60);
            startDate.SetBounds(420, 57, 180, 27);
            startDate.ValueChanged += (s, e) => UpdateEndDate();
            bottom.Controls.Add(startDate);

            AddLabel(bottom, "Дуусах:", 630, 60);
            endDate.SetBounds(690, 57, 180, 27);
            bottom.Controls.Add(endDate);

            var btnAdd = CreateButton("Нэмэх", 15, 110);
            btnAdd.Click += (s, e) => AddMember();
            bottom.Controls.Add(btnAdd);

            var btnUpdate = CreateButton("Засах", 130, 110);
            btnUpdate.Click += (s, e) => UpdateMember();
            bottom.Controls.Add(btnUpdate);

            var btnDelete = CreateButton("Устгах", 245, 110);
            btnDelete.Click += (s, e) => DeleteMember();
            bottom.Controls.Add(btnDelete);

            var btnPayment = CreateButton("Төлбөр бүртгэх", 360, 110);
            btnPayment.Click += (s, e) => AddPayment();
            bottom.Controls.Add(btnPayment);

            var btnClear = CreateButton("Цэвэрлэх", 510, 110);
            btnClear.Click += (s, e) => ClearFields();
            bottom.Controls.Add(btnClear);

            UpdateEndDate();
        }

        private void AddLabel(Control parent, string text, int x, int y)
        {
            var label = new Label
            {
                Text = text,
                Left = x,
                Top = y,
                Width = 90,
                Height = 25
            };

            parent.Controls.Add(label);
        }

        private Button CreateButton(string text, int x, int y)
        {
            return new Button
            {
                Text = text,
                Left = x,
                Top = y,
                Width = 105,
                Height = 35
            };
        }

        private void UpdateEndDate()
        {
            int months = cmbPlan.SelectedIndex switch
            {
                0 => 1,
                1 => 3,
                2 => 6,
                3 => 12,
                _ => 1
            };

            endDate.Value = startDate.Value.AddMonths(months);
        }

        private void AddMember()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Нэр болон утасны дугаараа оруулна уу.");
                return;
            }

            var member = new Member
            {
                FullName = txtName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                PlanName = cmbPlan.Text,
                StartDate = startDate.Value.Date,
                EndDate = endDate.Value.Date
            };

            memberService.AddMember(member);

            RefreshGrid();
            ClearFields();

            MessageBox.Show("Гишүүн амжилттай бүртгэгдлээ.");
        }

        private void UpdateMember()
        {
            if (grid.CurrentRow?.DataBoundItem is not Member selected)
            {
                MessageBox.Show("Засах гишүүнээ сонгоно уу.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Нэр болон утас шаардлагатай.");
                return;
            }

            var updated = new Member
            {
                Id = selected.Id,
                FullName = txtName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                PlanName = cmbPlan.Text,
                StartDate = startDate.Value.Date,
                EndDate = endDate.Value.Date
            };

            memberService.UpdateMember(updated);
            RefreshGrid();

            MessageBox.Show("Мэдээлэл шинэчлэгдлээ.");
        }

        private void DeleteMember()
        {
            if (grid.CurrentRow?.DataBoundItem is not Member selected)
            {
                MessageBox.Show("Устгах гишүүнээ сонгоно уу.");
                return;
            }

            var result = MessageBox.Show(
                selected.FullName + " гишүүнийг устгах уу?",
                "Баталгаажуулах",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                memberService.DeleteMember(selected.Id);
                RefreshGrid();
                ClearFields();
            }
        }

        private void SearchMembers()
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                RefreshGrid();
                return;
            }

            grid.DataSource = memberService.SearchMember(keyword)
                .Select(m => new
                {
                    m.Id,
                    m.FullName,
                    m.Phone,
                    m.Email,
                    m.PlanName,
                    m.StartDate,
                    m.EndDate,
                    m.Status
                })
                .ToList();
        }

        private void AddPayment()
        {
            if (grid.CurrentRow?.DataBoundItem is not Member selected)
            {
                MessageBox.Show("Эхлээд гишүүнээ сонгоно уу.");
                return;
            }

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Төлбөрийн дүнг оруулна уу:",
                "Төлбөр бүртгэх",
                "50000");

            if (!decimal.TryParse(input, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Зөв төлбөрийн дүн оруулна уу.");
                return;
            }

            paymentService.AddPayment(new Payment
            {
                MemberId = selected.Id,
                MemberName = selected.FullName,
                Amount = amount,
                PaymentDate = DateTime.Now,
                Description = selected.PlanName
            });

            RefreshDashboard();

            MessageBox.Show("Төлбөр амжилттай бүртгэгдлээ.");
        }

        private void LoadSelectedMember()
        {
            if (grid.CurrentRow?.DataBoundItem is not Member member)
                return;

            txtName.Text = member.FullName;
            txtPhone.Text = member.Phone;
            txtEmail.Text = member.Email;

            int index = cmbPlan.Items.IndexOf(member.PlanName);
            cmbPlan.SelectedIndex = index >= 0 ? index : 0;

            startDate.Value = member.StartDate;
            endDate.Value = member.EndDate;
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();

            cmbPlan.SelectedIndex = 0;
            startDate.Value = DateTime.Today;

            grid.ClearSelection();
            grid.CurrentCell = null;
        }

        private void RefreshGrid()
        {
            grid.DataSource = null;

            grid.DataSource = memberService.Members
                .Select(m => new
                {
                    m.Id,
                    m.FullName,
                    m.Phone,
                    m.Email,
                    m.PlanName,
                    m.StartDate,
                    m.EndDate,
                    m.Status
                })
                .ToList();

            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            lblTotal.Text =
                "Нийт гишүүн: " + memberService.Members.Count;

            lblActive.Text =
                "Идэвхтэй гишүүн: " +
                memberService.Members.Count(m =>
                    m.EndDate.Date >= DateTime.Today);

            lblRevenue.Text =
                "Нийт орлого: " +
                paymentService.GetTotalRevenue().ToString("N0") +
                " ₮";
        }
    }
}
