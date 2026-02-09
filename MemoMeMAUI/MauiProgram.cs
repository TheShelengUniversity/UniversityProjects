using CommunityToolkit.Maui;
using MemoMe.Services;
using MemoMe.ViewModels;
using MemoMe.Views;
using Microcharts.Maui;
using Plugin.Maui.Biometric;
using Realms;
using UraniumUI;
#if ANDROID
using Microsoft.Maui.Controls.Compatibility.Platform.Android;
#endif
#if DEBUG
using Maui.FreakyEffects;
using DotNet.Meteor.HotReload.Plugin;
#endif

namespace MemoMe;

public static class MauiProgram
{
    public static Realm RealmInstance = Realm.GetInstance(new RealmConfiguration("memorizeTrap.realm")
    {
        SchemaVersion = 1,
        ShouldDeleteIfMigrationNeeded = true,
        MigrationCallback = (migration, oldSchemaVersion) => {}
    });
    
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.Services.AddSingleton<IBiometric>(BiometricAuthenticationService.Default);

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .UseUraniumUI()
            .UseUraniumUIMaterial()
            .UseMicrocharts()
#if DEBUG
            .EnableHotReload()
            .ConfigureEffects(effects =>
            {
                effects.InitFreakyEffects();
            })
#endif
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("Inter-Regular.ttf", "InterRegular");
                fonts.AddFont("Inter-SemiBold.ttf", "InterSemiBold");
                fonts.AddFont("Inter-Bold.ttf", "InterBold");
            })
            .ConfigureEssentials(essentials =>
            {
                essentials.UseVersionTracking();
            });

        builder.Services.AddTransient<EditTodoItemViewModel>();
        builder.Services.AddSingleton<EditTodoItemPage>();
        
        builder.Services.AddSingleton<IFileService, FileService>();
        
        return builder.Build();
    }
}