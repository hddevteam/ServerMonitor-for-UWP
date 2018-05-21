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
    public sealed partial class AddServerPage : Page
    {
        AddServerPageViewModel model;
        public AddServerPage()
        {
            this.InitializeComponent();
            this.Loaded += AddServerPage_Loaded;
        }
        private void AddServerPage_Loaded(object sender, RoutedEventArgs e)
        {
            model = this.ViewModel as AddServerPageViewModel;
            model.OnLoaded(contactList, this.RightFrame1);
        }
        private void TestServerConnection(object sender, RoutedEventArgs e)
        {
            switch (model.ProtocolType)
            {
                case 0://ICMP

                    break;
                case 1://Socket
                    SocketRequest socketRequest = new SocketRequest();
                    socketRequest.TargetEndPoint =new System.Net.IPEndPoint(model.SiteAddress,model.Port)
                    break;

            }
        }
        private async void sendRequest(BasicRequest request,string uri)
        {
            Task<bool>resultTask= request.MakeRequest();
            await resultTask;
            bool result = resultTask.Result;
            new MessageDialog(request.Status + "\t耗时" + request.TimeCost).ShowAsync();
        }
    }
}
