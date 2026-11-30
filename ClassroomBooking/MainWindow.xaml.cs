using ClassroomBooking.Models;
using ClassroomBooking.Services;
using ClassroomBooking.Configuration;
using System;
using System.Linq;
using System.Windows;

namespace ClassroomBooking
{
    public partial class MainWindow : Window
    {
        private readonly AppSettings settings = ConfigService.Load();
        private readonly UserService userService = new UserService();
        private readonly RoomService roomService = new RoomService();
        private readonly BookingService bookingService = new BookingService();

        public MainWindow()
        {
            InitializeComponent();
            SupportLogger.Log("INFO: Приложение запущено");
            SupportLogger.Log($"INFO: Конфигурация загружена. Название: {settings.AppTitle}");
            Title = settings.AppTitle;
            StatusTextBlock.Text = settings.StatusMessage;
            UserComboBox.ItemsSource = userService.GetUsers();
            RoomComboBox.ItemsSource = roomService.GetRooms();
            BookingDatePicker.SelectedDate = DateTime.Today;

            RefreshBookings();
        }

        private void BookButton_Click(object sender, RoutedEventArgs e)
        {
                if (!(UserComboBox.SelectedItem is User user))
                {
                    SupportLogger.Log("WARNING: Пользователь не выбран");
                    StatusTextBlock.Text = "Выберите пользователя.";
                    return;
                }
            if (!(RoomComboBox.SelectedItem is Room room))
            {
                StatusTextBlock.Text = "Выберите аудиторию.";
                return;
            }
            if (!room.IsAvailable && !settings.AllowUnavailableRooms)
            {
                StatusTextBlock.Text = "Выбранная аудитория недоступна для бронирования.";
                return;
            }


            if (!(BookingDatePicker.SelectedDate is DateTime date))
            {
                StatusTextBlock.Text = "Выберите дату.";
                return;
            }

            if (!TimeSpan.TryParse(StartTimeTextBox.Text, out var startTime) ||
                !TimeSpan.TryParse(EndTimeTextBox.Text, out var endTime))
            {
                StatusTextBlock.Text = "Введите время в формате ЧЧ:ММ.";
                return;
            }

            if (startTime >= endTime)
            {
                StatusTextBlock.Text = "Время начала должно быть раньше времени окончания.";
                return;
            }
            if (!TimeSpan.TryParse(settings.WorkDayStart, out var workStart) ||
    !TimeSpan.TryParse(settings.WorkDayEnd, out var workEnd))
            {
                StatusTextBlock.Text = "Ошибка конфигурации.";
                return;
            }

            if (startTime < workStart || endTime > workEnd)
            {
                StatusTextBlock.Text = "Бронирование вне рабочего времени.";
                return;
            }

            if ((endTime - startTime).TotalMinutes < settings.MinBookingMinutes)
            {
                StatusTextBlock.Text = "Слишком короткое бронирование.";
                return;
            }
            var booking = new Booking
            {
                UserId = user.Id,
                RoomId = room.Id,
                Date = date,
                StartTime = startTime,
                EndTime = endTime
            };

            if (!bookingService.AddBooking(booking))
            {
                StatusTextBlock.Text = "На это время аудитория уже забронирована.";
                return;
            }

            StatusTextBlock.Text = "Бронирование создано.";
            RefreshBookings();
        }

        private void RefreshBookings()
        {
            var rooms = roomService.GetRooms();
            var users = userService.GetUsers();

            var items = bookingService.GetBookings()
                .Select(x =>
                {
                    var user = users.FirstOrDefault(u => u.Id == x.UserId);
                    var room = rooms.FirstOrDefault(r => r.Id == x.RoomId);

                    return $"{x.Date:dd.MM.yyyy} | " +
                           $"{x.StartTime:hh\\:mm}-{x.EndTime:hh\\:mm} | " +
                           $"{room?.Number} | {user?.Name}";
                })
                .ToList();

            BookingsListBox.ItemsSource = items;
        }
        private void SupportButton_Click(object sender, RoutedEventArgs e)
        {
            SupportRequestWindow window = new SupportRequestWindow();
            window.ShowDialog();
        }
    }
}