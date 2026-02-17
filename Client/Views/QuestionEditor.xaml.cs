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
    /// Interaction logic for QuestionEditor.xaml
    /// </summary>
    public partial class QuestionEditor : Window
    {
        private Question _createdQuestion;
        public Question CreatedQuestion
        {
            get { return _createdQuestion; }
        }

        private User _currentUser;
        public User CurrentUser
        {
            get { return _currentUser; }
        }

        public QuestionEditor()
        {
            InitializeComponent();
        }

        public QuestionEditor(AdminViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            _createdQuestion = viewModel.SelectedQuestion;
            _currentUser = viewModel.CurrentUser;
        }
    }
}
