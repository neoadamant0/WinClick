using System.Globalization;

namespace WinClick.Services;

public sealed class LocalizationService
{
    private readonly string _language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();

    public string Settings => Text("Settings", "Настройки", "Einstellungen", "Paramètres", "Ajustes", "Налаштування");
    public string Interval => Text("Interval, ms", "Интервал, мс", "Intervall, ms", "Intervalle, ms", "Intervalo, ms", "Інтервал, мс");
    public string MouseButton => Text("Button", "Кнопка", "Taste", "Bouton", "Botón", "Кнопка");
    public string ClickMode => Text("Click mode", "Режим клика", "Klickmodus", "Mode de clic", "Modo de clic", "Режим кліку");
    public string HotKey => Text("Hotkey", "Горячая клавиша", "Hotkey", "Raccourci", "Tecla rápida", "Гаряча клавіша");
    public string RunOptions => Text("Run options", "Параметры запуска", "Startoptionen", "Options d'exécution", "Opciones de ejecución", "Параметри запуску");
    public string StartDelay => Text("Start delay, ms", "Задержка, мс", "Startverzögerung, ms", "Délai de départ, ms", "Retraso inicial, ms", "Затримка, мс");
    public string Jitter => Text("Random +/- ms", "Разброс +/- мс", "Zufall +/- ms", "Aléatoire +/- ms", "Aleatorio +/- ms", "Розкид +/- мс");
    public string StopAfter => Text("Stop after", "Остановить после", "Stoppen nach", "Arrêter après", "Detener después de", "Зупинити після");
    public string AlwaysOnTop => Text("Always on top", "Поверх окон", "Immer im Vordergrund", "Toujours au premier plan", "Siempre visible", "Поверх вікон");
    public string StatusTitle => Text("Status", "Статус", "Status", "État", "Estado", "Статус");
    public string StatusLabel => Text("Status:", "Статус:", "Status:", "État :", "Estado:", "Статус:");
    public string ClicksLabel => Text("Clicks:", "Клики:", "Klicks:", "Clics :", "Clics:", "Кліки:");
    public string Start => Text("Start", "Старт", "Start", "Démarrer", "Iniciar", "Старт");
    public string Reset => Text("Reset", "Сброс", "Zurücksetzen", "Réinitialiser", "Restablecer", "Скинути");
    public string Running => Text("Running", "Работает", "Läuft", "En cours", "En ejecución", "Працює");
    public string Single => Text("Single", "Одинарный", "Einzeln", "Simple", "Simple", "Одинарний");
    public string Double => Text("Double", "Двойной", "Doppelt", "Double", "Doble", "Подвійний");
    public string Left => Text("Left", "Левая", "Links", "Gauche", "Izquierdo", "Ліва");
    public string Right => Text("Right", "Правая", "Rechts", "Droite", "Derecho", "Права");
    public string UnlimitedPlaceholder => Text("0 = unlimited", "0 = без лимита", "0 = unbegrenzt", "0 = illimité", "0 = sin límite", "0 = без ліміту");
    public string Stopped => Text("stopped", "остановлен", "gestoppt", "arrêté", "detenido", "зупинено");
    public string Completed => Text("completed", "завершено", "abgeschlossen", "terminé", "completado", "завершено");
    public string CursorOverApp => Text("paused - cursor over app", "пауза - курсор над приложением", "Pause - Cursor über App", "pause - curseur sur l'application", "pausa - cursor sobre la app", "пауза - курсор над застосунком");

    public string RunOptionsHelpTitle => Text("What do these options mean?", "Что означают эти параметры?", "Was bedeuten diese Optionen?", "Que signifient ces options ?", "¿Qué significan estas opciones?", "Що означають ці параметри?");
    public string StartDelayHelp => Text(
        "Start delay is a pause before the first click. It gives you time to move the cursor away from this app.",
        "Задержка - это пауза перед первым кликом. Она нужна, чтобы вы успели увести курсор с окна программы.",
        "Die Startverzögerung ist eine Pause vor dem ersten Klick. So haben Sie Zeit, den Cursor von der App wegzubewegen.",
        "Le délai de départ est une pause avant le premier clic. Il vous laisse le temps d'éloigner le curseur de l'application.",
        "El retraso inicial es una pausa antes del primer clic. Te da tiempo para mover el cursor fuera de la app.",
        "Затримка - це пауза перед першим кліком. Вона дає час відвести курсор від вікна програми.");
    public string JitterHelp => Text(
        "Random +/- ms slightly changes every interval. Example: 500 ms with 100 gives about 400-600 ms between clicks.",
        "Разброс +/- мс немного меняет каждый интервал. Например: 500 мс и разброс 100 дадут примерно 400-600 мс между кликами.",
        "Zufall +/- ms ändert jedes Intervall leicht. Beispiel: 500 ms mit 100 ergibt etwa 400-600 ms zwischen Klicks.",
        "Aléatoire +/- ms modifie légèrement chaque intervalle. Exemple : 500 ms avec 100 donne environ 400-600 ms entre les clics.",
        "Aleatorio +/- ms cambia un poco cada intervalo. Ejemplo: 500 ms con 100 da unos 400-600 ms entre clics.",
        "Розкид +/- мс трохи змінює кожен інтервал. Наприклад: 500 мс і розкид 100 дадуть приблизно 400-600 мс між кліками.");
    public string StopAfterHelp => Text(
        "Stop after is a click limit. 0 means the clicker works until you stop it manually.",
        "Остановить после - это лимит кликов. 0 значит, что кликер работает, пока вы сами его не остановите.",
        "Stoppen nach ist ein Klicklimit. 0 bedeutet, dass der Klicker läuft, bis Sie ihn manuell stoppen.",
        "Arrêter après est une limite de clics. 0 signifie que le clickeur fonctionne jusqu'à l'arrêt manuel.",
        "Detener después de es un límite de clics. 0 significa que funciona hasta que lo detengas manualmente.",
        "Зупинити після - це ліміт кліків. 0 означає, що клікер працює, доки ви не зупините його вручну.");
    public string AlwaysOnTopHelp => Text(
        "Always on top keeps this window above other windows, so settings remain easy to reach.",
        "Поверх окон удерживает окно программы над другими окнами, чтобы настройки были под рукой.",
        "Immer im Vordergrund hält dieses Fenster über anderen Fenstern, damit die Einstellungen erreichbar bleiben.",
        "Toujours au premier plan garde cette fenêtre au-dessus des autres pour accéder facilement aux réglages.",
        "Siempre visible mantiene esta ventana encima de las demás para tener los ajustes a mano.",
        "Поверх вікон тримає вікно програми над іншими, щоб налаштування були під рукою.");

    public string StartDelayToolTip => StartDelayHelp;
    public string JitterToolTip => JitterHelp;
    public string StopAfterToolTip => StopAfterHelp;
    public string AlwaysOnTopToolTip => AlwaysOnTopHelp;
    public string RunOptionsHelpToolTip => Text("Explain these options", "Объяснить параметры", "Optionen erklären", "Expliquer ces options", "Explicar estas opciones", "Пояснити параметри");
    public string TrayShow => Text("Show", "Показать", "Anzeigen", "Afficher", "Mostrar", "Показати");
    public string TrayStartStop => Text("Start / Stop", "Старт / стоп", "Start / Stopp", "Démarrer / arrêter", "Iniciar / detener", "Старт / стоп");
    public string TrayExit => Text("Exit", "Выход", "Beenden", "Quitter", "Salir", "Вийти");

    public string StartStopHint(string hotKey) => Text($"{hotKey}: start/stop", $"{hotKey}: старт/стоп", $"{hotKey}: Start/Stopp", $"{hotKey} : démarrer/arrêter", $"{hotKey}: iniciar/detener", $"{hotKey}: старт/стоп");
    public string WaitStatus(int milliseconds) => Text($"wait {milliseconds} ms", $"ожидание {milliseconds} мс", $"warte {milliseconds} ms", $"attente {milliseconds} ms", $"espera {milliseconds} ms", $"очікування {milliseconds} мс");
    public string MoveCursorStatus(string hotKey) => Text($"move cursor - {hotKey} stops", $"уведите курсор - {hotKey} остановит", $"Cursor bewegen - {hotKey} stoppt", $"déplacez le curseur - {hotKey} arrête", $"mueve el cursor - {hotKey} detiene", $"відведіть курсор - {hotKey} зупинить");
    public string RunningStatus(string hotKey) => Text($"running - {hotKey} stops", $"работает - {hotKey} остановит", $"läuft - {hotKey} stoppt", $"en cours - {hotKey} arrête", $"en ejecución - {hotKey} detiene", $"працює - {hotKey} зупинить");
    public string ErrorStatus(string message) => Text($"error - {message}", $"ошибка - {message}", $"Fehler - {message}", $"erreur - {message}", $"error - {message}", $"помилка - {message}");

    private string Text(string english, string russian, string german, string french, string spanish, string ukrainian)
    {
        return _language switch
        {
            "ru" => russian,
            "de" => german,
            "fr" => french,
            "es" => spanish,
            "uk" => ukrainian,
            _ => english
        };
    }
}
