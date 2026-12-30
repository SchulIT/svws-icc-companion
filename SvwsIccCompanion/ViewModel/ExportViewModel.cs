using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchulIT.IccExportClient;
using SchulIT.SvwsClient;
using SvwsClient;
using SvwsClient.Tool;
using SvwsIccCompanion.IccExport;
using SvwsIccCompanion.Settings;
using SvwsIccCompanion.SvwsClient;
using SvwsIccCompanion.UI.Dialog;

namespace SvwsIccCompanion.ViewModel;

public partial class ExportViewModel : ObservableRecipient
{
    #region Properties

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ExportGradesCommand))]
    [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
    public partial bool IsBusy { get; protected set; }

    [ObservableProperty] public partial string Output { get; private set; } = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ExportGradesCommand))]
    [NotifyCanExecuteChangedFor(nameof(LoadGradesCommand))]
    public partial Schuljahresabschnitt? SelectedSection { get; set; } = null;

    public ObservableCollection<Schuljahresabschnitt> Sections { get; } = [];

    public ObservableCollection<KlassenDaten> SelectedGrades { get; } = [];

    [ObservableProperty] public partial string SelectedGradesAsString { get; private set; } = "Keine Klassen ausgewählt";

    public ObservableCollection<KlassenDaten> Grades { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ExportGradesCommand))]
    public partial string Password { get; set; } = string.Empty;

    [ObservableProperty] public partial bool DebugOutput { get; set; } = false;

    [ObservableProperty] public partial bool WriteRemarks { get; set; } = true;
    [ObservableProperty] public partial bool WriteOverallAbsences { get; set; } = true;
    [ObservableProperty] public partial bool WriteAbsencesPerSubjectOrCourse { get; set; } = true;
    [ObservableProperty] public partial bool WriteGrades { get; set; } = true;

    public SvwsViewModel SvwsViewModel { get; }

    #endregion

    private CancellationTokenSource? cts;

    #region Commands

    public AsyncRelayCommand LoadSectionsCommand { get; private set; }
    public AsyncRelayCommand LoadGradesCommand { get; private set; }
    public RelayCommand SelectAllGradesCommand { get; private set; }
    public RelayCommand UnselectAllGradesCommand { get; private set; }

    public AsyncRelayCommand ExportGradesCommand { get; private set; }
    public RelayCommand CancelCommand { get; private set; }

    #endregion

    #region Services

    private readonly IRestClientFactory restClientFactory;
    private readonly ISettingsManager settingsManager;
    private readonly IIccExportApiClientFactory clientFactory;
    private readonly IDialogHelper dialogHelper;

    #endregion

    public ExportViewModel(IRestClientFactory restClientFactory, ISettingsManager settingsManager,
        IIccExportApiClientFactory clientFactory, IDialogHelper dialogHelper, SvwsViewModel svwsViewModel)
    {
        this.restClientFactory = restClientFactory;
        this.settingsManager = settingsManager;
        this.clientFactory = clientFactory;
        this.dialogHelper = dialogHelper;
        this.SvwsViewModel = svwsViewModel;

        LoadSectionsCommand = new AsyncRelayCommand(LoadSectionsAsync);
        LoadGradesCommand = new AsyncRelayCommand(LoadGradesAsync);
        ExportGradesCommand = new AsyncRelayCommand(ExportGradesAsync, CanExportGrades);
        CancelCommand = new RelayCommand(Cancel, CanCancel);

        SelectAllGradesCommand = new RelayCommand(SelectAllGrades);
        UnselectAllGradesCommand = new RelayCommand(UnselectAllGrades);

        Sections.CollectionChanged += async (sender, args) => { LoadGradesCommand?.NotifyCanExecuteChanged(); };

        Grades.CollectionChanged += (sender, args) => { SelectedGrades.Clear(); };

        SelectedGrades.CollectionChanged += (sender, args) =>
        {
            ExportGradesCommand?.NotifyCanExecuteChanged();

            if (!SelectedGrades.Any())
            {
                SelectedGradesAsString = "Keine Klassen ausgewählt";
            }
            else
            {
                SelectedGradesAsString = string.Join(", ", SelectedGrades.Select(x => x.Kuerzel).Order());
            }
        };
    }

    private void SelectAllGrades()
    {
        UnselectAllGrades();
        foreach (var klasse in Grades)
        {
            SelectedGrades.Add(klasse);
        }
    }

    private void UnselectAllGrades()
    {
        SelectedGrades.Clear();
    }

    public async Task LoadSectionsAsync()
    {
        try
        {
            var client = restClientFactory.GetClient();
            var stammdaten = await client.GetSchuleStammdatenAsync(settingsManager.Settings.Svws.Schema);

            Sections.Clear();
            Grades.Clear();
            SelectedGrades.Clear();

            foreach (var section in stammdaten.Abschnitte)
            {
                Sections.Add(section);
            }

            SelectedSection = Sections.FirstOrDefault(x => x.Id == stammdaten.IdSchuljahresabschnitt);
        }
        catch (Exception ex)
        {
            await dialogHelper.ShowAsync(
                new ErrorDialog
                {
                    Title = "Fehler",
                    Header = "Fehler beim Abrufen des aktuellen Schuljahres",
                    Content = "Beim Abrufen des aktuellen Schuljahres ist ein Fehler aufgetreten",
                    Exception = ex
                });
        }

        await LoadGradesAsync();
    }

    private async Task LoadGradesAsync()
    {
        try
        {
            var client = restClientFactory.GetClient();
            var klassen =
                await client.GetListKlassenDatenBySchuljahresabschnittAsync(settingsManager.Settings.Svws.Schema,
                    SelectedSection.Id);
            Grades.Clear();

            foreach (var klasse in klassen)
            {
                if (klasse.Schueler.Any())
                {
                    Grades.Add(klasse);
                }
            }
        }
        catch (Exception ex)
        {
            await dialogHelper.ShowAsync(
                new ErrorDialog
                {
                    Title = "Fehler",
                    Header = "Fehler beim Abrufen der Klassen",
                    Content = "Beim Abrufen der Klassen ist ein Fehler aufgetreten",
                    Exception = ex
                });
        }
    }

    public bool CanLoadGrades() => !IsBusy && SelectedSection != null;

    private void AppendOutput(string line)
    {
        Output = Output + "\n" + "[" + DateTime.Now.ToString(CultureInfo.InvariantCulture) + "] " + line;
    }

    private void AppendDebugOutput(string line)
    {
        if (DebugOutput == false)
        {
            return;
        }

        AppendOutput("[DEBUG] " + line);
    }

    private async Task ExportGradesAsync()
    {
        try
        {
            Output = string.Empty;

            IsBusy = true;
            cts = new CancellationTokenSource();

            var iccExportClient = clientFactory.GetClient();

            AppendOutput("Hole Schlüssel zum Entschlüsseln");
            var encryptionKey = await iccExportClient.ExportBookEncryptionKeyAsync(cts.Token);
            AppendOutput("Entschlüssle den Schlüssel");

            var masterKey = DecryptMasterKey(encryptionKey, Password);

            AppendOutput("Schlüssel liegt vor. Fahre fort.");

            var summaryRequests = new List<Func<Task<StudentSummary>>>();

            AppendOutput($"Hole Zusammenfassung für {SelectedGrades.Select(x => x.Schueler.Count).Sum()} Schülerinnen und Schüler");

            foreach (var klasse in SelectedGrades)
            {
                foreach (var student in klasse.Schueler)
                {
                    summaryRequests.Add(() => iccExportClient.ExportBookStudentSummaryAsync(SelectedSection.Schuljahr, SelectedSection.Abschnitt, student.Id.ToString(), cts.Token));
                }
            }

            AppendOutput("Warte, bis alle Anfragen vom ICC beantwortet wurden (dies kann einige Zeit in Anspruch nehmen)");
            var summaries = await BatchRequest.SendRequestAsync(summaryRequests);
            AppendOutput("Alle Zusammenfassungen erhalten");

            var svwsClient = restClientFactory.GetClient();

            AppendOutput("Lade alle Fächer vom SVWS-Server");
            var faecher = (await svwsClient.GetFaecherAsync(settingsManager.Settings.Svws.Schema)) .ToDictionary(k => k.Id, v => v);
            AppendOutput("Lade alle Kurse für das ausgewählte Schuljahr vom SVWS-Server");
            var kurse = (await svwsClient.GetKurseFuerAbschnittAsync(settingsManager.Settings.Svws.Schema, SelectedSection.Id)).ToDictionary(k => k.Id, v => v);

            var patchRequests = new List<Func<Task>>();

            foreach (var klasse in SelectedGrades)
            {
                foreach (var student in klasse.Schueler)
                {
                    AppendOutput(
                        $"Noten und Fehlstunden für Schüler/Schülerin mit der ID {student.Id} ({student.Nachname}, {student.Vorname}, Klasse {klasse.Kuerzel}) in die SVWS-Datenbank schreiben");

                    var summary = summaries.FirstOrDefault(x => x.StudentId == student.Id.ToString());

                    if (summary == null)
                    {
                        AppendDebugOutput("Keine Zusammenfassung gefunden. Überspringe.");
                        continue;
                    }

                    AppendDebugOutput("Lernabschnitte abfragen");
                    var lernabschnittsdatenListe = await svwsClient.GetSchuelerLernabschnittsdatenByIdSchuelerAndIdJahresabschnittAsync(
                            settingsManager.Settings.Svws.Schema, student.Id, SelectedSection.Id);
                    var aktuellerLernabschnitt = lernabschnittsdatenListe.FirstOrDefault(x => x.WechselNr == 0);

                    if (aktuellerLernabschnitt == null)
                    {
                        AppendDebugOutput("Kein aktueller Lernabschnitt vorhanden.");
                    }

                    var lernabschnittPatch = new PatchDocument<SchuelerLernabschnittsdaten>();
                    if (WriteOverallAbsences)
                    {
                        lernabschnittPatch.Add(nameof(SchuelerLernabschnittsdaten.FehlstundenGesamt), summary.AbsentLessonCount);
                        lernabschnittPatch.Add(nameof(SchuelerLernabschnittsdaten.FehlstundenUnentschuldigt), summary.NotExcusedLessonCount);
                    }

                    if (lernabschnittPatch.Count > 0)
                    {
                        patchRequests.Add(() =>
                            svwsClient.PartialPatchSchuelerLernabschnittsdatenAsync(settingsManager.Settings.Svws.Schema, aktuellerLernabschnitt.Id, lernabschnittPatch, cts.Token));
                    }

                    if (WriteRemarks)
                    {
                        var bermerkungenPatch = new PatchDocument<ENMv1LeistungBemerkungen>();
                        bermerkungenPatch.Add(nameof(ENMv1LeistungBemerkungen.AUE), summary.Comment);
                        
                        patchRequests.Add(() => svwsClient.PartialPatchENMv1LeistungBemerkungenAsync(settingsManager.Settings.Svws.Schema, student.Id, bermerkungenPatch));
                    }

                    foreach (var leistungsdaten in aktuellerLernabschnitt.Leistungsdaten)
                    {
                        if (leistungsdaten.LehrerID == null)
                        {
                            continue;
                        }

                        var kurs = leistungsdaten.KursID != null && kurse.TryGetValue(leistungsdaten.KursID.Value, out var kursValue) ? kursValue : null;
                        var fach = faecher.TryGetValue(leistungsdaten.FachID, out var fachValue) ? fachValue : null;

                        TuitionSummary? tuitionSummary = null;
                        EncryptedGrade? note = null;

                        if (leistungsdaten.KursID != null)
                        {
                            AppendDebugOutput($"Hole Note für Kurs {kurs?.Kuerzel} (Fach: {fach.Kuerzel}).");
                            tuitionSummary = summary.TuitionSummaries.FirstOrDefault(x => x.TuitionId == leistungsdaten.KursID.ToString());
                            note = tuitionSummary?.EncryptedGrade;
                        }
                        else
                        {
                            AppendDebugOutput($"Hole Note für Fach: {fach.Kuerzel}.");
                            tuitionSummary = summary.TuitionSummaries.FirstOrDefault(x => x.TuitionId == $"{fach.Kuerzel}-{klasse.Kuerzel}");

                            if (tuitionSummary == null ||
                                !tuitionSummary.TeacherIds.Contains(leistungsdaten.LehrerID.ToString()) ||
                                (leistungsdaten.ZusatzkraftID != null &&
                                 !tuitionSummary.TeacherIds.Contains(leistungsdaten.ZusatzkraftID.ToString())))
                            {
                                tuitionSummary = null;
                            }

                            note = tuitionSummary?.EncryptedGrade;
                        }

                        if (note == null || tuitionSummary == null)
                        {
                            continue;
                        }

                        var plaintextNote = Decrypt(note.Ciphertext, note.Iv, masterKey);
                        plaintextNote = ConvertIfNecessary(plaintextNote, tuitionSummary.ConversionMap);

                        var patch = new PatchDocument<SchuelerLeistungsdaten>();
                        if (WriteGrades)
                        {
                            patch.Add(nameof(SchuelerLeistungsdaten.Note), plaintextNote);
                        }

                        if (WriteAbsencesPerSubjectOrCourse)
                        {
                            patch.Add(nameof(SchuelerLeistungsdaten.FehlstundenGesamt), tuitionSummary.AbsentLessonCount);
                            patch.Add(nameof(SchuelerLeistungsdaten.FehlstundenUnentschuldigt), tuitionSummary.NotExcusedLessonCount);
                        }

                        if (patch.Count > 0)
                        {
                            patchRequests.Add(() => svwsClient.PartialPatchSchuelerLeistungsdatenAsync(settingsManager.Settings.Svws.Schema, leistungsdaten.Id, patch, cts.Token));
                        }
                    }
                }
            }

            AppendOutput("Schreibe alles in die SVWS-Datenbank. Dieser Vorgang kann einige Zeit in Anspruch nehmen.");
            await BatchRequest.SendRequestAsync(patchRequests);
            AppendOutput("Fertig.");
        }
        catch (Exception ex)
        {
            await dialogHelper.ShowAsync(
                new ErrorDialog
                {
                    Title = "Fehler",
                    Header = "Fehler beim Exportieren der Noten",
                    Content = "Beim Exportieren der Noten ist ein Fehler aufgetreten.",
                    Exception = ex
                });
        }
        finally
        {
            IsBusy = false;
            cts = null;
        }
    }

    private bool CanExportGrades() => !IsBusy && SelectedSection != null && SelectedGrades.Count > 0 && !string.IsNullOrEmpty(Password);

    private void Cancel()
    {
        cts?.Cancel();
    }

    private bool CanCancel() => IsBusy;

    private static byte[] DecryptMasterKey(EncryptionKey encryptionKey, string passphrase)
    {
        var derivedKey = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(passphrase),
            Convert.FromHexString(encryptionKey.DerivationParams.Salt),
            encryptionKey.DerivationParams.Iterations,
            HashAlgorithmName.SHA256,
            16
        );

        var masterKeyHex = Decrypt(encryptionKey.EncryptedMasterKey.Ciphertext, encryptionKey.EncryptedMasterKey.Iv,
            derivedKey);

        return Convert.FromHexString(masterKeyHex);
    }

    private static string Decrypt(string ciphertext, string cipherIv, byte[] masterKey)
    {
        const int tagSize = 16;

        byte[] input = Convert.FromHexString(ciphertext);
        byte[] iv = Convert.FromHexString(cipherIv);
        byte[] plain = new byte[input.Length - tagSize];

        using var aes = new AesGcm(masterKey, tagSize);
        aes.Decrypt(iv, input[..^tagSize], input[^tagSize..], plain);
        return JsonSerializer.Deserialize<string>(Encoding.UTF8.GetString(plain));
    }

    private static string ConvertIfNecessary(string plaintext, IEnumerable<Conversion> conversions)
    {
        var conversion = conversions.FirstOrDefault(x => x.From == plaintext);

        if (conversion == null)
        {
            return plaintext;
        }

        return conversion.To;
    }
}