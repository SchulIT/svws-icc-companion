using Microsoft.Extensions.DependencyInjection;
using SchulIT.IccImport;
using SvwsClient.Tool.Unterricht;
using SvwsIccCompanion.IccImport;
using SvwsIccCompanion.Service;
using SvwsIccCompanion.Settings;
using SvwsIccCompanion.SvwsClient;
using SvwsIccCompanion.UI;
using SvwsIccCompanion.View;
using SvwsIccCompanion.ViewModel;
using SvwsIccCompanion.ViewModel.Import;
using HttpClientFactory = SvwsIccCompanion.SvwsClient.HttpClientFactory;
using IHttpClientFactory = SvwsIccCompanion.SvwsClient.IHttpClientFactory;

namespace SvwsIccCompanion.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static void AddCommonServices(this IServiceCollection collection)
        {
            collection.AddSingleton<ISettingsManager, JsonSettingsManager>();
            
            collection.AddSingleton<IDispatcherHelper, DispatcherHelper>();
            collection.AddSingleton<IRestClientFactory, RestClientFactory>();
            collection.AddSingleton<IHttpClientFactory, HttpClientFactory>();
            collection.AddSingleton<IIccImporterConfigurator, IccImporterConfigurator>();
            collection.AddSingleton<SchulIT.IccImport.IHttpClientFactory, IccImport.HttpClientFactory>();
            collection.AddSingleton<IccExport.IHttpClientFactory, IccExport.HttpClientFactory>();
            collection.AddSingleton<IccExport.IIccExportApiClientFactory, IccExport.IccExportApiClientFactory>();
            collection.AddSingleton<ILogger, NullLogger>();
            collection.AddSingleton<IIccImporter, IccImporter>();
            collection.AddSingleton<ICachedUnterrichtResolver, CachedUnterrichtResolver>();
            collection.AddSingleton<IIdResolver, IdResolver>();
            collection.AddSingleton<INameResolver, NameResolver>();
            collection.AddSingleton<UnterrichtResolver>();

            collection.AddSingleton<SettingsViewModel>();
            collection.AddSingleton<SplashScreenViewModel>();
            collection.AddSingleton<SvwsViewModel>();
            collection.AddSingleton<AboutViewModel>();
            collection.AddSingleton<ImportViewModel>();
            collection.AddSingleton<ExportViewModel>();

            collection.AddSingleton<IImportTaskViewModel, ImportGradesTaskViewModel>();
            collection.AddSingleton<IImportTaskViewModel, ImportGradeTeachersTaskViewModel>();
            collection.AddSingleton<IImportTaskViewModel, ImportGradeMembershipsTaskViewModel>();
            collection.AddSingleton<IImportTaskViewModel, ImportLearningManagementSystemsTaskViewModel>();
            collection.AddSingleton<IImportTaskViewModel, ImportPrivacyCategoriesTaskViewModel>();
            collection.AddSingleton<IImportTaskViewModel, ImportStudentLearningManagementSystemsTaskViewModel>();
            collection.AddSingleton<IImportTaskViewModel, ImportStudentsTaskViewModel>();
            collection.AddSingleton<IImportTaskViewModel, ImportStudyGroupMembershipTaskViewModel>();
            collection.AddSingleton<IImportTaskViewModel, ImportStudyGroupsTaskViewModel>();
            collection.AddSingleton<IImportTaskViewModel, ImportSubjectsTaskViewModel>();
            collection.AddSingleton<IImportTaskViewModel, ImportTeachersTaskViewModel>();
            collection.AddSingleton<IImportTaskViewModel, ImportTuitionsTaskViewModel>();

            collection.AddSingleton<ImportPage>();
            collection.AddSingleton<ExportPage>();
            collection.AddSingleton<AboutPage>();
            collection.AddSingleton<SettingsPage>();
            collection.AddSingleton<SplashScreen>();
            collection.AddSingleton<MainView>();
        }
    }
}
