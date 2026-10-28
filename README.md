# Syncfusion .NET MAUI DataPager Sample

This repository contains a sample .NET MAUI application that demonstrates the [Syncfusion .NET MAUI DataPager](https://www.syncfusion.com/maui-controls/maui-datapager) (`SfDataPager`) control paging data for a [DataGrid](https://www.syncfusion.com/maui-controls/maui-datagrid) (`SfDataGrid`).

## Overview

The sample generates 1,000 in-memory orders and displays them 20 rows at a time. `SfDataPager` takes the full collection as its `Source`, and the `SfDataGrid` binds to the pager's `PagedSource` so it shows only the current page.

```xml
<syncfusion:SfDataGrid ItemsSource="{Binding Source={x:Reference dataPager}, Path=PagedSource}" />

        <sfpager:SfDataPager x:Name="dataPager"
                             HorizontalOptions="Fill"
                             VerticalOptions="Center"
                             HeightRequest="50"
                             ButtonSize="36"
                             ButtonSpacing="8"
                             ButtonFontSize="14"
                             PageSize="20"
                             PageCount="8"
                             NumericButtonCount="8"
                             TargetGrid="{Reference dataGrid}"
                             Source="{Binding OrderInfoCollection}" >       
        </sfpager:SfDataPager>

```

### Features shown

- Paging a large collection with `SfDataPager`
- Binding `SfDataGrid` to `PagedSource`
- Configuring page size, page count and numeric button count
- Customizing button size, spacing and font size
- Automatic ellipsis for numeric buttons (`AutoEllipsisMode`)
- Optional styling through `DataPagerStyle` (commented example in `MainPage.xaml`)

## Project structure

```
DataPager_Application/
├── MainPage.xaml(.cs)   # DataGrid and DataPager UI
├── Model.cs             # OrderInfo model and OrderInfoRepository (sample data)
├── MauiProgram.cs       # App startup
├── App.xaml, AppShell.xaml
├── Platforms/           # Android, iOS, MacCatalyst, Windows
└── Resources/           # Fonts, images, styles
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) with the .NET MAUI workload (`dotnet workload install maui`)
- Visual Studio 2022/2026 with the ".NET Multi-platform App UI development" workload, or VS Code with the .NET MAUI extension
- For iOS/MacCatalyst: a Mac with Xcode. For Windows: Windows 10 (1809) or later

## Getting started

1. Clone the repository and open `DataPager_Application/DataPager_Application.slnx`.
2. Restore NuGet packages. The project uses:
   - `Syncfusion.Maui.DataPager` 35.1.42
   - `Syncfusion.Maui.DataGrid` 35.1.42
3. Select a target (Android, iOS, MacCatalyst or Windows) and run the app.

Or from the command line:

```bash
cd DataPager_Application
dotnet build -t:Run -f net10.0-android
```

## License key

Syncfusion controls require a license key. Get one from the [Syncfusion license key guide](https://help.syncfusion.com/common/essential-studio/licensing/overview) and register it at startup in `MauiProgram.cs`:

```csharp
Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("YOUR LICENSE KEY");
```

## Resources

- [DataPager documentation](https://help.syncfusion.com/maui/datapager/overview)
- [DataGrid documentation](https://help.syncfusion.com/maui/datagrid/overview)
- [Syncfusion .NET MAUI controls](https://www.syncfusion.com/maui-controls)

## Support

For questions, use the [Syncfusion support portal](https://support.syncfusion.com/) or the [community forums](https://www.syncfusion.com/forums).
