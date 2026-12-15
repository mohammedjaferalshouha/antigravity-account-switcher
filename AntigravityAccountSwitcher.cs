using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using FILETIME = System.Runtime.InteropServices.ComTypes.FILETIME;

[assembly: AssemblyTitle("Antigravity Account Switcher")]
[assembly: AssemblyDescription("Local account switcher for the Antigravity Windows app")]
[assembly: AssemblyCompany("Local Utility")]
[assembly: AssemblyProduct("Antigravity Account Switcher")]
[assembly: AssemblyVersion("1.2.0.0")]
[assembly: AssemblyFileVersion("1.2.0.0")]

namespace AntigravityAccountSwitcherPortable
{
    internal static class Localization
    {
        private static readonly KeyValuePair<string, string>[] Translations =
        {
            new KeyValuePair<string, string>("الحسابات لا تنتقل داخل الفلاشة؛ يجب تسجيلها مرة واحدة على كل جهاز لأن ويندوز يحمي بيانات الاعتماد لكل جهاز ومستخدم.", "Accounts are not carried on the flash drive. Add them once on each computer because Windows protects credentials per device and user."),
            new KeyValuePair<string, string>("يجب إغلاق جميع نوافذ Antigravity قبل تبديل الحساب.\r\n\r\nاحفظ أي عمل جارٍ وانتظر انتهاء المهام، ثم اضغط نعم.", "All Antigravity windows must be closed before switching accounts.\r\n\r\nSave your work, wait for running tasks to finish, then select Yes."),
            new KeyValuePair<string, string>("هل تريد حذف الحساب المحفوظ «", "Do you want to delete the saved account \""),
            new KeyValuePair<string, string>("» من المبدّل؟\r\n\r\nلن تُحذف ملفات المشاريع أو المحادثات.", "\" from the switcher?\r\n\r\nProject and conversation files will not be deleted."),
            new KeyValuePair<string, string>("أضف حساباتك مرة واحدة، ثم بدّل بينها دون تسجيل خروج ودخول يدوي.", "Add your accounts once, then switch between them without repeated sign-out and sign-in."),
            new KeyValuePair<string, string>("بعد ظهور البريد الصحيح في صفحة الحساب، ارجع إلى هذه الرسالة واضغط موافق.", "After the correct email appears on the account page, return to this message and select OK."),
            new KeyValuePair<string, string>("لم يكتمل تسجيل الدخول بعد. أكمل التسجيل ثم اضغط موافق مرة أخرى.", "Sign-in is not complete. Finish signing in, then select OK again."),
            new KeyValuePair<string, string>("سجّل الدخول الآن بالحساب الجديد داخل Antigravity.", "Sign in with the new account in Antigravity now."),
            new KeyValuePair<string, string>("اضغط إلغاء للتراجع وإعادة الحساب السابق.", "Select Cancel to restore the previous account."),
            new KeyValuePair<string, string>("تم تثبيت البرنامج محليًا وإنشاء اختصاره على سطح المكتب.", "The app was installed locally and a desktop shortcut was created."),
            new KeyValuePair<string, string>("تم حفظ الحساب وإنشاء اختصاره على سطح المكتب.", "The account was saved and its desktop shortcut was created."),
            new KeyValuePair<string, string>("تم حفظ الحساب النشط وإنشاء اختصاره على سطح المكتب.", "The current account was saved and its desktop shortcut was created."),
            new KeyValuePair<string, string>("لا توجد حسابات محفوظة. اضغط «إضافة حساب جديد» للبدء.", "No accounts are saved. Select Add New Account to begin."),
            new KeyValuePair<string, string>("اكتب اسمًا مختصرًا بحروف إنجليزية أو أرقام أو شرطة فقط:", "Enter a short name using English letters, numbers, or hyphens only:"),
            new KeyValuePair<string, string>("اسم الحساب المحفوظ (إنجليزية أو أرقام أو شرطة فقط):", "Saved account name (English letters, numbers, or hyphens only):"),
            new KeyValuePair<string, string>("اسم الاختصار على سطح المكتب (يمكن استخدام العربية أو الإنجليزية):", "Desktop shortcut name (Arabic or English allowed):"),
            new KeyValuePair<string, string>("اتركه فارغًا لاستخدام الاسم الافتراضي.", "Leave blank to use the default name."),
            new KeyValuePair<string, string>("الاسم غير صالح. استخدم حروفًا إنجليزية أو أرقامًا أو شرطة، دون مسافات.", "Invalid name. Use English letters, numbers, or hyphens without spaces."),
            new KeyValuePair<string, string>("اسم الاختصار غير صالح. تجنّب الرموز الممنوعة في أسماء ملفات ويندوز.", "Invalid shortcut name. Avoid characters disallowed in Windows filenames."),
            new KeyValuePair<string, string>("اسم الاختصار مستخدم لحساب آخر أو لاختصار البرنامج. اختر اسمًا مختلفًا.", "This shortcut name is already used by another account or the app shortcut. Choose another name."),
            new KeyValuePair<string, string>("يوجد حساب محفوظ بهذا الاسم. اختر اسمًا مختلفًا.", "An account with this name is already saved. Choose another name."),
            new KeyValuePair<string, string>("لا يوجد حساب نشط مسجّل الدخول حاليًا في Antigravity.", "No active signed-in account was found in Antigravity."),
            new KeyValuePair<string, string>("تعذر تشغيل الحساب:", "Could not launch the account:"),
            new KeyValuePair<string, string>("تعذر حفظ الحساب النشط:", "Could not save the current account:"),
            new KeyValuePair<string, string>("تعذرت إضافة الحساب:", "Could not add the account:"),
            new KeyValuePair<string, string>("تعذرت إعادة التسمية:", "Could not rename:"),
            new KeyValuePair<string, string>("تعذر إنشاء الاختصار:", "Could not create the shortcut:"),
            new KeyValuePair<string, string>("تعذر حذف الحساب:", "Could not delete the account:"),
            new KeyValuePair<string, string>("تعذر تثبيت البرنامج:", "Could not install the app:"),
            new KeyValuePair<string, string>("تم التثبيت بنجاح.\r\n\r\nالموقع:", "Installation completed successfully.\r\n\r\nLocation:"),
            new KeyValuePair<string, string>("تمت إعادة التسمية بنجاح.", "Renamed successfully."),
            new KeyValuePair<string, string>("أُلغيت إضافة الحساب وأُعيد الحساب السابق.", "Account setup was canceled and the previous account was restored."),
            new KeyValuePair<string, string>("لم يتم العثور على Antigravity. ثبّت البرنامج أولًا ثم حاول مرة أخرى.", "Antigravity was not found. Install it first, then try again."),
            new KeyValuePair<string, string>("إدارة حسابات Antigravity", "Manage Antigravity Accounts"),
            new KeyValuePair<string, string>("مبدّل حسابات Antigravity", "Antigravity Account Switcher"),
            new KeyValuePair<string, string>("تشغيل الحساب المحدد", "Launch Selected Account"),
            new KeyValuePair<string, string>("حفظ الحساب النشط حاليًا", "Save Current Account"),
            new KeyValuePair<string, string>("إضافة حساب جديد", "Add New Account"),
            new KeyValuePair<string, string>("إعادة التسمية", "Rename"),
            new KeyValuePair<string, string>("إعادة تسمية الحساب والاختصار", "Rename Account and Shortcut"),
            new KeyValuePair<string, string>("إنشاء اختصار للحساب", "Create Account Shortcut"),
            new KeyValuePair<string, string>("حذف الحساب المحفوظ", "Delete Saved Account"),
            new KeyValuePair<string, string>("تثبيت على هذا الكمبيوتر", "Install on This Computer"),
            new KeyValuePair<string, string>("تحديث النسخة المثبتة", "Update Installed Version"),
            new KeyValuePair<string, string>("الحسابات المحفوظة", "Saved Accounts"),
            new KeyValuePair<string, string>("تحديث القائمة", "Refresh List"),
            new KeyValuePair<string, string>("طريقة الاستخدام", "How to Use"),
            new KeyValuePair<string, string>("اسم الحساب الجديد", "New Account Name"),
            new KeyValuePair<string, string>("اسم الحساب النشط حاليًا", "Current Account Name"),
            new KeyValuePair<string, string>("تسجيل الحساب الجديد", "Sign In New Account"),
            new KeyValuePair<string, string>("تأكيد إغلاق البرنامج", "Confirm App Closure"),
            new KeyValuePair<string, string>("تأكيد الحذف", "Confirm Deletion"),
            new KeyValuePair<string, string>("اكتملت الإضافة", "Account Added"),
            new KeyValuePair<string, string>("اكتمل الحفظ", "Account Saved"),
            new KeyValuePair<string, string>("اكتمل التثبيت", "Installation Complete"),
            new KeyValuePair<string, string>("لم يكتمل التسجيل", "Sign-in Incomplete"),
            new KeyValuePair<string, string>("اسم غير صالح", "Invalid Name"),
            new KeyValuePair<string, string>("اسم اختصار غير صالح", "Invalid Shortcut Name"),
            new KeyValuePair<string, string>("اسم الاختصار مستخدم", "Shortcut Name Already Used"),
            new KeyValuePair<string, string>("الاسم مستخدم", "Name Already Used"),
            new KeyValuePair<string, string>("عدد الحسابات المحفوظة:", "Saved accounts:"),
            new KeyValuePair<string, string>("تم تشغيل الحساب:", "Launched account:"),
            new KeyValuePair<string, string>("تم حفظ الحساب النشط:", "Saved current account:"),
            new KeyValuePair<string, string>("تمت إعادة التسمية:", "Renamed:"),
            new KeyValuePair<string, string>("تم إنشاء الاختصار:", "Shortcut created:"),
            new KeyValuePair<string, string>("أُلغي التبديل.", "Switch canceled."),
            new KeyValuePair<string, string>("تعذر التحقق من حفظ الحساب.", "Could not verify that the account was saved."),
            new KeyValuePair<string, string>("الحساب المطلوب غير محفوظ على هذا الجهاز.", "The requested account is not saved on this device."),
            new KeyValuePair<string, string>("تعذر إغلاق البرنامج بالكامل.", "Could not close the app completely."),
            new KeyValuePair<string, string>("تعذر الوصول إلى خدمة اختصارات ويندوز.", "Could not access the Windows shortcut service."),
            new KeyValuePair<string, string>("تعذرت قراءة بيانات اعتماد الحساب.", "Could not read the account credentials."),
            new KeyValuePair<string, string>("تعذر حفظ بيانات اعتماد الحساب.", "Could not save the account credentials."),
            new KeyValuePair<string, string>("اسم الحساب غير صالح.", "The account name is invalid."),
            new KeyValuePair<string, string>("اسم الاختصار غير صالح.", "The shortcut name is invalid."),
            new KeyValuePair<string, string>("اسم الاختصار مستخدم لحساب آخر أو لاختصار البرنامج.", "This shortcut name is already used by another account or the app shortcut."),
            new KeyValuePair<string, string>("يوجد حساب محفوظ بهذا الاسم.", "An account with this name is already saved."),
            new KeyValuePair<string, string>("مثال: account3 أو work-account", "Example: account3 or work-account"),
            new KeyValuePair<string, string>("موافق", "OK"),
            new KeyValuePair<string, string>("حفظ", "Save"),
            new KeyValuePair<string, string>("إلغاء", "Cancel"),
            new KeyValuePair<string, string>("خطأ", "Error"),
            new KeyValuePair<string, string>("١. ثبّت البرنامج محليًا عند تشغيله من الفلاشة.", "1. Install the app locally when running it from a flash drive."),
            new KeyValuePair<string, string>("٢. لحفظ الحساب المسجّل دخوله الآن، اضغط «حفظ الحساب النشط حاليًا».", "2. To save the currently signed-in account, select Save Current Account."),
            new KeyValuePair<string, string>("٣. لإضافة حساب جديد آخر، اضغط «إضافة حساب جديد» ثم سجّل الدخول داخل Antigravity.", "3. To add another account, select Add New Account and sign in inside Antigravity."),
            new KeyValuePair<string, string>("٤. بعد ظهور البريد الصحيح، ارجع إلى رسالة المبدّل واضغط موافق.", "4. After the correct email appears, return to the switcher message and select OK."),
            new KeyValuePair<string, string>("٥. لتبديل الحساب لاحقًا، حدده واضغط «تشغيل الحساب المحدد» أو استخدم اختصاره، ويمكنك تعديل اسمه أو اسم اختصاره من «إعادة التسمية».", "5. To switch later, select the account and choose Launch Selected Account or use its shortcut. Use Rename to change its account or shortcut name.")
        };

        public static bool IsArabic
        {
            get
            {
                try
                {
                    if (File.Exists(LanguagePath))
                    {
                        return !File.ReadAllText(LanguagePath).Trim()
                            .Equals("en", StringComparison.OrdinalIgnoreCase);
                    }
                }
                catch
                {
                }
                return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
                    .Equals("ar", StringComparison.OrdinalIgnoreCase);
            }
        }

        private static string LanguagePath
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "AntigravityAccountSwitcher",
                    "language.txt");
            }
        }

        public static string TranslateText(string text)
        {
            if (IsArabic || string.IsNullOrEmpty(text))
            {
                return text;
            }
            foreach (KeyValuePair<string, string> item in
                Translations.OrderByDescending(pair => pair.Key.Length))
            {
                text = text.Replace(item.Key, item.Value);
            }
            return text;
        }

        public static void Apply(Form form)
        {
            form.RightToLeft = IsArabic ? RightToLeft.Yes : RightToLeft.No;
            form.RightToLeftLayout = IsArabic;
            ApplyControls(form.Controls);
            form.Text = TranslateText(form.Text);
        }

        private static void ApplyControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                control.Text = TranslateText(control.Text);
                if (control.HasChildren)
                {
                    ApplyControls(control.Controls);
                }
            }
        }

        public static void Toggle()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LanguagePath));
            File.WriteAllText(LanguagePath, IsArabic ? "en" : "ar");
        }
    }

    internal sealed class LocalizedLabel : Label
    {
        public override string Text
        {
            get { return base.Text; }
            set { base.Text = Localization.TranslateText(value); }
        }
    }

    internal sealed class LocalizedButton : Button
    {
        public override string Text
        {
            get { return base.Text; }
            set { base.Text = Localization.TranslateText(value); }
        }
    }

    internal static class LocalizedMessageBox
    {
        public static DialogResult Show(
            string text,
            string caption,
            MessageBoxButtons buttons,
            MessageBoxIcon icon,
            MessageBoxDefaultButton defaultButton,
            MessageBoxOptions options)
        {
            return MessageBox.Show(
                Localization.TranslateText(text),
                Localization.TranslateText(caption),
                buttons,
                icon,
                defaultButton,
                Localization.IsArabic ? MessageBoxOptions.RtlReading : 0);
        }

        public static DialogResult Show(
            IWin32Window owner,
            string text,
            string caption,
            MessageBoxButtons buttons,
            MessageBoxIcon icon)
        {
            return MessageBox.Show(
                owner,
                Localization.TranslateText(text),
                Localization.TranslateText(caption),
                buttons,
                icon,
                MessageBoxDefaultButton.Button1,
                Localization.IsArabic ? MessageBoxOptions.RtlReading : 0);
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length == 2 && args[0].Equals("--launch", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    AccountOperations.LaunchAccount(args[1], null);
                }
                catch (Exception ex)
                {
                    LocalizedMessageBox.Show(
                        "تعذر تشغيل الحساب:\r\n\r\n" + ex.Message,
                        "مبدّل حسابات Antigravity",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error,
                        MessageBoxDefaultButton.Button1,
                        MessageBoxOptions.RtlReading);
                }
                return;
            }

            Application.Run(new MainForm());
        }
    }

    internal sealed class MainForm : Form
    {
        private sealed class AccountListItem
        {
            public string AccountName { get; private set; }
            public string DisplayName { get; private set; }

            public AccountListItem(string accountName, string displayName)
            {
                AccountName = accountName;
                DisplayName = displayName;
            }

            public override string ToString()
            {
                return DisplayName;
            }
        }

        private readonly ListBox accountsList;
        private readonly LocalizedLabel statusLabel;
        private readonly Button launchButton;
        private readonly Button saveCurrentButton;
        private readonly Button addButton;
        private readonly Button renameButton;
        private readonly Button deleteButton;
        private readonly Button shortcutButton;
        private readonly Button installButton;
        private readonly Button refreshButton;
        private readonly Button helpButton;

        public MainForm()
        {
            Text = "مبدّل حسابات Antigravity";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(680, 610);
            Size = new Size(760, 620);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(246, 248, 252);

            var title = new Label
            {
                Text = "إدارة حسابات Antigravity",
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 24)
            };

            var subtitle = new Label
            {
                Text = "أضف حساباتك مرة واحدة، ثم بدّل بينها دون تسجيل خروج ودخول يدوي.",
                AutoSize = true,
                ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point(33, 72)
            };

            var accountsLabel = new Label
            {
                Text = "الحسابات المحفوظة",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(33, 108)
            };

            accountsList = new ListBox
            {
                Location = new Point(32, 140),
                Size = new Size(432, 342),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                IntegralHeight = false,
                Font = new Font("Segoe UI", 11F)
            };
            accountsList.DoubleClick += delegate { LaunchSelectedAccount(); };
            accountsList.SelectedIndexChanged += delegate { UpdateButtons(); };

            launchButton = MakeButton("تشغيل الحساب المحدد", 490, 140, true);
            launchButton.Click += delegate { LaunchSelectedAccount(); };

            saveCurrentButton = MakeButton("حفظ الحساب النشط حاليًا", 490, 184, false);
            saveCurrentButton.Click += delegate { SaveCurrentAccount(); };

            addButton = MakeButton("إضافة حساب جديد", 490, 228, false);
            addButton.Click += delegate { AddAccount(); };

            renameButton = MakeButton("إعادة التسمية", 490, 272, false);
            renameButton.Click += delegate { RenameSelectedAccount(); };

            shortcutButton = MakeButton("إنشاء اختصار للحساب", 490, 316, false);
            shortcutButton.Click += delegate { CreateSelectedShortcut(); };

            deleteButton = MakeButton("حذف الحساب المحفوظ", 490, 360, false);
            deleteButton.Click += delegate { DeleteSelectedAccount(); };

            installButton = MakeButton("تثبيت على هذا الكمبيوتر", 490, 418, false);
            installButton.Click += delegate { InstallLocally(); };

            refreshButton = MakeButton("تحديث القائمة", 490, 462, false);
            refreshButton.Click += delegate { RefreshAccounts(); };

            helpButton = MakeButton("طريقة الاستخدام", 490, 506, false);
            helpButton.Click += delegate { ShowHelp(); };

            statusLabel = new LocalizedLabel
            {
                AutoSize = false,
                Location = new Point(32, 496),
                Size = new Size(432, 54),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                ForeColor = Color.FromArgb(60, 60, 60)
            };

            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(accountsLabel);
            Controls.Add(accountsList);
            Controls.Add(launchButton);
            Controls.Add(saveCurrentButton);
            Controls.Add(addButton);
            Controls.Add(renameButton);
            Controls.Add(shortcutButton);
            Controls.Add(deleteButton);
            Controls.Add(installButton);
            Controls.Add(refreshButton);
            Controls.Add(helpButton);
            Controls.Add(statusLabel);

            var languageButton = new Button
            {
                Text = Localization.IsArabic ? "English" : "العربية",
                Location = new Point(590, 24),
                Size = new Size(120, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            languageButton.Click += delegate
            {
                Localization.Toggle();
                Application.Restart();
            };
            Controls.Add(languageButton);
            Localization.Apply(this);
            languageButton.Text = Localization.IsArabic ? "English" : "العربية";

            Shown += delegate
            {
                RefreshAccounts();
                UpdateInstallationStatus();
            };
        }

        private Button MakeButton(string text, int x, int y, bool primary)
        {
            var button = new LocalizedButton
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(220, 36),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            if (primary)
            {
                button.BackColor = Color.FromArgb(47, 99, 210);
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
            }
            else
            {
                button.BackColor = Color.White;
                button.ForeColor = Color.FromArgb(30, 30, 30);
                button.FlatAppearance.BorderColor = Color.FromArgb(205, 210, 220);
            }

            return button;
        }

        private AccountListItem SelectedAccountItem
        {
            get { return accountsList.SelectedItem as AccountListItem; }
        }

        private string SelectedAccountName
        {
            get
            {
                AccountListItem item = SelectedAccountItem;
                return item != null ? item.AccountName : null;
            }
        }

        private static string GetAccountDisplayName(string accountName)
        {
            string custom = ShortcutStore.GetCustomName(accountName);
            if (!string.IsNullOrEmpty(custom) && PortableInstaller.IsValidShortcutName(custom))
            {
                return custom;
            }

            return accountName;
        }

        private bool SelectAccountByName(string accountName)
        {
            if (string.IsNullOrEmpty(accountName))
            {
                return false;
            }

            for (int index = 0; index < accountsList.Items.Count; index++)
            {
                AccountListItem item = accountsList.Items[index] as AccountListItem;
                if (item != null &&
                    string.Equals(item.AccountName, accountName, StringComparison.OrdinalIgnoreCase))
                {
                    accountsList.SelectedIndex = index;
                    return true;
                }
            }

            return false;
        }

        private void RefreshAccounts()
        {
            string selected = SelectedAccountName;
            accountsList.Items.Clear();

            foreach (string account in CredentialVault.ListAccounts())
            {
                accountsList.Items.Add(new AccountListItem(account, GetAccountDisplayName(account)));
            }

            if (!SelectAccountByName(selected) && accountsList.Items.Count > 0)
            {
                accountsList.SelectedIndex = 0;
            }

            statusLabel.Text = accountsList.Items.Count == 0
                ? "لا توجد حسابات محفوظة. اضغط «إضافة حساب جديد» للبدء."
                : "عدد الحسابات المحفوظة: " + accountsList.Items.Count;

            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool hasSelection = SelectedAccountItem != null;
            launchButton.Enabled = hasSelection;
            renameButton.Enabled = hasSelection;
            shortcutButton.Enabled = hasSelection;
            deleteButton.Enabled = hasSelection;
        }

        private void SaveCurrentAccount()
        {
            if (!AccountOperations.HasActiveAccount())
            {
                LocalizedMessageBox.Show(
                    this,
                    "لا يوجد حساب نشط مسجّل الدخول حاليًا في Antigravity.",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (var dialog = new AccountNameDialog("اسم الحساب النشط حاليًا"))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                string accountName = dialog.AccountName;
                try
                {
                    AccountOperations.SaveCurrentAccount(accountName);
                    RefreshAccounts();
                    SelectAccountByName(accountName);
                    statusLabel.Text = "تم حفظ الحساب النشط: " + GetAccountDisplayName(accountName);
                    LocalizedMessageBox.Show(
                        this,
                        "تم حفظ الحساب النشط وإنشاء اختصاره على سطح المكتب.",
                        "اكتمل الحفظ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    LocalizedMessageBox.Show(
                        this,
                        "تعذر حفظ الحساب النشط:\r\n\r\n" + ex.Message,
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void RenameSelectedAccount()
        {
            string account = SelectedAccountName;
            if (string.IsNullOrEmpty(account))
            {
                return;
            }

            string currentShortcutName = PortableInstaller.GetShortcutName(account);
            using (var dialog = new RenameAccountDialog(account, currentShortcutName))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                string newAccountName = dialog.NewAccountName;
                string newShortcutName = dialog.NewShortcutName;
                if (string.Equals(account, newAccountName, StringComparison.Ordinal) &&
                    string.Equals(currentShortcutName, newShortcutName, StringComparison.Ordinal))
                {
                    return;
                }

                try
                {
                    AccountOperations.RenameAccount(account, newAccountName, newShortcutName);
                    RefreshAccounts();
                    SelectAccountByName(newAccountName);
                    statusLabel.Text = "تمت إعادة التسمية: " + GetAccountDisplayName(newAccountName);
                    LocalizedMessageBox.Show(
                        this,
                        "تمت إعادة التسمية بنجاح.",
                        "إعادة التسمية",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    LocalizedMessageBox.Show(
                        this,
                        "تعذرت إعادة التسمية:\r\n\r\n" + ex.Message,
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void AddAccount()
        {
            using (var dialog = new AccountNameDialog())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                string accountName = dialog.AccountName;
                try
                {
                    AccountOperations.AddAccount(accountName, this);
                    RefreshAccounts();
                    SelectAccountByName(accountName);
                    LocalizedMessageBox.Show(
                        this,
                        "تم حفظ الحساب وإنشاء اختصاره على سطح المكتب.",
                        "اكتملت الإضافة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (OperationCanceledException)
                {
                    statusLabel.Text = "أُلغيت إضافة الحساب وأُعيد الحساب السابق.";
                }
                catch (Exception ex)
                {
                    LocalizedMessageBox.Show(
                        this,
                        "تعذرت إضافة الحساب:\r\n\r\n" + ex.Message,
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void LaunchSelectedAccount()
        {
            AccountListItem item = SelectedAccountItem;
            if (item == null || string.IsNullOrEmpty(item.AccountName))
            {
                return;
            }

            try
            {
                AccountOperations.LaunchAccount(item.AccountName, this);
                statusLabel.Text = "تم تشغيل الحساب: " + item.DisplayName;
            }
            catch (OperationCanceledException)
            {
                statusLabel.Text = "أُلغي التبديل.";
            }
            catch (Exception ex)
            {
                LocalizedMessageBox.Show(
                    this,
                    "تعذر تشغيل الحساب:\r\n\r\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CreateSelectedShortcut()
        {
            string account = SelectedAccountName;
            if (string.IsNullOrEmpty(account))
            {
                return;
            }

            try
            {
                string shortcutPath = PortableInstaller.CreateAccountShortcut(account);
                statusLabel.Text = "تم إنشاء الاختصار: " + Path.GetFileName(shortcutPath);
            }
            catch (Exception ex)
            {
                LocalizedMessageBox.Show(
                    this,
                    "تعذر إنشاء الاختصار:\r\n\r\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DeleteSelectedAccount()
        {
            AccountListItem item = SelectedAccountItem;
            if (item == null || string.IsNullOrEmpty(item.AccountName))
            {
                return;
            }

            DialogResult answer = LocalizedMessageBox.Show(
                this,
                "هل تريد حذف الحساب المحفوظ «" + item.DisplayName + "» من المبدّل؟\r\n\r\nلن تُحذف ملفات المشاريع أو المحادثات.",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                CredentialVault.Delete(CredentialVault.AccountTarget(item.AccountName));
                PortableInstaller.DeleteAccountShortcut(item.AccountName);
                RefreshAccounts();
            }
            catch (Exception ex)
            {
                LocalizedMessageBox.Show(
                    this,
                    "تعذر حذف الحساب:\r\n\r\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void InstallLocally()
        {
            try
            {
                string installedPath = PortableInstaller.InstallApplication();
                statusLabel.Text = "تم تثبيت البرنامج محليًا وإنشاء اختصاره على سطح المكتب.";
                LocalizedMessageBox.Show(
                    this,
                    "تم التثبيت بنجاح.\r\n\r\nالموقع:\r\n" + installedPath,
                    "اكتمل التثبيت",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                UpdateInstallationStatus();
            }
            catch (Exception ex)
            {
                LocalizedMessageBox.Show(
                    this,
                    "تعذر تثبيت البرنامج:\r\n\r\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateInstallationStatus()
        {
            if (File.Exists(PortableInstaller.InstalledExecutablePath))
            {
                installButton.Text = "تحديث النسخة المثبتة";
            }
            else
            {
                installButton.Text = "تثبيت على هذا الكمبيوتر";
            }
        }

        private void ShowHelp()
        {
            LocalizedMessageBox.Show(
                this,
                "١. ثبّت البرنامج محليًا عند تشغيله من الفلاشة.\r\n\r\n" +
                "٢. لحفظ الحساب المسجّل دخوله الآن، اضغط «حفظ الحساب النشط حاليًا».\r\n\r\n" +
                "٣. لإضافة حساب جديد آخر، اضغط «إضافة حساب جديد» ثم سجّل الدخول داخل Antigravity.\r\n\r\n" +
                "٤. بعد ظهور البريد الصحيح، ارجع إلى رسالة المبدّل واضغط موافق.\r\n\r\n" +
                "٥. لتبديل الحساب لاحقًا، حدده واضغط «تشغيل الحساب المحدد» أو استخدم اختصاره، ويمكنك تعديل اسمه أو اسم اختصاره من «إعادة التسمية».\r\n\r\n" +
                "الحسابات لا تنتقل داخل الفلاشة؛ يجب تسجيلها مرة واحدة على كل جهاز لأن ويندوز يحمي بيانات الاعتماد لكل جهاز ومستخدم.",
                "طريقة الاستخدام",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    internal sealed class AccountNameDialog : Form
    {
        private readonly TextBox nameBox;
        public string AccountName { get { return nameBox.Text.Trim(); } }

        public AccountNameDialog()
            : this("اسم الحساب الجديد")
        {
        }

        public AccountNameDialog(string dialogTitle)
        {
            Text = dialogTitle;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(480, 180);
            Font = new Font("Segoe UI", 10F);

            var label = new Label
            {
                Text = "اكتب اسمًا مختصرًا بحروف إنجليزية أو أرقام أو شرطة فقط:",
                AutoSize = true,
                Location = new Point(24, 22)
            };

            nameBox = new TextBox
            {
                Location = new Point(24, 58),
                Size = new Size(430, 30),
                RightToLeft = RightToLeft.No
            };

            var example = new Label
            {
                Text = "مثال: account3 أو work-account",
                AutoSize = true,
                ForeColor = Color.Gray,
                Location = new Point(24, 94)
            };

            var ok = new Button
            {
                Text = "موافق",
                DialogResult = DialogResult.OK,
                Location = new Point(266, 130),
                Size = new Size(90, 32)
            };
            ok.Click += delegate
            {
                if (!AccountOperations.IsValidAccountName(AccountName))
                {
                    LocalizedMessageBox.Show(
                        this,
                        "الاسم غير صالح. استخدم حروفًا إنجليزية أو أرقامًا أو شرطة، دون مسافات.",
                        "اسم غير صالح",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                }
                else if (CredentialVault.Exists(CredentialVault.AccountTarget(AccountName)))
                {
                    LocalizedMessageBox.Show(
                        this,
                        "يوجد حساب محفوظ بهذا الاسم. اختر اسمًا مختلفًا.",
                        "الاسم مستخدم",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                }
            };

            var cancel = new Button
            {
                Text = "إلغاء",
                DialogResult = DialogResult.Cancel,
                Location = new Point(364, 130),
                Size = new Size(90, 32)
            };

            Controls.Add(label);
            Controls.Add(nameBox);
            Controls.Add(example);
            Controls.Add(ok);
            Controls.Add(cancel);
            AcceptButton = ok;
            CancelButton = cancel;
            Localization.Apply(this);
        }
    }

    internal sealed class RenameAccountDialog : Form
    {
        private readonly string currentAccountName;
        private readonly TextBox accountNameBox;
        private readonly TextBox shortcutNameBox;
        private bool shortcutEditedManually;
        private bool updatingShortcut;

        public string NewAccountName { get { return accountNameBox.Text.Trim(); } }

        public string NewShortcutName
        {
            get
            {
                string normalized = PortableInstaller.NormalizeShortcutName(shortcutNameBox.Text);
                return string.IsNullOrEmpty(normalized)
                    ? PortableInstaller.DefaultShortcutName(NewAccountName)
                    : normalized;
            }
        }

        public RenameAccountDialog(string accountName, string shortcutName)
        {
            currentAccountName = accountName;
            shortcutEditedManually = !string.Equals(
                shortcutName,
                PortableInstaller.DefaultShortcutName(accountName),
                StringComparison.Ordinal);

            Text = "إعادة تسمية الحساب والاختصار";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(520, 265);
            Font = new Font("Segoe UI", 10F);

            var accountLabel = new Label
            {
                Text = "اسم الحساب المحفوظ (إنجليزية أو أرقام أو شرطة فقط):",
                AutoSize = true,
                Location = new Point(24, 20)
            };

            accountNameBox = new TextBox
            {
                Location = new Point(24, 52),
                Size = new Size(470, 30),
                RightToLeft = RightToLeft.No,
                Text = accountName
            };
            accountNameBox.TextChanged += delegate
            {
                if (!shortcutEditedManually)
                {
                    updatingShortcut = true;
                    try
                    {
                        string trimmed = accountNameBox.Text.Trim();
                        shortcutNameBox.Text = string.IsNullOrEmpty(trimmed)
                            ? ""
                            : PortableInstaller.DefaultShortcutName(trimmed);
                    }
                    finally
                    {
                        updatingShortcut = false;
                    }
                }
            };

            var shortcutLabel = new Label
            {
                Text = "اسم الاختصار على سطح المكتب (يمكن استخدام العربية أو الإنجليزية):",
                AutoSize = true,
                Location = new Point(24, 98)
            };

            shortcutNameBox = new TextBox
            {
                Location = new Point(24, 130),
                Size = new Size(470, 30),
                Text = shortcutName
            };
            shortcutNameBox.TextChanged += delegate
            {
                if (!updatingShortcut)
                {
                    shortcutEditedManually = !string.IsNullOrWhiteSpace(shortcutNameBox.Text);
                }
            };

            var hintLabel = new Label
            {
                Text = "اتركه فارغًا لاستخدام الاسم الافتراضي.",
                AutoSize = true,
                ForeColor = Color.Gray,
                Location = new Point(24, 166)
            };

            var save = new Button
            {
                Text = "حفظ",
                DialogResult = DialogResult.OK,
                Location = new Point(306, 212),
                Size = new Size(90, 32)
            };
            save.Click += delegate
            {
                if (!AccountOperations.IsValidAccountName(NewAccountName))
                {
                    LocalizedMessageBox.Show(
                        this,
                        "الاسم غير صالح. استخدم حروفًا إنجليزية أو أرقامًا أو شرطة، دون مسافات.",
                        "اسم غير صالح",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                    return;
                }

                if (!string.Equals(NewAccountName, currentAccountName, StringComparison.OrdinalIgnoreCase) &&
                    CredentialVault.Exists(CredentialVault.AccountTarget(NewAccountName)))
                {
                    LocalizedMessageBox.Show(
                        this,
                        "يوجد حساب محفوظ بهذا الاسم. اختر اسمًا مختلفًا.",
                        "الاسم مستخدم",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                    return;
                }

                string effectiveShortcut = NewShortcutName;
                if (!PortableInstaller.IsValidShortcutName(effectiveShortcut))
                {
                    LocalizedMessageBox.Show(
                        this,
                        "اسم الاختصار غير صالح. تجنّب الرموز الممنوعة في أسماء ملفات ويندوز.",
                        "اسم اختصار غير صالح",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                    return;
                }

                if (PortableInstaller.IsShortcutNameConflict(effectiveShortcut, currentAccountName, NewAccountName))
                {
                    LocalizedMessageBox.Show(
                        this,
                        "اسم الاختصار مستخدم لحساب آخر أو لاختصار البرنامج. اختر اسمًا مختلفًا.",
                        "اسم الاختصار مستخدم",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                }
            };

            var cancel = new Button
            {
                Text = "إلغاء",
                DialogResult = DialogResult.Cancel,
                Location = new Point(404, 212),
                Size = new Size(90, 32)
            };

            Controls.Add(accountLabel);
            Controls.Add(accountNameBox);
            Controls.Add(shortcutLabel);
            Controls.Add(shortcutNameBox);
            Controls.Add(hintLabel);
            Controls.Add(save);
            Controls.Add(cancel);
            AcceptButton = save;
            CancelButton = cancel;
            Localization.Apply(this);

            updatingShortcut = true;
            try
            {
                accountNameBox.Text = accountName;
                shortcutNameBox.Text = shortcutName;
            }
            finally
            {
                updatingShortcut = false;
            }

            shortcutEditedManually = !string.Equals(
                shortcutName,
                PortableInstaller.DefaultShortcutName(accountName),
                StringComparison.Ordinal);
        }
    }

    internal static class AccountOperations
    {
        private const string LegacyRollbackTarget = "antigravity-switcher:setup-rollback";
        private const string RollbackLegacyTarget = "antigravity-switcher:setup-rollback-legacy";
        private const string RollbackUnifiedTarget = "antigravity-switcher:setup-rollback-unified";
        private const uint ProcessQueryLimitedInformation = 0x1000;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(
            uint desiredAccess,
            bool inheritHandle,
            int processId);

        [DllImport("kernel32.dll", EntryPoint = "QueryFullProcessImageNameW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool QueryFullProcessImageName(
            IntPtr processHandle,
            uint flags,
            StringBuilder executableName,
            ref int size);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr handle);

        private sealed class SessionSnapshot
        {
            public bool HadLegacy;
            public bool HadUnified;
            public bool HadUnifiedFlag;
            public bool HadUserScope;
            public byte[] UserScopeBytes;
        }

        private static string UnifiedSessionFlagPath
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    ".gemini",
                    "antigravity-unified-session");
            }
        }

        private static string CredentialUserScopePath
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "Antigravity",
                    "credential-user-scope");
            }
        }

        public static bool IsReservedInternalName(string name)
        {
            return name.Equals("setup-rollback", StringComparison.OrdinalIgnoreCase) ||
                   name.Equals("setup-rollback-legacy", StringComparison.OrdinalIgnoreCase) ||
                   name.Equals("setup-rollback-unified", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsValidAccountName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 40 || IsReservedInternalName(name))
            {
                return false;
            }

            if (!char.IsLetterOrDigit(name[0]) || name[0] > 127)
            {
                return false;
            }

            foreach (char character in name)
            {
                bool valid = (character >= 'a' && character <= 'z') ||
                             (character >= 'A' && character <= 'Z') ||
                             (character >= '0' && character <= '9') ||
                             character == '-';
                if (!valid)
                {
                    return false;
                }
            }

            return true;
        }

        public static bool HasActiveAccount()
        {
            return !string.IsNullOrEmpty(GetActiveCanonicalTarget());
        }

        public static string GetActiveCanonicalTarget()
        {
            if (File.Exists(UnifiedSessionFlagPath))
            {
                return CredentialVault.Exists(CredentialVault.UnifiedCanonicalTarget)
                    ? CredentialVault.UnifiedCanonicalTarget
                    : null;
            }

            return CredentialVault.Exists(CredentialVault.LegacyCanonicalTarget)
                ? CredentialVault.LegacyCanonicalTarget
                : null;
        }

        public static void SaveCurrentAccount(string accountName)
        {
            if (!IsValidAccountName(accountName))
            {
                throw new InvalidOperationException("اسم الحساب غير صالح.");
            }

            string destinationTarget = CredentialVault.AccountTarget(accountName);
            if (CredentialVault.Exists(destinationTarget))
            {
                throw new InvalidOperationException("يوجد حساب محفوظ بهذا الاسم.");
            }

            string activeTarget = GetActiveCanonicalTarget();
            if (string.IsNullOrEmpty(activeTarget))
            {
                throw new InvalidOperationException("لا يوجد حساب نشط مسجّل الدخول حاليًا في Antigravity.");
            }

            CredentialVault.Copy(activeTarget, destinationTarget);
            if (!CredentialVault.Exists(destinationTarget))
            {
                throw new InvalidOperationException("تعذر التحقق من حفظ الحساب.");
            }

            PortableInstaller.CreateAccountShortcut(accountName);
        }

        public static void AddAccount(string accountName, IWin32Window owner)
        {
            if (!IsValidAccountName(accountName))
            {
                throw new InvalidOperationException("اسم الحساب غير صالح.");
            }

            string destinationTarget = CredentialVault.AccountTarget(accountName);
            if (CredentialVault.Exists(destinationTarget))
            {
                throw new InvalidOperationException("يوجد حساب محفوظ بهذا الاسم.");
            }

            if (!CloseAntigravity(owner))
            {
                throw new OperationCanceledException();
            }

            SessionSnapshot snapshot = CaptureRollbackSnapshot();
            bool launched = false;
            try
            {
                ClearActiveSession();
                LaunchAntigravityExecutable();
                launched = true;

                string activeTarget;
                while (true)
                {
                    DialogResult result = LocalizedMessageBox.Show(
                        owner,
                        "سجّل الدخول الآن بالحساب الجديد داخل Antigravity.\r\n\r\n" +
                        "بعد ظهور البريد الصحيح في صفحة الحساب، ارجع إلى هذه الرسالة واضغط موافق.\r\n\r\n" +
                        "اضغط إلغاء للتراجع وإعادة الحساب السابق.",
                        "تسجيل الحساب الجديد",
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Information);

                    if (result == DialogResult.Cancel)
                    {
                        CloseAntigravitySilently();
                        RestoreRollbackSnapshot(snapshot);
                        throw new OperationCanceledException();
                    }

                    activeTarget = GetActiveCanonicalTarget();
                    if (!string.IsNullOrEmpty(activeTarget))
                    {
                        break;
                    }

                    LocalizedMessageBox.Show(
                        owner,
                        "لم يكتمل تسجيل الدخول بعد. أكمل التسجيل ثم اضغط موافق مرة أخرى.",
                        "لم يكتمل التسجيل",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                CredentialVault.Copy(activeTarget, destinationTarget);
                if (!CredentialVault.Exists(destinationTarget))
                {
                    throw new InvalidOperationException("تعذر التحقق من حفظ الحساب.");
                }

                CleanupRollbackCredentials();
                PortableInstaller.CreateAccountShortcut(accountName);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                if (launched)
                {
                    try { CloseAntigravitySilently(); }
                    catch { }
                }
                RestoreRollbackSnapshot(snapshot);
                throw;
            }
        }

        public static void LaunchAccount(string accountName, IWin32Window owner)
        {
            if (!IsValidAccountName(accountName))
            {
                throw new InvalidOperationException("اسم الحساب غير صالح.");
            }

            string sourceTarget = CredentialVault.AccountTarget(accountName);
            if (!CredentialVault.Exists(sourceTarget))
            {
                throw new InvalidOperationException("الحساب المطلوب غير محفوظ على هذا الجهاز.");
            }

            if (!CloseAntigravity(owner))
            {
                throw new OperationCanceledException();
            }

            bool isUnified = CredentialVault.IsUnifiedCredential(sourceTarget);
            if (isUnified)
            {
                CredentialVault.Copy(sourceTarget, CredentialVault.UnifiedCanonicalTarget);
                EnsureUnifiedSessionFlag();
                CredentialVault.Delete(CredentialVault.LegacyCanonicalTarget);
            }
            else
            {
                CredentialVault.Copy(sourceTarget, CredentialVault.LegacyCanonicalTarget);
                DeleteFileIfExists(UnifiedSessionFlagPath);
                CredentialVault.Delete(CredentialVault.UnifiedCanonicalTarget);
            }

            DeleteFileIfExists(CredentialUserScopePath);
            LaunchAntigravityExecutable();
        }

        public static void RenameAccount(string oldAccountName, string newAccountName, string requestedShortcutName)
        {
            if (!IsValidAccountName(oldAccountName) || !IsValidAccountName(newAccountName))
            {
                throw new InvalidOperationException("اسم الحساب غير صالح.");
            }

            string oldTarget = CredentialVault.AccountTarget(oldAccountName);
            if (!CredentialVault.Exists(oldTarget))
            {
                throw new InvalidOperationException("الحساب المطلوب غير محفوظ على هذا الجهاز.");
            }

            bool sameAccountIgnoreCase = string.Equals(oldAccountName, newAccountName, StringComparison.OrdinalIgnoreCase);
            bool accountNameChanged = !string.Equals(oldAccountName, newAccountName, StringComparison.Ordinal);

            string newTarget = CredentialVault.AccountTarget(newAccountName);
            if (!sameAccountIgnoreCase && CredentialVault.Exists(newTarget))
            {
                throw new InvalidOperationException("يوجد حساب محفوظ بهذا الاسم.");
            }

            string normalizedShortcut = PortableInstaller.NormalizeShortcutName(requestedShortcutName);
            if (string.IsNullOrEmpty(normalizedShortcut))
            {
                normalizedShortcut = PortableInstaller.DefaultShortcutName(newAccountName);
            }

            if (!PortableInstaller.IsValidShortcutName(normalizedShortcut))
            {
                throw new InvalidOperationException("اسم الاختصار غير صالح.");
            }

            if (PortableInstaller.IsShortcutNameConflict(normalizedShortcut, oldAccountName, newAccountName))
            {
                throw new InvalidOperationException("اسم الاختصار مستخدم لحساب آخر أو لاختصار البرنامج.");
            }

            string oldShortcutName = PortableInstaller.GetShortcutName(oldAccountName);
            string oldShortcutPath = PortableInstaller.GetAccountShortcutPath(oldAccountName);
            bool oldShortcutExisted = File.Exists(oldShortcutPath);
            bool shortcutNameChanged = !string.Equals(oldShortcutName, normalizedShortcut, StringComparison.Ordinal);

            if (accountNameChanged)
            {
                CredentialVault.Copy(oldTarget, newTarget);
                if (!CredentialVault.Exists(newTarget))
                {
                    throw new InvalidOperationException("تعذر التحقق من حفظ الحساب.");
                }

                if (!sameAccountIgnoreCase)
                {
                    CredentialVault.Delete(oldTarget);
                }
            }

            if (!sameAccountIgnoreCase)
            {
                ShortcutStore.Remove(oldAccountName);
            }

            if (string.Equals(normalizedShortcut, PortableInstaller.DefaultShortcutName(newAccountName), StringComparison.Ordinal))
            {
                ShortcutStore.Remove(newAccountName);
            }
            else
            {
                ShortcutStore.SetCustomName(newAccountName, normalizedShortcut);
            }

            if (oldShortcutExisted || shortcutNameChanged)
            {
                PortableInstaller.RenameAccountShortcut(oldShortcutPath, newAccountName, accountNameChanged);
            }
        }

        private static SessionSnapshot CaptureRollbackSnapshot()
        {
            CleanupRollbackCredentials();

            var snapshot = new SessionSnapshot
            {
                HadUnifiedFlag = File.Exists(UnifiedSessionFlagPath)
            };

            if (CredentialVault.Exists(CredentialVault.LegacyCanonicalTarget))
            {
                CredentialVault.Copy(CredentialVault.LegacyCanonicalTarget, RollbackLegacyTarget);
                snapshot.HadLegacy = true;
            }

            if (CredentialVault.Exists(CredentialVault.UnifiedCanonicalTarget))
            {
                CredentialVault.Copy(CredentialVault.UnifiedCanonicalTarget, RollbackUnifiedTarget);
                snapshot.HadUnified = true;
            }

            if (File.Exists(CredentialUserScopePath))
            {
                try
                {
                    snapshot.UserScopeBytes = File.ReadAllBytes(CredentialUserScopePath);
                    snapshot.HadUserScope = true;
                }
                catch
                {
                }
            }

            return snapshot;
        }

        private static void ClearActiveSession()
        {
            CredentialVault.Delete(CredentialVault.LegacyCanonicalTarget);
            CredentialVault.Delete(CredentialVault.UnifiedCanonicalTarget);
            DeleteFileIfExists(UnifiedSessionFlagPath);
            DeleteFileIfExists(CredentialUserScopePath);
        }

        private static void RestoreRollbackSnapshot(SessionSnapshot snapshot)
        {
            if (snapshot != null)
            {
                if (snapshot.HadLegacy && CredentialVault.Exists(RollbackLegacyTarget))
                {
                    CredentialVault.Copy(RollbackLegacyTarget, CredentialVault.LegacyCanonicalTarget);
                }
                else
                {
                    CredentialVault.Delete(CredentialVault.LegacyCanonicalTarget);
                }

                if (snapshot.HadUnified && CredentialVault.Exists(RollbackUnifiedTarget))
                {
                    CredentialVault.Copy(RollbackUnifiedTarget, CredentialVault.UnifiedCanonicalTarget);
                }
                else
                {
                    CredentialVault.Delete(CredentialVault.UnifiedCanonicalTarget);
                }

                if (snapshot.HadUnifiedFlag)
                {
                    EnsureUnifiedSessionFlag();
                }
                else
                {
                    DeleteFileIfExists(UnifiedSessionFlagPath);
                }

                if (snapshot.HadUserScope && snapshot.UserScopeBytes != null)
                {
                    try
                    {
                        string scopeDir = Path.GetDirectoryName(CredentialUserScopePath);
                        if (!string.IsNullOrEmpty(scopeDir))
                        {
                            Directory.CreateDirectory(scopeDir);
                        }
                        File.WriteAllBytes(CredentialUserScopePath, snapshot.UserScopeBytes);
                    }
                    catch
                    {
                    }
                }
                else
                {
                    DeleteFileIfExists(CredentialUserScopePath);
                }
            }

            CleanupRollbackCredentials();
        }

        private static void CleanupRollbackCredentials()
        {
            CredentialVault.Delete(LegacyRollbackTarget);
            CredentialVault.Delete(RollbackLegacyTarget);
            CredentialVault.Delete(RollbackUnifiedTarget);
        }

        private static void EnsureUnifiedSessionFlag()
        {
            string directory = Path.GetDirectoryName(UnifiedSessionFlagPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(UnifiedSessionFlagPath))
            {
                using (File.Create(UnifiedSessionFlagPath))
                {
                }
            }
        }

        private static void DeleteFileIfExists(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        private static bool CloseAntigravity(IWin32Window owner)
        {
            HashSet<string> installDirs = CollectAntigravityInstallDirectories();
            Process[] appProcesses = Process.GetProcessesByName("Antigravity");
            List<Process> lsProcesses = GetAntigravityLanguageServerProcesses(installDirs);

            try
            {
                if (appProcesses.Length == 0 && lsProcesses.Count == 0)
                {
                    return true;
                }
            }
            finally
            {
                DisposeProcesses(appProcesses);
                DisposeProcesses(lsProcesses);
            }

            DialogResult answer = LocalizedMessageBox.Show(
                owner,
                "يجب إغلاق جميع نوافذ Antigravity قبل تبديل الحساب.\r\n\r\n" +
                "احفظ أي عمل جارٍ وانتظر انتهاء المهام، ثم اضغط نعم.",
                "تأكيد إغلاق البرنامج",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return false;
            }

            CloseAllAntigravityProcesses(installDirs);
            return true;
        }

        private static void CloseAntigravitySilently()
        {
            CloseAllAntigravityProcesses(CollectAntigravityInstallDirectories());
        }

        private static void CloseAllAntigravityProcesses(HashSet<string> installDirs)
        {
            Process[] initialAppProcesses = Process.GetProcessesByName("Antigravity");
            try
            {
                foreach (Process process in initialAppProcesses)
                {
                    try { process.CloseMainWindow(); }
                    catch { }
                }
            }
            finally
            {
                DisposeProcesses(initialAppProcesses);
            }

            DateTime deadline = DateTime.UtcNow.AddSeconds(5);
            while (DateTime.UtcNow < deadline && HasRunningProcess("Antigravity"))
            {
                Thread.Sleep(250);
            }

            KillProcessesByName("Antigravity");

            deadline = DateTime.UtcNow.AddSeconds(8);
            while (DateTime.UtcNow < deadline && HasRunningProcess("Antigravity"))
            {
                Thread.Sleep(250);
            }

            if (HasRunningProcess("Antigravity"))
            {
                throw new InvalidOperationException("تعذر إغلاق البرنامج بالكامل.");
            }

            DateTime lsGraceDeadline = DateTime.UtcNow.AddSeconds(2);
            while (DateTime.UtcNow < lsGraceDeadline && HasAntigravityLanguageServer(installDirs))
            {
                Thread.Sleep(200);
            }

            List<Process> remainingLs = GetAntigravityLanguageServerProcesses(installDirs);
            try
            {
                foreach (Process process in remainingLs)
                {
                    try { process.Kill(); }
                    catch { }
                }
            }
            finally
            {
                DisposeProcesses(remainingLs);
            }

            deadline = DateTime.UtcNow.AddSeconds(8);
            while (DateTime.UtcNow < deadline && HasAntigravityLanguageServer(installDirs))
            {
                Thread.Sleep(250);
            }

            if (HasAntigravityLanguageServer(installDirs))
            {
                throw new InvalidOperationException("تعذر إغلاق البرنامج بالكامل.");
            }
        }

        private static bool HasRunningProcess(string name)
        {
            Process[] processes = Process.GetProcessesByName(name);
            try
            {
                return processes.Length > 0;
            }
            finally
            {
                DisposeProcesses(processes);
            }
        }

        private static void KillProcessesByName(string name)
        {
            Process[] processes = Process.GetProcessesByName(name);
            try
            {
                foreach (Process process in processes)
                {
                    try { process.Kill(); }
                    catch { }
                }
            }
            finally
            {
                DisposeProcesses(processes);
            }
        }

        private static HashSet<string> CollectAntigravityInstallDirectories()
        {
            var directories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            string located = AntigravityLocator.FindExecutable();
            if (!string.IsNullOrEmpty(located))
            {
                string locatedDir = Path.GetDirectoryName(located);
                if (!string.IsNullOrEmpty(locatedDir))
                {
                    directories.Add(Path.GetFullPath(locatedDir).TrimEnd('\\'));
                }
            }

            Process[] appProcesses = Process.GetProcessesByName("Antigravity");
            try
            {
                foreach (Process process in appProcesses)
                {
                    string imagePath = TryGetProcessImagePath(process);
                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        string dir = Path.GetDirectoryName(imagePath);
                        if (!string.IsNullOrEmpty(dir))
                        {
                            directories.Add(Path.GetFullPath(dir).TrimEnd('\\'));
                        }
                    }
                }
            }
            finally
            {
                DisposeProcesses(appProcesses);
            }

            return directories;
        }

        private static bool HasAntigravityLanguageServer(HashSet<string> installDirs)
        {
            List<Process> processes = GetAntigravityLanguageServerProcesses(installDirs);
            try
            {
                return processes.Count > 0;
            }
            finally
            {
                DisposeProcesses(processes);
            }
        }

        private static List<Process> GetAntigravityLanguageServerProcesses(HashSet<string> installDirs)
        {
            var matched = new List<Process>();
            if (installDirs == null || installDirs.Count == 0)
            {
                return matched;
            }

            Process[] allLs = Process.GetProcessesByName("language_server");
            foreach (Process process in allLs)
            {
                string imagePath = TryGetProcessImagePath(process);
                if (IsAntigravityLanguageServerPath(imagePath, installDirs))
                {
                    matched.Add(process);
                }
                else
                {
                    process.Dispose();
                }
            }

            return matched;
        }

        private static bool IsAntigravityLanguageServerPath(string imagePath, HashSet<string> installDirs)
        {
            if (string.IsNullOrEmpty(imagePath))
            {
                return false;
            }

            string normalizedImage;
            try
            {
                normalizedImage = Path.GetFullPath(imagePath);
            }
            catch
            {
                return false;
            }

            foreach (string installDir in installDirs)
            {
                string binPrefix = Path.Combine(installDir, "resources", "bin") + "\\";
                if (normalizedImage.StartsWith(binPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static string TryGetProcessImagePath(Process process)
        {
            IntPtr handle = IntPtr.Zero;
            try
            {
                handle = OpenProcess(ProcessQueryLimitedInformation, false, process.Id);
                if (handle == IntPtr.Zero)
                {
                    return null;
                }

                var buffer = new StringBuilder(1024);
                int size = buffer.Capacity;
                if (QueryFullProcessImageName(handle, 0, buffer, ref size))
                {
                    return buffer.ToString(0, size);
                }
            }
            catch
            {
            }
            finally
            {
                if (handle != IntPtr.Zero)
                {
                    CloseHandle(handle);
                }
            }

            return null;
        }

        private static void DisposeProcesses(IEnumerable<Process> processes)
        {
            foreach (Process process in processes)
            {
                try { process.Dispose(); }
                catch { }
            }
        }

        private static void LaunchAntigravityExecutable()
        {
            string executable = AntigravityLocator.FindExecutable();
            if (string.IsNullOrEmpty(executable))
            {
                throw new FileNotFoundException(
                    "لم يتم العثور على Antigravity. ثبّت البرنامج أولًا ثم حاول مرة أخرى.");
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = executable,
                UseShellExecute = true
            });
        }
    }

    internal static class AntigravityLocator
    {
        public static string FindExecutable()
        {
            var candidates = new List<string>
            {
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Programs", "antigravity", "Antigravity.exe"),
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    "Antigravity", "Antigravity.exe"),
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                    "Antigravity", "Antigravity.exe")
            };

            return candidates.FirstOrDefault(File.Exists);
        }
    }

    internal static class ShortcutStore
    {
        private static string StorePath
        {
            get { return Path.Combine(PortableInstaller.InstallDirectory, "shortcuts.txt"); }
        }

        public static string GetCustomName(string accountName)
        {
            if (string.IsNullOrEmpty(accountName))
            {
                return null;
            }

            Dictionary<string, string> map = Load();
            string value;
            return map.TryGetValue(accountName, out value) ? value : null;
        }

        public static void SetCustomName(string accountName, string shortcutName)
        {
            if (string.IsNullOrEmpty(accountName))
            {
                return;
            }

            Dictionary<string, string> map = Load();
            if (string.IsNullOrWhiteSpace(shortcutName))
            {
                map.Remove(accountName);
            }
            else
            {
                map[accountName] = shortcutName;
            }
            Save(map);
        }

        public static void Remove(string accountName)
        {
            if (string.IsNullOrEmpty(accountName))
            {
                return;
            }

            Dictionary<string, string> map = Load();
            if (map.Remove(accountName))
            {
                Save(map);
            }
        }

        private static Dictionary<string, string> Load()
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (!File.Exists(StorePath))
                {
                    return map;
                }

                foreach (string rawLine in File.ReadAllLines(StorePath, Encoding.UTF8))
                {
                    if (string.IsNullOrWhiteSpace(rawLine))
                    {
                        continue;
                    }

                    int separator = rawLine.IndexOf('=');
                    if (separator <= 0 || separator >= rawLine.Length - 1)
                    {
                        continue;
                    }

                    string key = rawLine.Substring(0, separator).Trim();
                    string value = rawLine.Substring(separator + 1).Trim();
                    if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                    {
                        map[key] = value;
                    }
                }
            }
            catch
            {
            }

            return map;
        }

        private static void Save(Dictionary<string, string> map)
        {
            if (map.Count == 0)
            {
                if (File.Exists(StorePath))
                {
                    File.Delete(StorePath);
                }
                return;
            }

            Directory.CreateDirectory(PortableInstaller.InstallDirectory);
            var lines = new List<string>();
            foreach (KeyValuePair<string, string> pair in map.OrderBy(item => item.Key, StringComparer.OrdinalIgnoreCase))
            {
                lines.Add(pair.Key + "=" + pair.Value);
            }

            File.WriteAllLines(StorePath, lines.ToArray(), Encoding.UTF8);
        }
    }

    internal static class PortableInstaller
    {
        private const uint MoveFileReplaceExisting = 0x00000001;
        private const int ShcneRenameItem = 0x00000001;
        private const int ShcneCreate = 0x00000002;
        private const int ShcneDelete = 0x00000004;
        private const int ShcneUpdateDir = 0x00001000;
        private const int ShcneUpdateItem = 0x00002000;
        private const uint ShcnfPathW = 0x0005;
        private const uint ShcnfFlush = 0x1000;

        [DllImport("kernel32.dll", EntryPoint = "MoveFileExW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool MoveFileEx(
            string existingFileName,
            string newFileName,
            uint flags);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern void SHChangeNotify(
            int wEventId,
            uint uFlags,
            string dwItem1,
            string dwItem2);

        private static readonly HashSet<string> ReservedDeviceNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "CON", "PRN", "AUX", "NUL",
            "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
        };

        public static string InstallDirectory
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "AntigravityAccountSwitcher");
            }
        }

        public static string InstalledExecutablePath
        {
            get { return Path.Combine(InstallDirectory, "AntigravityAccountSwitcher.exe"); }
        }

        public static string DefaultShortcutName(string accountName)
        {
            return "Antigravity - " + accountName;
        }

        public static string NormalizeShortcutName(string rawName)
        {
            if (string.IsNullOrWhiteSpace(rawName))
            {
                return "";
            }

            string normalized = rawName.Trim();
            while (normalized.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
            {
                normalized = normalized.Substring(0, normalized.Length - 4).Trim();
            }

            return normalized;
        }

        public static bool IsValidShortcutName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 80)
            {
                return false;
            }

            if (name == "." || name == ".." || name.EndsWith(".", StringComparison.Ordinal))
            {
                return false;
            }

            char[] invalidChars = Path.GetInvalidFileNameChars();
            foreach (char character in name)
            {
                if (character < 32 || Array.IndexOf(invalidChars, character) >= 0)
                {
                    return false;
                }
            }

            int dotIndex = name.IndexOf('.');
            string devicePart = dotIndex >= 0 ? name.Substring(0, dotIndex) : name;
            if (ReservedDeviceNames.Contains(devicePart))
            {
                return false;
            }

            return true;
        }

        public static string GetShortcutName(string accountName)
        {
            string custom = ShortcutStore.GetCustomName(accountName);
            if (!string.IsNullOrEmpty(custom) && IsValidShortcutName(custom))
            {
                return custom;
            }

            return DefaultShortcutName(accountName);
        }

        public static string GetAccountShortcutPath(string accountName)
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            return Path.Combine(desktop, GetShortcutName(accountName) + ".lnk");
        }

        public static bool IsShortcutNameConflict(
            string shortcutName,
            string excludedAccount1,
            string excludedAccount2)
        {
            if (string.Equals(shortcutName, "Antigravity", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(shortcutName, "Antigravity Account Switcher", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(shortcutName, "مبدّل حسابات Antigravity", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            foreach (string existingAccount in CredentialVault.ListAccounts())
            {
                if ((!string.IsNullOrEmpty(excludedAccount1) &&
                     string.Equals(existingAccount, excludedAccount1, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(excludedAccount2) &&
                     string.Equals(existingAccount, excludedAccount2, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                if (string.Equals(GetShortcutName(existingAccount), shortcutName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public static string InstallApplication()
        {
            Directory.CreateDirectory(InstallDirectory);
            string currentExecutable = Application.ExecutablePath;

            if (!PathsEqual(currentExecutable, InstalledExecutablePath))
            {
                File.Copy(currentExecutable, InstalledExecutablePath, true);
            }

            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string shortcutName = Localization.IsArabic
                ? "مبدّل حسابات Antigravity.lnk"
                : "Antigravity Account Switcher.lnk";
            string appShortcut = Path.Combine(desktop, shortcutName);
            bool appShortcutExisted = File.Exists(appShortcut);
            CreateShortcut(appShortcut, InstalledExecutablePath, "", FindIconPath());
            NotifyShell(appShortcutExisted ? ShcneUpdateItem : ShcneCreate, appShortcut, null);
            NotifyShell(ShcneUpdateDir, desktop, null);

            string startMenuFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Programs),
                "Antigravity Account Switcher");
            Directory.CreateDirectory(startMenuFolder);
            CreateShortcut(
                Path.Combine(startMenuFolder, shortcutName),
                InstalledExecutablePath,
                "",
                FindIconPath());

            return InstalledExecutablePath;
        }

        public static string CreateAccountShortcut(string accountName)
        {
            string executable = File.Exists(InstalledExecutablePath)
                ? InstalledExecutablePath
                : Application.ExecutablePath;

            string shortcutPath = GetAccountShortcutPath(accountName);
            bool existed = File.Exists(shortcutPath);
            CreateShortcut(
                shortcutPath,
                executable,
                "--launch \"" + accountName + "\"",
                FindIconPath());

            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            NotifyShell(existed ? ShcneUpdateItem : ShcneCreate, shortcutPath, null);
            NotifyShell(ShcneUpdateDir, desktop, null);
            return shortcutPath;
        }

        public static string RenameAccountShortcut(
            string oldShortcutPath,
            string newAccountName,
            bool accountNameChanged)
        {
            if (string.IsNullOrEmpty(oldShortcutPath) || !File.Exists(oldShortcutPath))
            {
                return CreateAccountShortcut(newAccountName);
            }

            string newShortcutPath = GetAccountShortcutPath(newAccountName);
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            bool pathTextChanged = !string.Equals(oldShortcutPath, newShortcutPath, StringComparison.Ordinal);

            if (pathTextChanged)
            {
                if (!MoveFileEx(oldShortcutPath, newShortcutPath, MoveFileReplaceExisting))
                {
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                }
            }

            if (accountNameChanged)
            {
                string executable = File.Exists(InstalledExecutablePath)
                    ? InstalledExecutablePath
                    : Application.ExecutablePath;

                CreateShortcut(
                    newShortcutPath,
                    executable,
                    "--launch \"" + newAccountName + "\"",
                    FindIconPath());
            }

            if (pathTextChanged)
            {
                NotifyShell(ShcneRenameItem, oldShortcutPath, newShortcutPath);
            }
            else if (accountNameChanged)
            {
                NotifyShell(ShcneUpdateItem, newShortcutPath, null);
            }

            NotifyShell(ShcneUpdateDir, desktop, null);
            return newShortcutPath;
        }

        public static void DeleteAccountShortcut(string accountName)
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            bool deletedAny = false;

            string shortcutPath = GetAccountShortcutPath(accountName);
            if (File.Exists(shortcutPath))
            {
                File.Delete(shortcutPath);
                NotifyShell(ShcneDelete, shortcutPath, null);
                deletedAny = true;
            }

            string defaultPath = Path.Combine(desktop, DefaultShortcutName(accountName) + ".lnk");
            if (!PathsEqual(shortcutPath, defaultPath) && File.Exists(defaultPath))
            {
                File.Delete(defaultPath);
                NotifyShell(ShcneDelete, defaultPath, null);
                deletedAny = true;
            }

            if (deletedAny)
            {
                NotifyShell(ShcneUpdateDir, desktop, null);
            }

            ShortcutStore.Remove(accountName);
        }

        private static void NotifyShell(int eventId, string item1, string item2)
        {
            try
            {
                SHChangeNotify(eventId, ShcnfPathW | ShcnfFlush, item1, item2);
            }
            catch
            {
            }
        }

        private static string FindIconPath()
        {
            string antigravity = AntigravityLocator.FindExecutable();
            return string.IsNullOrEmpty(antigravity) ? Application.ExecutablePath : antigravity;
        }

        public static bool PathsEqual(string first, string second)
        {
            return string.Equals(
                Path.GetFullPath(first).TrimEnd('\\'),
                Path.GetFullPath(second).TrimEnd('\\'),
                StringComparison.OrdinalIgnoreCase);
        }

        private static void CreateShortcut(string shortcutPath, string targetPath, string arguments, string iconPath)
        {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null)
            {
                throw new InvalidOperationException("تعذر الوصول إلى خدمة اختصارات ويندوز.");
            }

            object shell = Activator.CreateInstance(shellType);
            try
            {
                object shortcut = shellType.InvokeMember(
                    "CreateShortcut",
                    System.Reflection.BindingFlags.InvokeMethod,
                    null,
                    shell,
                    new object[] { shortcutPath });

                Type shortcutType = shortcut.GetType();
                shortcutType.InvokeMember(
                    "TargetPath",
                    System.Reflection.BindingFlags.SetProperty,
                    null,
                    shortcut,
                    new object[] { targetPath });
                shortcutType.InvokeMember(
                    "Arguments",
                    System.Reflection.BindingFlags.SetProperty,
                    null,
                    shortcut,
                    new object[] { arguments });
                shortcutType.InvokeMember(
                    "WorkingDirectory",
                    System.Reflection.BindingFlags.SetProperty,
                    null,
                    shortcut,
                    new object[] { Path.GetDirectoryName(targetPath) });
                shortcutType.InvokeMember(
                    "IconLocation",
                    System.Reflection.BindingFlags.SetProperty,
                    null,
                    shortcut,
                    new object[] { iconPath + ",0" });
                shortcutType.InvokeMember(
                    "Save",
                    System.Reflection.BindingFlags.InvokeMethod,
                    null,
                    shortcut,
                    null);

                Marshal.FinalReleaseComObject(shortcut);
            }
            finally
            {
                Marshal.FinalReleaseComObject(shell);
            }
        }
    }

    internal static class CredentialVault
    {
        public const string LegacyCanonicalTarget = "gemini:antigravity";
        public const string UnifiedCanonicalTarget = "gemini:antigravity-unified";
        public const string UnifiedUserName = "antigravity-unified";
        private const string AccountPrefix = "antigravity-switcher:";
        private const uint CredTypeGeneric = 1;
        private const int ErrorNotFound = 1168;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct Credential
        {
            public uint Flags;
            public uint Type;
            public IntPtr TargetName;
            public IntPtr Comment;
            public FILETIME LastWritten;
            public uint CredentialBlobSize;
            public IntPtr CredentialBlob;
            public uint Persist;
            public uint AttributeCount;
            public IntPtr Attributes;
            public IntPtr TargetAlias;
            public IntPtr UserName;
        }

        [DllImport("advapi32.dll", EntryPoint = "CredReadW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CredRead(
            string target,
            uint type,
            uint flags,
            out IntPtr credential);

        [DllImport("advapi32.dll", EntryPoint = "CredWriteW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CredWrite(
            [In] ref Credential credential,
            uint flags);

        [DllImport("advapi32.dll", EntryPoint = "CredDeleteW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CredDelete(
            string target,
            uint type,
            uint flags);

        [DllImport("advapi32.dll", EntryPoint = "CredEnumerateW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CredEnumerate(
            string filter,
            uint flags,
            out uint count,
            out IntPtr credentials);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern void CredFree(IntPtr buffer);

        public static string AccountTarget(string accountName)
        {
            return AccountPrefix + accountName;
        }

        public static bool Exists(string target)
        {
            IntPtr pointer;
            if (!CredRead(target, CredTypeGeneric, 0, out pointer))
            {
                int error = Marshal.GetLastWin32Error();
                if (error == ErrorNotFound)
                {
                    return false;
                }
                throw new Win32Exception(error);
            }

            CredFree(pointer);
            return true;
        }

        public static string GetUserName(string target)
        {
            IntPtr pointer;
            if (!CredRead(target, CredTypeGeneric, 0, out pointer))
            {
                int error = Marshal.GetLastWin32Error();
                if (error == ErrorNotFound)
                {
                    return null;
                }
                throw new Win32Exception(error);
            }

            try
            {
                Credential credential = (Credential)Marshal.PtrToStructure(
                    pointer,
                    typeof(Credential));
                return credential.UserName != IntPtr.Zero
                    ? Marshal.PtrToStringUni(credential.UserName)
                    : null;
            }
            finally
            {
                CredFree(pointer);
            }
        }

        public static bool IsUnifiedCredential(string target)
        {
            string userName = GetUserName(target);
            return string.Equals(userName, UnifiedUserName, StringComparison.OrdinalIgnoreCase);
        }

        public static void Copy(string sourceTarget, string destinationTarget)
        {
            IntPtr pointer;
            if (!CredRead(sourceTarget, CredTypeGeneric, 0, out pointer))
            {
                throw new Win32Exception(
                    Marshal.GetLastWin32Error(),
                    "تعذرت قراءة بيانات اعتماد الحساب.");
            }

            IntPtr destinationName = IntPtr.Zero;
            try
            {
                Credential credential = (Credential)Marshal.PtrToStructure(
                    pointer,
                    typeof(Credential));
                destinationName = Marshal.StringToCoTaskMemUni(destinationTarget);
                credential.TargetName = destinationName;

                if (!CredWrite(ref credential, 0))
                {
                    throw new Win32Exception(
                        Marshal.GetLastWin32Error(),
                        "تعذر حفظ بيانات اعتماد الحساب.");
                }
            }
            finally
            {
                if (destinationName != IntPtr.Zero)
                {
                    Marshal.FreeCoTaskMem(destinationName);
                }
                CredFree(pointer);
            }
        }

        public static void Delete(string target)
        {
            if (!CredDelete(target, CredTypeGeneric, 0))
            {
                int error = Marshal.GetLastWin32Error();
                if (error != ErrorNotFound)
                {
                    throw new Win32Exception(error);
                }
            }
        }

        public static IList<string> ListAccounts()
        {
            var names = new List<string>();
            uint count;
            IntPtr arrayPointer;

            if (!CredEnumerate(AccountPrefix + "*", 0, out count, out arrayPointer))
            {
                int error = Marshal.GetLastWin32Error();
                if (error == ErrorNotFound)
                {
                    return names;
                }
                throw new Win32Exception(error);
            }

            try
            {
                for (int index = 0; index < count; index++)
                {
                    IntPtr credentialPointer = Marshal.ReadIntPtr(
                        arrayPointer,
                        index * IntPtr.Size);
                    Credential credential = (Credential)Marshal.PtrToStructure(
                        credentialPointer,
                        typeof(Credential));
                    string target = Marshal.PtrToStringUni(credential.TargetName);

                    if (!string.IsNullOrEmpty(target) &&
                        target.StartsWith(AccountPrefix, StringComparison.OrdinalIgnoreCase))
                    {
                        string name = target.Substring(AccountPrefix.Length);
                        if (!AccountOperations.IsReservedInternalName(name) &&
                            AccountOperations.IsValidAccountName(name))
                        {
                            names.Add(name);
                        }
                    }
                }
            }
            finally
            {
                CredFree(arrayPointer);
            }

            names.Sort(StringComparer.OrdinalIgnoreCase);
            return names;
        }
    }
}
