using Microsoft.Maui.ApplicationModel;

namespace InspectorManagementApplication.Views;

public sealed class AboutPage : ContentPage
{
    public AboutPage()
    {
        Title = "About";
        BackgroundColor = Colors.White;

        VerticalStackLayout content = new()
        {
            Padding = 24,
            Spacing = 16,
            Children =
            {
                new Label
                {
                    Text = "Site Inspection App",
                    FontSize = 24,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Colors.Black
                },
                new Label
                {
                    Text = "Application and device information",
                    FontSize = 14,
                    TextColor = Colors.DimGray
                }
            }
        };

        AddInfo(content, "App name", AppInfo.Current.Name);
        AddInfo(content, "App version", AppInfo.Current.VersionString);
        AddInfo(content, "Build", AppInfo.Current.BuildString);
        AddInfo(content, "Device name", DeviceInfo.Current.Name);
        AddInfo(content, "Manufacturer", DeviceInfo.Current.Manufacturer);
        AddInfo(content, "Model", DeviceInfo.Current.Model);
        AddInfo(content, "Platform", DeviceInfo.Current.Platform.ToString());
        AddInfo(content, "Operating system", DeviceInfo.Current.VersionString);
        AddInfo(content, "Device type", DeviceInfo.Current.DeviceType.ToString());
        AddInfo(content, "Device idiom", DeviceInfo.Current.Idiom.ToString());

        content.Children.Add(new Label
        {
            Text = "Device details are provided by the operating system and may vary by platform and device model.",
            FontSize = 12,
            TextColor = Colors.DimGray,
            Margin = new Thickness(0, 8, 0, 0)
        });

        Content = new ScrollView { Content = content };
    }

    private static void AddInfo(
        VerticalStackLayout layout,
        string name,
        string? value)
    {
        layout.Children.Add(new VerticalStackLayout
        {
            Spacing = 4,
            Children =
            {
                new Label
                {
                    Text = name,
                    FontSize = 12,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Colors.DimGray
                },
                new Label
                {
                    Text = string.IsNullOrWhiteSpace(value)
                        ? "Not available"
                        : value,
                    FontSize = 16,
                    TextColor = Colors.Black
                }
            }
        });
    }
}
