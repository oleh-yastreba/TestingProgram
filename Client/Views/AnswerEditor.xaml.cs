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
    /// Interaction logic for AnswerEditor.xaml
    /// </summary>
    public partial class AnswerEditor : Window
    {
        private Answer _createdAnswer;
        public Answer CreatedAnswer
        {
            get { return _createdAnswer; }
        }

        private User _currentUser;
        public User CurrentUser
        {
            get { return _currentUser; }
        }

        public AnswerEditor()
        {
            InitializeComponent();
        }

        public AnswerEditor(AdminViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            _createdAnswer = viewModel.SelectedAnswer;
            _currentUser = viewModel.CurrentUser;
        }
    }
}
