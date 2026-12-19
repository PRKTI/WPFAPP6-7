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
    public partial class Client : Page
    {
        private readonly users currentUser;
        private readonly string currentRole;
        private readonly string formattedFio;
        private readonly DispatcherTimer shiftTimer;
        private bool isLoggingOut;

        public Client(users user, string role)
        {
            InitializeComponent();

            currentUser = user;
            currentRole = string.IsNullOrWhiteSpace(role) ? "Пользователь" : role;
            formattedFio = ScheduleHelper.FormatFio(currentUser);

            txtRoleInfo.Text = currentUser == null
                ? $"Режим: {currentRole}"
                : $"Логин: {currentUser.login} | Роль: {currentRole}";

            txtWelcome.Text = currentUser == null
                ? "Вы вошли в гостевом режиме. Доступ ограничен рабочим расписанием."
                : $"Сессия активна для пользователя {formattedFio}.";

            shiftTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            shiftTimer.Tick += ShiftTimer_Tick;

            UpdateShiftUi(DateTime.Now);
            shiftTimer.Start();
        }

        private void ShiftTimer_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            if (ScheduleHelper.IsShiftExpired(now.TimeOfDay))
            {
                StopTimerAndRedirect(ScheduleHelper.ShiftEndedMessage);
                return;
            }

            UpdateShiftUi(now);
        }

        private void UpdateShiftUi(DateTime now)
        {
            TimeSpan timeOfDay = now.TimeOfDay;
            string greeting = ScheduleHelper.GetGreetingPrefix(timeOfDay);
            txtGreeting.Text = $"{greeting}, {formattedFio}!";

            txtCurrentTime.Text = $"Текущее время: {now:HH:mm:ss}";

            TimeSpan remaining = ScheduleHelper.GetTimeToShiftEnd(timeOfDay);
            txtShiftCountdown.Text = $"До окончания рабочего дня (19:00): {remaining:hh\\:mm\\:ss}";
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            if (shiftTimer != null && shiftTimer.IsEnabled)
            {
                shiftTimer.Stop();
            }
        }

        private void StopTimerAndRedirect(string message)
        {
            if (isLoggingOut)
            {
                return;
            }

            isLoggingOut = true;
            shiftTimer.Stop();

            if (!string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show(message);
            }

            if (NavigationService != null)
            {
                while (NavigationService.CanGoBack)
                {
                    NavigationService.RemoveBackEntry();
                }

                NavigationService.Navigate(new Autho());
            }
        }
    }
}
