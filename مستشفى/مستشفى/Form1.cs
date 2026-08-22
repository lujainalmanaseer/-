using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagement.Domain.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // مثل: Doctor, Admin, Housekeeping, Receptionist
        public string Phone { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }

    public class Patient
    {
        public int PatientId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        // ربطه مع الغرفة الموجود فيها المريض
        public int? RoomId { get; set; }
        public DateTime AdmissionDate { get; set; } = DateTime.Now;
        public string DietaryRestrictions { get; set; } = string.Empty; // ملاحظات الوجبات الغذائية
    }

    public class Room
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty; // رقم الغرفة مثل 102
        public string Department { get; set; } = string.Empty;  // القسم مثل: الجراحة، الأطفال
        public string Status { get; set; } = "Available";      // Available, Occupied, Contaminated, CleaningInProcess
    }

    public class HousekeepingTask
    {
        public int TaskId { get; set; }
        public int RoomId { get; set; }                         // الغرفة المراد تنظيفها
        public int? AssignedCleanerId { get; set; }             // رقم عامل النظافة المسؤول
        public string Status { get; set; } = "Pending";          // Pending, InProgress, Completed
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }
    }

    public class MedicalEquipment
    {
        public int EquipmentId { get; set; }
        public string Name { get; set; } = string.Empty;        // اسم الجهاز مثل: ECG Machine, Ventilator
        public string SerialNumber { get; set; } = string.Empty;
        public int CurrentRoomId { get; set; }                 // مكان الجهاز حالياً
        public string Status { get; set; } = "Operational";     // Operational, MaintenanceRequired, OutOfService
        public DateTime LastMaintenanceDate { get; set; }
    }
}

namespace مستشفى
{
    public partial class Form1 : Form
    {
        private Panel pnlHeader;
        private Panel pnlSidebar;
        private Panel pnlWorkspace; // تُستخدم أيضاً كمساحة عرض المحتوى القابل للتبديل
        private Label lblTitle;
        private Label lblWelcome;

        public Form1()
        {
            // لا يوجد ملف Designer مرفق مع هذا الكود، لذا تم الاعتماد بالكامل
            // على الإنشاء البرمجي للواجهة عبر SetupCustomUI بدل InitializeComponent().
            SetupCustomUI();
        }

        private void SetupCustomUI()
        {
            // 1. إعدادات الشاشة الرئيسية الأساسية
            this.Size = new Size(1280, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hospital Management System - نظام إدارة المستشفى";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            // 2. إنشاء القائمة الجانبية (Sidebar)
            pnlSidebar = new Panel
            {
                Name = "pnlSidebar",
                Width = 240,
                Dock = DockStyle.Right,
                BackColor = Color.FromArgb(24, 43, 73)
            };

            // 3. إنشاء الشريط العلوي (Header)
            pnlHeader = new Panel
            {
                Name = "pnlHeader",
                Height = 70,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(100, 180, 240)
            };

            // عنوان النظام في الشريط العلوي
            lblTitle = new Label
            {
                Name = "lblTitle",
                Text = "🏥 نظام إدارة المستشفى الذكي",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 18)
            };
            pnlHeader.Controls.Add(lblTitle);

            // إنشاء قائمة اختيار اللغة في الشريط العلوي
            ComboBox cmbLanguage = new ComboBox
            {
                Name = "cmbLanguage",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 110,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(1120, 20)
            };
            cmbLanguage.Items.AddRange(new object[] { "العربية", "English" });
            cmbLanguage.SelectedIndex = 0;
            cmbLanguage.SelectedIndexChanged += CmbLanguage_SelectedIndexChanged;
            pnlHeader.Controls.Add(cmbLanguage);

            // 4. إنشاء مساحة العمل المركزية (Workspace / Content Area)
            pnlWorkspace = new Panel
            {
                Name = "pnlWorkspace",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            lblWelcome = new Label
            {
                Name = "lblWelcome",
                Text = "أهلاً بك في لوحة التحكم الرئيسية\nاختر من القائمة الجانبية لبدء العمل",
                ForeColor = Color.FromArgb(50, 60, 70),
                Font = new Font("Segoe UI", 14, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(300, 250),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlWorkspace.Controls.Add(lblWelcome);

            // 5. إضافة الأزرار إلى القائمة الجانبية
            AddSidebarButton("إدارة المرضى", 100, "Patients");
            AddSidebarButton("الكادر الطبي", 160, "MedicalStaff");
            AddSidebarButton("إدارة الغرف", 220, "Rooms");
            AddSidebarButton("خدمات النظافة", 280, "Housekeeping");
            AddSidebarButton("قسم الولادة والأطفال", 340, "Delivery");
            AddSidebarButton("إدارة الأجهزة الطبية", 400, "Equipment");

            // 6. ترتيب العناصر داخل الشاشة الرئيسية
            this.Controls.Add(pnlWorkspace);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);
        }

        private void AddSidebarButton(string text, int topPosition, string name)
        {
            Button btn = new Button
            {
                Name = "btn" + name,
                Text = text,
                Top = topPosition,
                Left = 10,
                Width = 220,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += SidebarButton_Click;

            pnlSidebar.Controls.Add(btn);
        }

        // دالة واحدة موحّدة لمعالجة الضغط على أي زر من القائمة الجانبية
        // (تم حذف النسخة المكررة التي كانت تسبب خطأ ترجمة CS0111)
        private void SidebarButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button btn)) return;

            // 1. مسح المحتوى القديم من مساحة العرض
            pnlWorkspace.Controls.Clear();

            // 2. تحديد الشاشة المطلوب عرضها حسب اسم الزر
            UserControl uc = null;

            switch (btn.Name)
            {
                case "btnPatients":
                    uc = new PatientsControl();
                    break;
                case "btnMedicalStaff":
                    uc = new MedicalStaffControl();
                    break;
                case "btnRooms":
                    uc = new RoomsControl();
                    break;
                case "btnHousekeeping":
                    uc = new HousekeepingControl();
                    break;
                case "btnDelivery":
                    uc = new DeliveryBookingControl();
                    break;
                case "btnEquipment":
                    uc = new EquipmentControl();
                    break;
            }

            if (uc != null)
            {
                uc.Dock = DockStyle.Fill;
                pnlWorkspace.Controls.Add(uc);
                uc.BringToFront();
            }
        }

        private void CmbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(sender is ComboBox cmb)) return;

            if (cmb.SelectedIndex == 0) // العربية
            {
                this.RightToLeft = RightToLeft.Yes;
                this.RightToLeftLayout = true;

                lblTitle.Text = "🏥 نظام إدارة المستشفى الذكي";

                foreach (Control ctrl in pnlSidebar.Controls)
                {
                    if (ctrl is Button btn)
                    {
                        switch (btn.Name)
                        {
                            case "btnPatients": btn.Text = "إدارة المرضى"; break;
                            case "btnMedicalStaff": btn.Text = "الكادر الطبي"; break;
                            case "btnRooms": btn.Text = "إدارة الغرف"; break;
                            case "btnHousekeeping": btn.Text = "خدمات النظافة"; break;
                            case "btnDelivery": btn.Text = "قسم الولادة والأطفال"; break;
                            case "btnEquipment": btn.Text = "إدارة الأجهزة الطبية"; break;
                        }
                    }
                }
            }
            else // English
            {
                this.RightToLeft = RightToLeft.No;
                this.RightToLeftLayout = false;

                lblTitle.Text = "🏥 Smart Hospital Management System";

                foreach (Control ctrl in pnlSidebar.Controls)
                {
                    if (ctrl is Button btn)
                    {
                        switch (btn.Name)
                        {
                            case "btnPatients": btn.Text = "Patients Management"; break;
                            case "btnMedicalStaff": btn.Text = "Medical Staff"; break;
                            case "btnRooms": btn.Text = "Rooms Management"; break;
                            case "btnHousekeeping": btn.Text = "Housekeeping"; break;
                            case "btnDelivery": btn.Text = "Maternity & Delivery"; break;
                            case "btnEquipment": btn.Text = "Medical Equipment"; break;
                        }
                    }
                }
            }
        }
    }

    // ==========================================================
    // شاشة إدارة الأجهزة والمعدات الطبية
    // ==========================================================
    public class EquipmentControl : UserControl
    {
        private DataGridView dgvEquipment;
        private TextBox txtName;
        private TextBox txtSerial;
        private ComboBox cmbStatus;
        private Button btnAdd;
        private Button btnDelete;
        private Label lblTitle;

        public EquipmentControl()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;
            this.RightToLeft = RightToLeft.Yes;

            // 1. عنوان الصفحة
            lblTitle = new Label
            {
                Text = "🩺 إدارة الأجهزة والمعدات الطبية",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 43, 73),
                Location = new Point(20, 20),
                AutoSize = true
            };

            // 2. نموذج الإدخال (Inputs)
            Label lblName = new Label { Text = "اسم الجهاز:", Location = new Point(700, 70), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtName = new TextBox { Location = new Point(520, 67), Width = 170, Font = new Font("Segoe UI", 10) };

            Label lblSerial = new Label { Text = "الرقم التسلسلي:", Location = new Point(400, 70), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtSerial = new TextBox { Location = new Point(220, 67), Width = 170, Font = new Font("Segoe UI", 10) };

            Label lblStatus = new Label { Text = "الحالة:", Location = new Point(700, 110), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbStatus = new ComboBox { Location = new Point(520, 107), Width = 170, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new string[] { "يعمل (Operational)", "يحتاج صيانه (Maintenance)", "خارج الخدمة (OutOfService)" });
            cmbStatus.SelectedIndex = 0;

            // 3. أزرار الأوامر
            btnAdd = new Button
            {
                Text = "إضافة جهاز",
                Location = new Point(370, 105),
                Width = 120,
                Height = 32,
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            btnDelete = new Button
            {
                Text = "حذف المحدد",
                Location = new Point(240, 105),
                Width = 120,
                Height = 32,
                BackColor = Color.FromArgb(192, 57, 43), // أحمر (تم تصحيح القيمة من 492 غير الصالحة)
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            // 4. جدول عرض الأجهزة (Grid)
            dgvEquipment = new DataGridView
            {
                Location = new Point(20, 160),
                Size = new Size(760, 380),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(245, 247, 250),
                BorderStyle = BorderStyle.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            dgvEquipment.Columns.Add("Name", "اسم الجهاز");
            dgvEquipment.Columns.Add("Serial", "الرقم التسلسلي");
            dgvEquipment.Columns.Add("Status", "الحالة الفنية");

            dgvEquipment.Rows.Add("جهاز تخطيط القلب (ECG)", "SN-99821", "يعمل (Operational)");
            dgvEquipment.Rows.Add("جهاز التنفس الصناعي", "SN-44102", "يحتاج صيانه (Maintenance)");

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblSerial);
            this.Controls.Add(txtSerial);
            this.Controls.Add(lblStatus);
            this.Controls.Add(cmbStatus);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnDelete);
            this.Controls.Add(dgvEquipment);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtSerial.Text))
            {
                MessageBox.Show("الرجاء تعبئة جميع الحقول!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvEquipment.Rows.Add(txtName.Text, txtSerial.Text, cmbStatus.SelectedItem.ToString());
            txtName.Clear();
            txtSerial.Clear();
            MessageBox.Show("تمت إضافة الجهاز بنجاح ✨", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.SelectedRows.Count > 0)
            {
                dgvEquipment.Rows.RemoveAt(dgvEquipment.SelectedRows[0].Index);
                MessageBox.Show("تم حذف الجهاز المحدد.", "حذف", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("يرجى تحديد جهاز من الجدول لحذفه!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    // ==========================================================
    // شاشة حجز مواعيد الولادة واختيار الطبيب المشرف
    // ==========================================================
    public class DeliveryBookingControl : UserControl
    {
        private ComboBox cbDoctors;
        private ComboBox cbDeliveryType;
        private TextBox txtPatientName;
        private DateTimePicker dtpDueDate;
        private DataGridView dgvBookings;
        private Button btnBook;

        public DeliveryBookingControl()
        {
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            this.Dock = DockStyle.Fill;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            Label lblTitle = new Label
            {
                Text = "👶 حجز مواعيد طابق الولادة واختيار الطبيب المشرف",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(136, 14, 79),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblPatient = new Label { Text = "اسم المريضة:", Location = new Point(650, 65), AutoSize = true };
            txtPatientName = new TextBox { Location = new Point(450, 60), Width = 180 };

            Label lblDoctor = new Label { Text = "الطبيب المشرف:", Location = new Point(350, 65), AutoSize = true };
            cbDoctors = new ComboBox { Location = new Point(150, 60), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cbDoctors.Items.AddRange(new string[] {
                "د. سارة الأحمد (استشارية نسائية وتوليد)",
                "د. ريم العبدالله (أخصائية جراحة توليد)",
                "د. محمد العلي (استشاري طب الجنين)",
                "د. ليلى حسن (أخصائية نسائية)"
            });
            cbDoctors.SelectedIndex = 0;

            Label lblType = new Label { Text = "نوع الإجراء:", Location = new Point(650, 115), AutoSize = true };
            cbDeliveryType = new ComboBox { Location = new Point(450, 110), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cbDeliveryType.Items.AddRange(new string[] { "ولادة طبيعية", "ولادة قيصرية (مجدولة)", "متابعة حمل حرِج" });
            cbDeliveryType.SelectedIndex = 0;

            Label lblDate = new Label { Text = "تاريخ الولادة المتوقع:", Location = new Point(310, 115), AutoSize = true };
            dtpDueDate = new DateTimePicker { Location = new Point(100, 110), Width = 200, Format = DateTimePickerFormat.Short };

            btnBook = new Button
            {
                Text = "تأكيد حجز الموعد والطبيب 📑",
                Location = new Point(450, 160),
                Width = 380,
                Height = 40,
                BackColor = Color.FromArgb(194, 24, 91),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Click += BtnBook_Click;

            dgvBookings = new DataGridView
            {
                Location = new Point(20, 220),
                Size = new Size(840, 320),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                ReadOnly = true
            };
            dgvBookings.Columns.Add("Patient", "اسم المريضة");
            dgvBookings.Columns.Add("Doctor", "الطبيب المشرف");
            dgvBookings.Columns.Add("Type", "نوع الولادة");
            dgvBookings.Columns.Add("Date", "الموعد المتوقع");

            this.Controls.AddRange(new Control[] {
                lblTitle, lblPatient, txtPatientName,
                lblDoctor, cbDoctors,
                lblType, cbDeliveryType,
                lblDate, dtpDueDate,
                btnBook, dgvBookings
            });
        }

        private void BtnBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatientName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المريضة قبل الحجز!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvBookings.Rows.Add(
                txtPatientName.Text,
                cbDoctors.SelectedItem.ToString(),
                cbDeliveryType.SelectedItem.ToString(),
                dtpDueDate.Value.ToShortDateString()
            );

            MessageBox.Show("تم حجز موعد الولادة وتثبيت الطبيب المشرف بنجاح! 👶✨", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtPatientName.Clear();
        }
    }

    // ==========================================================
    // شاشة إدارة الغرف - الوجبات وكشف الممرضين
    // ==========================================================
    public class RoomsControl : UserControl
    {
        private ComboBox cbServices;
        private Panel pnlContentArea;

        public RoomsControl()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Dock = DockStyle.Fill;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            Label lblTitle = new Label
            {
                Text = "🛏️ إدارة الغرف - الخدمات والرعاية الطبيّة",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 45, 65),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblSelect = new Label
            {
                Text = "اختر الخدمة المطلوبة ⬇️:",
                Location = new Point(700, 65),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            cbServices = new ComboBox
            {
                Location = new Point(380, 60),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            cbServices.Items.AddRange(new string[] {
                "🍽️ تسليم الوجبات ومواعيد الطعام",
                "🩺 كشف الممرضين وسجل الأدوية"
            });
            cbServices.SelectedIndex = 0;
            cbServices.SelectedIndexChanged += CbServices_SelectedIndexChanged;

            pnlContentArea = new Panel
            {
                Location = new Point(20, 110),
                Size = new Size(850, 460),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BorderStyle = BorderStyle.FixedSingle
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSelect);
            this.Controls.Add(cbServices);
            this.Controls.Add(pnlContentArea);

            ShowMealsUI();
        }

        private void CbServices_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlContentArea.Controls.Clear();
            if (cbServices.SelectedIndex == 0)
                ShowMealsUI();
            else
                ShowNurseMedicationUI();
        }

        private void ShowMealsUI()
        {
            Label lblHeader = new Label { Text = "📋 جدول الوجبات والأنظمة الغذائية للمرضى", Location = new Point(15, 10), Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true };

            Label lblPatient = new Label { Text = "اسم المريضة:", Location = new Point(730, 45), AutoSize = true };
            TextBox txtPatient = new TextBox { Location = new Point(570, 42), Width = 150 };

            Label lblDisease = new Label { Text = "التشخيص/المرض:", Location = new Point(440, 45), AutoSize = true };
            TextBox txtDisease = new TextBox { Location = new Point(280, 42), Width = 150 };

            Label lblMeal = new Label { Text = "نوع الوجبة المسموحة:", Location = new Point(700, 85), AutoSize = true };
            TextBox txtMeal = new TextBox { Location = new Point(480, 82), Width = 200 };

            Label lblTime = new Label { Text = "ساعة التسليم:", Location = new Point(360, 85), AutoSize = true };
            DateTimePicker dtpTime = new DateTimePicker { Location = new Point(180, 82), Width = 170, Format = DateTimePickerFormat.Time, ShowUpDown = true };

            Button btnAddMeal = new Button { Text = "تسجيل موعد الوجبة 🍽️", Location = new Point(20, 80), Width = 150, Height = 32, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            DataGridView dgv = new DataGridView { Location = new Point(15, 125), Size = new Size(815, 310), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, BackgroundColor = Color.White };
            dgv.Columns.Add("Patient", "اسم المريضة");
            dgv.Columns.Add("Disease", "المرض");
            dgv.Columns.Add("Meal", "نوع الوجبة");
            dgv.Columns.Add("Time", "موعد التسليم");

            btnAddMeal.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtPatient.Text)) { MessageBox.Show("يرجى إدخال اسم المريضة!"); return; }
                dgv.Rows.Add(txtPatient.Text, txtDisease.Text, txtMeal.Text, dtpTime.Value.ToShortTimeString());
                txtPatient.Clear(); txtDisease.Clear(); txtMeal.Clear();
                MessageBox.Show("تم تثبيت موعد الوجبة بنجاح! 🥗");
            };

            pnlContentArea.Controls.AddRange(new Control[] { lblHeader, lblPatient, txtPatient, lblDisease, txtDisease, lblMeal, txtMeal, lblTime, dtpTime, btnAddMeal, dgv });
        }

        private void ShowNurseMedicationUI()
        {
            Label lblHeader = new Label { Text = "🩺 كشف جولة الممرضين وتسجيل العلاجات", Location = new Point(15, 10), Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true };

            Label lblPatient = new Label { Text = "اسم المريضة:", Location = new Point(730, 45), AutoSize = true };
            TextBox txtPatient = new TextBox { Location = new Point(570, 42), Width = 150 };

            Label lblDisease = new Label { Text = "حالة المريضة/المرض:", Location = new Point(420, 45), AutoSize = true };
            TextBox txtDisease = new TextBox { Location = new Point(260, 42), Width = 150 };

            Label lblTaken = new Label { Text = "أدوية تم إعطاؤها ✔️:", Location = new Point(690, 85), AutoSize = true };
            TextBox txtTaken = new TextBox { Location = new Point(480, 82), Width = 200 };

            Label lblPending = new Label { Text = "أدوية متبقية/مستحقة ⏳:", Location = new Point(320, 85), AutoSize = true };
            TextBox txtPending = new TextBox { Location = new Point(110, 82), Width = 200 };

            Button btnSaveNurse = new Button { Text = "حفظ الكشف 📝", Location = new Point(15, 80), Width = 90, Height = 32, BackColor = Color.DarkSlateBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            DataGridView dgv = new DataGridView { Location = new Point(15, 125), Size = new Size(815, 310), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, BackgroundColor = Color.White };
            dgv.Columns.Add("Patient", "اسم المريضة");
            dgv.Columns.Add("Disease", "التشخيص");
            dgv.Columns.Add("Taken", "الأدوية المأخوذة");
            dgv.Columns.Add("Pending", "الأدوية المتبقية");

            btnSaveNurse.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtPatient.Text)) { MessageBox.Show("يرجى إدخال اسم المريضة!"); return; }
                dgv.Rows.Add(txtPatient.Text, txtDisease.Text, txtTaken.Text, txtPending.Text);
                txtPatient.Clear(); txtDisease.Clear(); txtTaken.Clear(); txtPending.Clear();
                MessageBox.Show("تم تسجيل كشف الممرضين والعلاجات بنجاح! 💉");
            };

            pnlContentArea.Controls.AddRange(new Control[] { lblHeader, lblPatient, txtPatient, lblDisease, txtDisease, lblTaken, txtTaken, lblPending, txtPending, btnSaveNurse, dgv });
        }
    }

    // ==========================================================
    // شاشة إدارة المرضى والسجلات الطبية
    // ==========================================================
    public class PatientsControl : UserControl
    {
        private ComboBox cbPatientSections;
        private Panel pnlContentArea;

        public PatientsControl()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Dock = DockStyle.Fill;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            Label lblTitle = new Label
            {
                Text = "👨‍⚕️ إدارة المرضى والسجلات الطبية",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 45, 65),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblSelect = new Label
            {
                Text = "اختر السجل المطلوب ⬇️:",
                Location = new Point(700, 65),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            cbPatientSections = new ComboBox
            {
                Location = new Point(380, 60),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            cbPatientSections.Items.AddRange(new string[] {
                "📜 السجل الطبي التاريخي (منذ الولادة)",
                "🏥 السجل المرضي الحالي والزيارة"
            });
            cbPatientSections.SelectedIndex = 0;
            cbPatientSections.SelectedIndexChanged += CbPatientSections_SelectedIndexChanged;

            pnlContentArea = new Panel
            {
                Location = new Point(20, 110),
                Size = new Size(850, 460),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BorderStyle = BorderStyle.FixedSingle
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSelect);
            this.Controls.Add(cbPatientSections);
            this.Controls.Add(pnlContentArea);

            ShowMedicalHistoryUI();
        }

        private void CbPatientSections_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlContentArea.Controls.Clear();
            if (cbPatientSections.SelectedIndex == 0)
                ShowMedicalHistoryUI();
            else
                ShowCurrentVisitUI();
        }

        private void ShowMedicalHistoryUI()
        {
            Label lblHeader = new Label { Text = "📋 تسجيل السجل الطبي الشامل للمريض (منذ الولادة والتاريخ المرضي السابق)", Location = new Point(15, 10), Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true };

            Label lblName = new Label { Text = "اسم المريض:", Location = new Point(730, 45), AutoSize = true };
            TextBox txtName = new TextBox { Location = new Point(570, 42), Width = 150 };

            Label lblHistory = new Label { Text = "الأمراض والإصابات السابقة (حتى الخفيفة كالرشح):", Location = new Point(480, 85), AutoSize = true };
            TextBox txtHistory = new TextBox { Location = new Point(15, 82), Width = 450 };

            Label lblMeds = new Label { Text = "الأدوية والعلاجات السابقة:", Location = new Point(600, 125), AutoSize = true };
            TextBox txtMeds = new TextBox { Location = new Point(150, 122), Width = 440 };

            Button btnSave = new Button { Text = "تثبيت السجل 💾", Location = new Point(15, 120), Width = 120, Height = 32, BackColor = Color.Teal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            DataGridView dgv = new DataGridView { Location = new Point(15, 165), Size = new Size(815, 275), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, BackgroundColor = Color.White };
            dgv.Columns.Add("Patient", "اسم المريض");
            dgv.Columns.Add("History", "السجل الطبي والإصابات");
            dgv.Columns.Add("PastMeds", "الأدوية السابقة");

            btnSave.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("يرجى إدخال اسم المريض!"); return; }
                dgv.Rows.Add(txtName.Text, txtHistory.Text, txtMeds.Text);
                txtName.Clear(); txtHistory.Clear(); txtMeds.Clear();
                MessageBox.Show("تم حفظ السجل الطبي التاريخي بنجاح! 📑");
            };

            pnlContentArea.Controls.AddRange(new Control[] { lblHeader, lblName, txtName, lblHistory, txtHistory, lblMeds, txtMeds, btnSave, dgv });
        }

        private void ShowCurrentVisitUI()
        {
            Label lblHeader = new Label { Text = "🩺 تسجيل الحالة المرضية الحالية، العلاج المصروف، والإقامة", Location = new Point(15, 10), Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true };

            Label lblName = new Label { Text = "اسم المريض:", Location = new Point(730, 45), AutoSize = true };
            TextBox txtName = new TextBox { Location = new Point(570, 42), Width = 150 };

            Label lblDiag = new Label { Text = "المرض/التشخيص الحالي:", Location = new Point(420, 45), AutoSize = true };
            TextBox txtDiag = new TextBox { Location = new Point(250, 42), Width = 160 };

            Label lblMeds = new Label { Text = "الدواء المصروف حالياً:", Location = new Point(680, 85), AutoSize = true };
            TextBox txtMeds = new TextBox { Location = new Point(440, 82), Width = 230 };

            Label lblType = new Label { Text = "نوع الإقامة:", Location = new Point(350, 85), AutoSize = true };
            ComboBox cbStay = new ComboBox { Location = new Point(200, 82), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cbStay.Items.AddRange(new string[] { "حالة يومية (بدون مبيت)", "مبيت بالمستشفى" });
            cbStay.SelectedIndex = 0;

            Label lblDays = new Label { Text = "أيام العلاج:", Location = new Point(120, 85), AutoSize = true };
            TextBox txtDays = new TextBox { Location = new Point(15, 82), Width = 100, Text = "0" };

            cbStay.SelectedIndexChanged += (s, ev) =>
            {
                if (cbStay.SelectedIndex == 0) { txtDays.Text = "0 (بدون مبيت)"; txtDays.Enabled = false; }
                else { txtDays.Text = "1"; txtDays.Enabled = true; }
            };

            Button btnSave = new Button { Text = "تسجيل الزيارة 📝", Location = new Point(15, 40), Width = 150, Height = 32, BackColor = Color.DarkSlateBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            DataGridView dgv = new DataGridView { Location = new Point(15, 125), Size = new Size(815, 315), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, BackgroundColor = Color.White };
            dgv.Columns.Add("Patient", "اسم المريض");
            dgv.Columns.Add("Diag", "المرض الحالي");
            dgv.Columns.Add("Meds", "العلاج المصروف");
            dgv.Columns.Add("Stay", "نوع الإقامة");
            dgv.Columns.Add("Days", "أيام العلاج");

            btnSave.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("يرجى إدخال اسم المريض!"); return; }
                dgv.Rows.Add(txtName.Text, txtDiag.Text, txtMeds.Text, cbStay.SelectedItem.ToString(), txtDays.Text);
                txtName.Clear(); txtDiag.Clear(); txtMeds.Clear();
                MessageBox.Show("تم تسجيل بيانات الزيارة الحالية بنجاح! 🏥");
            };

            pnlContentArea.Controls.AddRange(new Control[] { lblHeader, lblName, txtName, lblDiag, txtDiag, lblMeds, txtMeds, lblType, cbStay, lblDays, txtDays, btnSave, dgv });
        }
    }

    // ==========================================================
    // شاشة خدمات النظافة والتطهير الدوري
    // ==========================================================
    public class HousekeepingControl : UserControl
    {
        private ComboBox cbHousekeepingSections;
        private Panel pnlContentArea;

        public HousekeepingControl()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Dock = DockStyle.Fill;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            Label lblTitle = new Label
            {
                Text = "🧹 خدمات النظافة والتطهير الدوري",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 45, 65),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblSelect = new Label
            {
                Text = "اختر الخدمة المطلوب عرضها ⬇️:",
                Location = new Point(680, 65),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            cbHousekeepingSections = new ComboBox
            {
                Location = new Point(360, 60),
                Width = 310,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            cbHousekeepingSections.Items.AddRange(new string[] {
                "👷 كادر عمال النظافة (الأسماء الكاملة)",
                "⏱️ جدول التنظيف الدوري للممرات (كل ساعة)"
            });
            cbHousekeepingSections.SelectedIndex = 0;
            cbHousekeepingSections.SelectedIndexChanged += CbHousekeepingSections_SelectedIndexChanged;

            pnlContentArea = new Panel
            {
                Location = new Point(20, 110),
                Size = new Size(850, 460),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BorderStyle = BorderStyle.FixedSingle
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSelect);
            this.Controls.Add(cbHousekeepingSections);
            this.Controls.Add(pnlContentArea);

            ShowWorkersListUI();
        }

        private void CbHousekeepingSections_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlContentArea.Controls.Clear();
            if (cbHousekeepingSections.SelectedIndex == 0)
                ShowWorkersListUI();
            else
                ShowCorridorScheduleUI();
        }

        private void ShowWorkersListUI()
        {
            Label lblHeader = new Label { Text = "👷 كادر عمال النظافة في المستشفى", Location = new Point(15, 10), Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true };

            Label lblWorkerName = new Label { Text = "اسم المشرف:", Location = new Point(710, 45), AutoSize = true };
            TextBox txtWorkerName = new TextBox { Location = new Point(510, 42), Width = 190 };

            Label lblShift = new Label { Text = "وردية العمل:", Location = new Point(410, 45), AutoSize = true };
            ComboBox cbShift = new ComboBox { Location = new Point(270, 42), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            cbShift.Items.AddRange(new string[] { "صباحية (6ص - 2ظ)", "مسائية (2ظ - 10م)", "ليلية (10م - 6ص)" });
            cbShift.SelectedIndex = 0;

            Button btnAddWorker = new Button { Text = "تسجيل عامل جديد", Location = new Point(15, 40), Width = 150, Height = 32, BackColor = Color.DarkSeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            DataGridView dgvWorkers = new DataGridView { Location = new Point(15, 90), Size = new Size(815, 350), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, BackgroundColor = Color.White };
            dgvWorkers.Columns.Add("WorkerName", "اسم العامل الكامل");
            dgvWorkers.Columns.Add("Shift", "وردية العمل");
            dgvWorkers.Columns.Add("Status", "نوع العمل");

            btnAddWorker.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtWorkerName.Text)) { MessageBox.Show("يرجى إدخال الاسم الكامل للعامل!"); return; }
                dgvWorkers.Rows.Add(txtWorkerName.Text, cbShift.SelectedItem.ToString(), "على رأس العمل ✔️");
                txtWorkerName.Clear();
                MessageBox.Show("تمت إضافة العامل لكادر النظافة بنجاح!");
            };

            pnlContentArea.Controls.AddRange(new Control[] { lblHeader, lblWorkerName, txtWorkerName, lblShift, cbShift, btnAddWorker, dgvWorkers });
        }

        private void ShowCorridorScheduleUI()
        {
            Label lblHeader = new Label { Text = "⏱️ جدول التطهير والتنظيف الدوري للممرات (تحديث كل ساعة)", Location = new Point(15, 10), Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true };

            Label lblCorridor = new Label { Text = "الممر / الطابق:", Location = new Point(730, 45), AutoSize = true };
            TextBox txtCorridor = new TextBox { Location = new Point(570, 42), Width = 150 };

            Label lblWorker = new Label { Text = "العامل المسؤول:", Location = new Point(450, 45), AutoSize = true };
            TextBox txtWorker = new TextBox { Location = new Point(290, 42), Width = 150 };

            Label lblHour = new Label { Text = "ساعة التنظيف:", Location = new Point(730, 85), AutoSize = true };
            DateTimePicker dtpHour = new DateTimePicker { Location = new Point(570, 82), Width = 150, Format = DateTimePickerFormat.Time, ShowUpDown = true };

            Label lblStatus = new Label { Text = "حالة التنظيف:", Location = new Point(450, 85), AutoSize = true };
            ComboBox cbStatus = new ComboBox { Location = new Point(290, 82), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cbStatus.Items.AddRange(new string[] { "تم التنظيف والتطهير ✔️", "قيد التنظيف ⏳", "مطلوب إعادة تنظيف ⚠️" });
            cbStatus.SelectedIndex = 0;

            Button btnLogCheck = new Button { Text = "تسجيل جولة التنظيف", Location = new Point(15, 80), Width = 170, Height = 32, BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            DataGridView dgvSchedule = new DataGridView { Location = new Point(15, 125), Size = new Size(815, 315), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, BackgroundColor = Color.White };
            dgvSchedule.Columns.Add("Corridor", "الممر / الطابق");
            dgvSchedule.Columns.Add("Worker", "العامل المسؤول");
            dgvSchedule.Columns.Add("Hour", "ساعة التنظيف الدوري");
            dgvSchedule.Columns.Add("Status", "حالة النظافة والتطهير");

            btnLogCheck.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtCorridor.Text) || string.IsNullOrWhiteSpace(txtWorker.Text))
                {
                    MessageBox.Show("يرجى إدخال اسم الممر واسم العامل المسؤول!");
                    return;
                }
                dgvSchedule.Rows.Add(txtCorridor.Text, txtWorker.Text, dtpHour.Value.ToShortTimeString(), cbStatus.SelectedItem.ToString());
                txtCorridor.Clear(); txtWorker.Clear();
                MessageBox.Show("تم تثبيت جولة التنظيف الدوري للممر بنجاح!");
            };

            pnlContentArea.Controls.AddRange(new Control[] { lblHeader, lblCorridor, txtCorridor, lblWorker, txtWorker, lblHour, dtpHour, lblStatus, cbStatus, btnLogCheck, dgvSchedule });
        }
    }

    // ==========================================================
    // شاشة إدارة الكوادر الطبية والإدارية
    // ==========================================================
    public class MedicalStaffControl : UserControl
    {
        private ComboBox cbStaffCategory;
        private Panel pnlContentArea;

        public MedicalStaffControl()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Dock = DockStyle.Fill;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            Label lblTitle = new Label
            {
                Text = "👨‍⚕️ إدارة الكوادر الطبية والإدارية",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 45, 65),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblSelect = new Label
            {
                Text = "اختر الفئة الطبية / الإدارية ⬇️:",
                Location = new Point(670, 65),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            cbStaffCategory = new ComboBox
            {
                Location = new Point(360, 60),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                Cursor = Cursors.Hand
            };

            cbStaffCategory.Items.AddRange(new string[] {
                "🩺 الأطباء (التخصصات والملفات)",
                "💉 التمريض (المواقع والأقسام)",
                "🧪 مسؤولين المختبرات",
                "🏃 مسؤولين العلاج الطبيعي / الفيزيائي",
                "🦷 أطباء الأسنان",
                "🗂️ موظفي الاستقبال والتسجيل"
            });
            cbStaffCategory.SelectedIndex = 0;
            cbStaffCategory.SelectedIndexChanged += CbStaffCategory_SelectedIndexChanged;

            pnlContentArea = new Panel
            {
                Location = new Point(20, 110),
                Size = new Size(850, 460),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BorderStyle = BorderStyle.FixedSingle
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSelect);
            this.Controls.Add(cbStaffCategory);
            this.Controls.Add(pnlContentArea);

            ShowStaffForm("الأطباء", "التخصص الطبي:");
        }

        private void CbStaffCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlContentArea.Controls.Clear();
            string category = cbStaffCategory.SelectedItem.ToString();

            if (category.Contains("الأطباء"))
                ShowStaffForm("الأطباء", "التخصص الطبي:");
            else if (category.Contains("التمريض"))
                ShowStaffForm("التمريض", "موقع العمل / القسم:");
            else if (category.Contains("المختبرات"))
                ShowStaffForm("المختبرات", "نوع التحاليل / القسم:");
            else if (category.Contains("العلاج الطبيعي"))
                ShowStaffForm("العلاج الطبيعي", "موقع العيادة / القسم:");
            else if (category.Contains("الأسنان"))
                ShowStaffForm("أطباء الأسنان", "تخصص الأسنان (جراحة/تقويم..):");
            else
                ShowStaffForm("الاستقبال", "شباك / مكتب التسجيل:");
        }

        private void ShowStaffForm(string roleName, string customLabelText)
        {
            Label lblHeader = new Label { Text = $"📋 سجل بيانات كادر: {roleName}", Location = new Point(15, 10), Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true };

            Label lblName = new Label { Text = "الاسم الكامل:", Location = new Point(740, 45), AutoSize = true };
            TextBox txtName = new TextBox { Location = new Point(570, 42), Width = 160 };

            Label lblCustom = new Label { Text = customLabelText, Location = new Point(410, 45), AutoSize = true };
            TextBox txtCustom = new TextBox { Location = new Point(230, 42), Width = 170 };

            Label lblGradYear = new Label { Text = "سنة التخرج:", Location = new Point(740, 85), AutoSize = true };
            TextBox txtGradYear = new TextBox { Location = new Point(620, 82), Width = 110 };

            Label lblExp = new Label { Text = "سنوات الخدمة بالمستشفى:", Location = new Point(460, 85), AutoSize = true };
            TextBox txtExp = new TextBox { Location = new Point(370, 82), Width = 80 };

            Label lblDays = new Label { Text = "أيام الدوام:", Location = new Point(250, 85), AutoSize = true };
            TextBox txtDays = new TextBox { Location = new Point(15, 82), Width = 230, Text = "الأحد - الخميس" };

            Label lblShift = new Label { Text = "نظام المناوبة:", Location = new Point(730, 125), AutoSize = true };
            ComboBox cbShift = new ComboBox { Location = new Point(550, 122), Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
            cbShift.Items.AddRange(new string[] { "صباحي ثوابت", "مناوبة ليلية A", "مناوبة ليلية B", "24 ساعة on-call" });
            cbShift.SelectedIndex = 0;

            Button btnSave = new Button { Text = "تسجيل الموظف 💾", Location = new Point(15, 120), Width = 160, Height = 32, BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            DataGridView dgv = new DataGridView { Location = new Point(15, 165), Size = new Size(815, 275), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, BackgroundColor = Color.White };
            dgv.Columns.Add("Name", "الاسم الكامل");
            dgv.Columns.Add("Detail", customLabelText.Replace(":", ""));
            dgv.Columns.Add("GradYear", "سنة التخرج");
            dgv.Columns.Add("Exp", "خبرة المستشفى");
            dgv.Columns.Add("Days", "أيام الدوام");
            dgv.Columns.Add("Shift", "المناوبة");

            btnSave.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("يرجى إدخال الاسم!"); return; }
                dgv.Rows.Add(txtName.Text, txtCustom.Text, txtGradYear.Text, txtExp.Text + " سنوات", txtDays.Text, cbShift.SelectedItem.ToString());
                txtName.Clear(); txtCustom.Clear(); txtGradYear.Clear(); txtExp.Clear();
                MessageBox.Show($"تم حفظ بيانات الموظف بنجاح في قسم {roleName}! 👨‍⚕️");
            };

            pnlContentArea.Controls.AddRange(new Control[] { lblHeader, lblName, txtName, lblCustom, txtCustom, lblGradYear, txtGradYear, lblExp, txtExp, lblDays, txtDays, lblShift, cbShift, btnSave, dgv });
        }
    }
}