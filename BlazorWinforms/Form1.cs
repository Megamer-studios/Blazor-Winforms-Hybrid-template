using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorWinforms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            var services = new ServiceCollection();
            services.AddWindowsFormsBlazorWebView();
            blazorWebView1.HostPage = "wwwroot\\index.html";


            //services.AddSingleton<ThemeService>(); // Service example

            var serviceProvider = services.BuildServiceProvider();


            blazorWebView1.Services = serviceProvider;

            blazorWebView1.RootComponents.Add<App>("#app");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
