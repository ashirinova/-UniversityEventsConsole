using System.Globalization;
using System.Text;
using UniversityEventsConsole.Exceptions;
using UniversityEventsConsole.Models;
using UniversityEventsConsole.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

FileLoggerService logger = new FileLoggerService("events-log.txt");
EventManager eventManager = new EventManager(logger);

Console.WriteLine("=== Universitet Tədbirlərinin İdarə Edilməsi Sistemi ===");
Console.WriteLine($"Log faylı: {logger.LogFilePath}\n");

bool running = true;

while (running)
{
    Console.WriteLine("\n1. Yeni tədbir əlavə et");
    Console.WriteLine("2. Bütün tədbirləri göstər");
    Console.WriteLine("3. ID-yə görə tədbir tap");
    Console.WriteLine("4. Qəsdən xəta yarat (Debugging testi)");
    Console.WriteLine("0. Çıxış");
    Console.Write("Seçiminiz: ");

    string? choice = Console.ReadLine()?.Trim();
    string currentOperation = "Menu";

    try
    {
        switch (choice)
        {
            case "1":
                currentOperation = "Add Event";
                Console.Write("Tədbirin adı: ");
                string name = Console.ReadLine() ?? string.Empty;

                Console.Write("Tədbirin tarixi (yyyy-MM-dd): ");
                string dateInput = Console.ReadLine() ?? string.Empty;
                if (!DateTime.TryParseExact(
                    dateInput,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime eventDate))
                {
                    throw new InvalidEventException("Tarix formatı yanlışdır. Nümunə: 2026-12-15");
                }

                Console.Write("Maksimum iştirakçı sayı: ");
                string participantsInput = Console.ReadLine() ?? string.Empty;
                if (!int.TryParse(participantsInput, out int maxParticipants))
                {
                    throw new InvalidEventException("İştirakçı sayı tam ədəd olmalıdır.");
                }

                Event created = eventManager.AddEvent(name, eventDate, maxParticipants);
                Console.WriteLine($"[Uğurlu] Tədbir əlavə edildi -> {created}");
                break;

            case "2":
                currentOperation = "List Events";
                List<Event> allEvents = eventManager.GetAllEvents();
                if (allEvents.Count == 0)
                {
                    Console.WriteLine("Hazırda heç bir tədbir yoxdur.");
                }
                else
                {
                    Console.WriteLine("\n--- Tədbirlər siyahısı ---");
                    foreach (Event ev in allEvents)
                    {
                        Console.WriteLine(ev);
                    }
                }
                break;

            case "3":
                currentOperation = "Find Event";
                Console.Write("Axtarılan tədbirin ID-si: ");
                string idInput = Console.ReadLine() ?? string.Empty;

                // ID yerinə rəqəm olmayan məlumat daxil edildikdə FormatException atılır
                if (!int.TryParse(idInput, out int eventId))
                {
                    throw new FormatException($"'{idInput}' ədəd deyil. ID mütləq rəqəm olmalıdır.");
                }

                Event foundEvent = eventManager.GetEventById(eventId);
                Console.WriteLine($"[Tapıldı] {foundEvent}");
                break;

            case "4":
                currentOperation = "Intentional Bug Test";
                // Debugging üçün qəsdən xəta: mövcud olmayan ID və ya mənfi iştirakçı sayı
                Console.WriteLine("Qəsdən xəta ssenarisi başladılır (MaxParticipants = -5)...");
                eventManager.AddEvent("Debugging Seminar", DateTime.Today.AddDays(5), -5);
                break;

            case "0":
                currentOperation = "Exit";
                running = false;
                logger.Log(currentOperation, "Success");
                Console.WriteLine("Proqramdan çıxış edildi.");
                break;

            default:
                currentOperation = "Invalid Menu Choice";
                Console.WriteLine("Yanlış seçim! 0-4 arası rəqəm daxil edin.");
                logger.Log(currentOperation, "Error", "Yanlış menyu seçimi daxil edildi.");
                break;
        }
    }
    catch (InvalidEventException ex)
    {
        Console.WriteLine($"[Xəta - Etibarsız Tədbir Məlumatı]: {ex.Message}");
        logger.Log(currentOperation, "Error", ex.Message);
    }
    catch (KeyNotFoundException ex)
    {
        Console.WriteLine($"[Xəta - Tapılmadı]: {ex.Message}");
        logger.Log(currentOperation, "Error", ex.Message);
    }
    catch (FormatException ex)
    {
        Console.WriteLine($"[Xəta - Format Xətası]: {ex.Message}");
        logger.Log(currentOperation, "Error", ex.Message);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Gözlənilməz Xəta]: {ex.Message}");
        logger.Log(currentOperation, "Error", ex.Message);
    }
    finally
    {
        // Hər iterasiyadan sonra işləyən təhlükəsizlik/təmizlik bloku
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"[Finally] '{currentOperation}' əməliyyatı yekunlaşdı.");
        Console.ResetColor();
    }
}