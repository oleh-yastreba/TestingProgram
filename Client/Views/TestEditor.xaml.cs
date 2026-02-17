using Client.ViewModels;
using ModelsLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Client.Views
{
    /// <summary>
    /// Interaction logic for TestEditor.xaml
    /// </summary>
    public partial class TestEditor : Window
    {
        private Test _createdTest;
        public Test CreatedTest
        {
            get { return _createdTest; }
        }

        private User _currentUser;
        public User CurrentUser
        {
            get { return _currentUser; }
        }

        public TestEditor(AdminViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            _createdTest = viewModel.SelectedTest;
            _currentUser = viewModel.CurrentUser;
        }
    }
}
