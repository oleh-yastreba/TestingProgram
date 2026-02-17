using Client.Command;
using Client.Core;
using Client.Views;
using ModelsLibrary.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Client.ViewModels
{
    public class AuthorizationViewModel : ViewModel
    {
        public int PortField { get; set; } = 9001;
        public string AddressField { get; set; } = "127.0.0.1";


        IPAddress addr;
        IPEndPoint ep;

        TcpClient client;
        BinaryFormatter bf;
        string status;

        public AuthorizationViewModel()
        {
            addr = IPAddress.Parse(AddressField);
            ep = new IPEndPoint(addr, PortField);
            bf = new BinaryFormatter();
            status = "GUEST";
        }

        public ObservableCollection<User> Users { get; set; }

        #region Accessors
        private string _login;
        public string Login
        {
            get { return _login; }
            set
            {
                _login = value;
                OnPropertyChanged("Login");
            }
        }
        private string _password;
        public string Password
        {
            get { return _password; }
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }
        #endregion


        #region Commands
        private readonly RelayCommand _signIn;
        public RelayCommand SignIn
        {
            get
            {
                return _signIn ?? (new RelayCommand(async obj =>
                {
                    string key = "AUTH";

                    if (string.IsNullOrWhiteSpace(Login))
                    {
                        MessageBox.Show("Enter Login", "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else if (string.IsNullOrWhiteSpace(Password))
                    {
                        MessageBox.Show("Enter Password", "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else
                    {
                        // 1 
                        MyRequest request = new MyRequest()
                        {
                            Header = key,
                            AuthUser = new User()
                            {
                                Id = 0,
                                Login = this.Login,
                                Password = this.Password
                            }
                        };

                        // 2 
                        client = new TcpClient();
                        client.Connect(ep);
                        NetworkStream ns = client.GetStream();
                        bf.Serialize(ns, request);

                        // 3
                        MyResponse response = (MyResponse)bf.Deserialize(ns);
                        string message = response.Message;
                        if (message == "SUCCESS")
                        {
                            status = Login;
                            MessageBox.Show("Authorization Successful!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            //*
                            if (response.UserRole == "admin")
                            {
                                AdminWindow window = new AdminWindow(response.CurrentUser);
                                window.Show();

                                ns.Close();
                                client.Close();

                                App.Current.MainWindow = window;
                                App.Current.Windows[0].Close();
                            }
                            if (response.UserRole == "user")
                            {
                                UserWindow window = new UserWindow(response.CurrentUser);
                                window.Show();
                                App.Current.MainWindow = window;
                                App.Current.Windows[0].Close();
                            }
                        }
                        else
                        {
                            status = "GUEST";
                            MessageBox.Show("Authorization Failed", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        ns.Close();
                        client.Close();
                    }
                }));
            }
        }
        #endregion

    }
}
