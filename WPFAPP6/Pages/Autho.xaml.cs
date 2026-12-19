using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using WPFAPP6.Models;
using WPFAPP6.Services;

namespace WPFAPP6.Pages
{
    /// <summary>
    /// Логика взаимодействия для Autho.xaml
    /// </summary>
    public partial class Autho : Page
    {
        private const int MaxFailedAttempts = 3;
        private static readonly int[] LockoutDurationsSeconds = { 30, 60, 180 };

        private int failedAttempts;
        private int lockoutCycle;
        private int remainingSeconds;
        private bool hasLockedOnce;
        private readonly DispatcherTimer lockoutTimer;

        public Autho()
        {
            InitializeComponent();
            failedAttempts = 0;
            lockoutCycle = 0;
            hasLockedOnce = false;

            lockoutTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            lockoutTimer.Tick += LockoutTimer_Tick;
        }

        private int GetNextLockoutDuration()
        {
            int index = Math.Min(lockoutCycle, LockoutDurationsSeconds.Length - 1);
            int duration = LockoutDurationsSeconds[index];
            lockoutCycle += 1;
            return duration;
        }

        private void StartLockout(int seconds)
        {
            remainingSeconds = seconds;
            hasLockedOnce = true;
            SetControlsEnabled(false);

            tbTimer.Visibility = Visibility.Visible;
            tbTimer.Text = $"Превышено число попыток. Повторный ввод доступен через: {remainingSeconds} сек.";

            if (!lockoutTimer.IsEnabled)
            {
                lockoutTimer.Start();
            }
        }

        private void LockoutTimer_Tick(object sender, EventArgs e)
        {
            remainingSeconds -= 1;

            if (remainingSeconds > 0)
            {
                tbTimer.Text = $"Превышено число попыток. Повторный ввод доступен через: {remainingSeconds} сек.";
            }
            else
            {
                lockoutTimer.Stop();

                tbTimer.Visibility = Visibility.Collapsed;
                tbTimer.Text = string.Empty;
                SetControlsEnabled(true);

                failedAttempts = MaxFailedAttempts - 1;
                GenerateCaptcha();
                tblAttemptsInfo.Visibility = Visibility.Visible;
                tblAttemptsInfo.Text = "Осталось попыток: 1";
            }
        }

        private void SetControlsEnabled(bool isEnabled)
        {
            tbLogin.IsEnabled = isEnabled;
            pbPassword.IsEnabled = isEnabled;
            tbPasswordVisible.IsEnabled = isEnabled;
            cbShowPassword.IsEnabled = isEnabled;
            tbCaptcha.IsEnabled = isEnabled;
            btnEnter.IsEnabled = isEnabled;
            btnRefreshCaptcha.IsEnabled = isEnabled;
        }

        private string GetCurrentPassword()
        {
            return cbShowPassword.IsChecked == true
                ? tbPasswordVisible.Text.Trim()
                : pbPassword.Password.Trim();
        }

        private void ClearPasswordInput()
        {
            pbPassword.Password = string.Empty;
            tbPasswordVisible.Text = string.Empty;
        }

        private void cbShowPassword_Changed(object sender, RoutedEventArgs e)
        {
            if (cbShowPassword.IsChecked == true)
            {
                tbPasswordVisible.Text = pbPassword.Password;
                pbPassword.Visibility = Visibility.Collapsed;
                tbPasswordVisible.Visibility = Visibility.Visible;
            }
            else
            {
                pbPassword.Password = tbPasswordVisible.Text;
                tbPasswordVisible.Visibility = Visibility.Collapsed;
                pbPassword.Visibility = Visibility.Visible;
            }
        }

        private void btnEnterGuest_Click(object sender, RoutedEventArgs e)
        {
            TimeSpan now = DateTime.Now.TimeOfDay;
            if (!ScheduleHelper.IsWithinWorkingHours(now))
            {
                LogAttempt(null, "Гость", false, ScheduleHelper.OutOfHoursReason);
                MessageBox.Show(ScheduleHelper.AccessDeniedMessage);
                return;
            }

            NavigationService.Navigate(new Client(null, "Гость"));
        }

        private void btnRefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            tblCaptcha.Visibility = Visibility.Visible;
            tbCaptcha.Visibility = Visibility.Visible;
            btnRefreshCaptcha.Visibility = Visibility.Visible;
            tbCaptcha.Text = string.Empty;

            string captchaText = CaptchaGenerator.GenerateCaptchaText(6);
            tblCaptcha.Text = captchaText;
            tblCaptcha.TextDecorations = TextDecorations.Strikethrough;
        }

        private void LogAttempt(int? userId, string userLogin, bool isSuccess, string failReason)
        {
            try
            {
                var db = Helper.GetContext();
                var record = new LoginHistory
                {
                    id_user = userId,
                    UserLogin = string.IsNullOrWhiteSpace(userLogin) ? "(не указан)" : userLogin,
                    AttemptTime = DateTime.Now,
                    IsSuccess = isSuccess,
                    FailReason = failReason
                };
                db.LoginHistory.Add(record);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка записи в журнал аудита: " + ex.Message);
            }
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            if (lockoutTimer.IsEnabled)
            {
                return;
            }

            string login = tbLogin.Text.Trim();
            string password = GetCurrentPassword();
            string hashedPassword = Hash.HashPassword(password);

            var db = Helper.GetContext();
            var user = db.users.FirstOrDefault(x => x.login == login && x.password_hash == hashedPassword);

            bool captchaRequired = failedAttempts >= 1 || hasLockedOnce;
            bool captchaValid = !captchaRequired || string.Equals(tbCaptcha.Text.Trim(), tblCaptcha.Text, StringComparison.Ordinal);

            if (user != null && captchaValid)
            {
                TimeSpan now = DateTime.Now.TimeOfDay;
                if (!ScheduleHelper.IsWithinWorkingHours(now))
                {
                    LogAttempt(user.id_user, login, false, ScheduleHelper.OutOfHoursReason);
                    MessageBox.Show(ScheduleHelper.AccessDeniedMessage);
                    return;
                }

                failedAttempts = 0;
                lockoutCycle = 0;
                hasLockedOnce = false;
                tblAttemptsInfo.Visibility = Visibility.Collapsed;
                tbTimer.Visibility = Visibility.Collapsed;

                string roleName = user.roles != null ? user.roles.role_name : "Пользователь";
                LogAttempt(user.id_user, login, true, null);

                MessageBox.Show("Вы вошли под: " + roleName);
                LoadPage(roleName, user);
                return;
            }

            failedAttempts += 1;
            string reason = user == null
                ? "Неверный логин или пароль"
                : "Неверно введена CAPTCHA";

            LogAttempt(user?.id_user, login, false, reason);
            ClearPasswordInput();

            if (failedAttempts < MaxFailedAttempts)
            {
                int attemptsLeft = MaxFailedAttempts - failedAttempts;
                GenerateCaptcha();
                tblAttemptsInfo.Visibility = Visibility.Visible;
                tblAttemptsInfo.Text = $"Осталось попыток: {attemptsLeft}";

                MessageBox.Show(failedAttempts == 1
                    ? $"Вы ввели логин или пароль неверно! Осталось попыток: {attemptsLeft}"
                    : $"Данные введены неверно. CAPTCHA обновлена. Осталось попыток: {attemptsLeft}");
            }
            else
            {
                tblAttemptsInfo.Visibility = Visibility.Collapsed;
                int lockoutSeconds = GetNextLockoutDuration();
                MessageBox.Show($"Превышено число попыток. Форма заблокирована на {lockoutSeconds} секунд.");
                StartLockout(lockoutSeconds);
            }
        }

        private void LoadPage(string _role, users user)
        {
            failedAttempts = 0;
            tblCaptcha.Visibility = Visibility.Collapsed;
            tbCaptcha.Visibility = Visibility.Collapsed;
            btnRefreshCaptcha.Visibility = Visibility.Collapsed;
            tbCaptcha.Text = string.Empty;

            switch (_role)
            {
                case "Клиент":
                case "User":
                default:
                    NavigationService.Navigate(new Client(user, _role));
                    break;
            }
        }
    }
}
