using ServerMonitor.Services.RequestServices;
using ServerMonitor.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Popups;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// https://go.microsoft.com/fwlink/?LinkId=234238 上介绍了“空白页”项模板

namespace ServerMonitor.Views
{
    /// <summary>
    /// 可用于自身或导航至 Frame 内部的空白页。
    /// </summary>
    public sealed partial class AddWebsitePage : Page
    {
        AddWebsitePageViewModel model;
        public AddWebsitePage()
        {
            this.InitializeComponent();
            this.Loaded += AddWebsitePage_Loaded;
        }

        private void AddWebsitePage_Loaded(object sender, RoutedEventArgs e)
        {
            model = this.ViewModel as AddWebsitePageViewModel;
            model.OnLoaded(contactList, this.RightFrame1);
        }
        private void TestSiteConnection(object sender, RoutedEventArgs e)
        {
            switch (model.ProtocolType)
            {
                case 0:
                    CheckHttpRequestAsync();
                    break;
                case 1:
                    CheckHttpRequestAsync();
                    break;
                default:
                    break;
            }
        }
        private async void CheckHttpRequestAsync()
        {
            HTTPRequest request = HTTPRequest.Instance;
            request.Status = null;
            request.Uri = ProtocolType.SelectionBoxItem.ToString() + model.SiteAddress;
            Task<bool> result = request.MakeRequest();
            await result;
            bool test = result.Result;
            if (request.Status != null)
            {
                new MessageDialog(request.Status + "\t耗时" + request.TimeCost).ShowAsync();
            }
            else
            {
                new MessageDialog("域名错误").ShowAsync();
            }
        }
    }
}
