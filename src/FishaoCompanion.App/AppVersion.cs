namespace FishaoCompanion.App;
internal static class AppVersion
{
    internal static string Display=>Format(typeof(App).Assembly.GetName().Version??new Version(0,0,0));
    internal static string Format(Version version)=>"v"+(version.Revision>0?version.ToString(4):version.ToString(3));
}
