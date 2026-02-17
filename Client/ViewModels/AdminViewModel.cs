using Client.Command;
using Client.Core;
using ModelsLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Runtime.Serialization.Formatters.Binary;
using Client.Views;
using System.Windows;
using System.Windows.Media;
using System.Windows.Forms;
using System.IO;

namespace Client.ViewModels
{
    public class AdminViewModel : ViewModel
    {
        public int PortField { get; set; } = 9001;
        public string AddressField { get; set; } = "127.0.0.1";

        IPAddress addr;
        IPEndPoint ep;

        TcpClient client;
        BinaryFormatter bf;
        string status;

        // *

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

        private User _currentUser;
        public User CurrentUser
        {
            get { return _currentUser; }
            set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
            }
        }

        // *
        private List<User> _allUsers;
        public List<User> AllUsers
        {
            get { return _allUsers; }
            set
            {
                _allUsers = value;
                OnPropertyChanged("AllUsers");
            }
        }


        private List<Test> _allTests;
        public List<Test> AllTests
        {
            get { return _allTests; }
            set
            {
                _allTests = value;
                OnPropertyChanged("AllTests");
            }
        }

        private List<PassedTest> _allPassedTests;
        public List<PassedTest> AllPassedTests
        {
            get { return _allPassedTests; }
            set
            {
                _allPassedTests = value;
                OnPropertyChanged("AllPassedTests");
            }
        }

        private List<PassedTest> _passedTestsByUserId;
        public List<PassedTest> PassedTestsByUserId
        {
            get { return _passedTestsByUserId; }
            set
            {
                _passedTestsByUserId = value;
                OnPropertyChanged("PassedTestsByUserId");
            }
        }

        private List<Test> _testsByPassedTestsByUserId;
        public List<Test> TestsByPassedTestsByUserId
        {
            get { return _testsByPassedTestsByUserId; }
            set
            {
                _testsByPassedTestsByUserId = value;
                OnPropertyChanged("TestsByPassedTestsByUserId");
            }
        }

        private List<PassedTest> _passedTestsByTestId;
        public List<PassedTest> PassedTestsByTestId
        {
            get { return _passedTestsByTestId; }
            set
            {
                _passedTestsByTestId = value;
                OnPropertyChanged("PassedTestsByTestId");
            }
        }


        private List<Question> _allQuestions;
        public List<Question> AllQuestions
        {
            get { return _allQuestions; }
            set
            {
                _allQuestions = value;
                OnPropertyChanged("AllQuestions");
            }
        }

        private List<Question> _allQuestionsByTestId;
        public List<Question> AllQuestionsByTestId
        {
            get { return _allQuestionsByTestId; }
            set
            {
                _allQuestionsByTestId = value;
                OnPropertyChanged("AllQuestionsByTestId");
            }
        }

        private List<Answer> _allAnswers;
        public List<Answer> AllAnswers
        {
            get { return _allAnswers; }
            set
            {
                _allAnswers = value;
                OnPropertyChanged("AllAnswers");
            }
        }

        private List<Answer> _allAnswersByQuestionId;
        public List<Answer> AllAnswersByQuestionId
        {
            get { return _allAnswersByQuestionId; }
            set
            {
                _allAnswersByQuestionId = value;
                OnPropertyChanged("AllAnswersByQuestionId");
            }
        }

        // *
        private User _selectedUser;
        public User SelectedUser
        {
            get { return _selectedUser; }
            set
            {
                _selectedUser = value;
                OnPropertyChanged("SelectedUser");
            }
        }

        private Test _selectedTest;
        public Test SelectedTest
        {
            get { return _selectedTest; }
            set
            {
                _selectedTest = value;
                OnPropertyChanged("SelectedTest");
                if (SelectedTest != null && AllQuestions != null)
                    AllQuestionsByTestId = AllQuestions.Where(q => q.TestId == SelectedTest.Id).ToList();

            }
        }

        private Question _selectedQuestion;
        public Question SelectedQuestion
        {
            get { return _selectedQuestion; }
            set
            {
                _selectedQuestion = value;
                OnPropertyChanged("SelectedQuestion");
                if (SelectedQuestion != null && AllAnswers != null)
                    AllAnswersByQuestionId = AllAnswers.Where(a => a.QuestionId == SelectedQuestion.Id).ToList();
            }
        }

        private Answer _selectedAnswer;
        public Answer SelectedAnswer
        {
            get { return _selectedAnswer; }
            set
            {
                _selectedAnswer = value;
                OnPropertyChanged("SelectedAnswer");
            }
        }

        private Test _selectedTestByPassedTest;
        public Test SelectedTestByPassedTest
        {
            get { return _selectedTestByPassedTest; }
            set
            {
                _selectedTestByPassedTest = value;
                OnPropertyChanged("SelectedTestByPassedTest");

                // Завантажуємо всі використані спроби для даного тесту
                if (SelectedTestByPassedTest != null && PassedTestsByUserId != null)
                {
                    PassedTestsByTestId = PassedTestsByUserId.Where(t => t.TestId == SelectedTestByPassedTest.Id).ToList();
                }
            }
        }

        // *

        public AdminViewModel()
        {
            addr = IPAddress.Parse(AddressField);
            ep = new IPEndPoint(addr, PortField);
            bf = new BinaryFormatter();
            status = "Admin";
        }

        public AdminViewModel(User user)
        {
            addr = IPAddress.Parse(AddressField);
            ep = new IPEndPoint(addr, PortField);
            bf = new BinaryFormatter();
            status = "Admin";

            CurrentUser = new User()
            {
                Id = user.Id,
                Login = user.Login,
                Password = user.Password,
                Name = user.Name,
                RegistrationDate = user.RegistrationDate,
                RoleId = user.RoleId
            };


            AllTests = GetAllTests();
            SelectedTest = AllTests.FirstOrDefault();

            AllQuestions = GetAllQuestions();
            AllQuestionsByTestId = AllQuestions.Where(q => q.TestId == SelectedTest.Id).ToList();
            SelectedQuestion = AllQuestionsByTestId.FirstOrDefault();

            AllAnswers = GetAllAnswers();
            AllAnswersByQuestionId = AllAnswers.Where(a => a.QuestionId == SelectedQuestion.Id).ToList();
            SelectedAnswer = AllAnswersByQuestionId.FirstOrDefault();

            AllUsers = GetAllUsers();
            SelectedUser = AllUsers.FirstOrDefault();

            // Всі пройдені тести
            AllPassedTests = GetAllPassedTest();
            // Обчислення поля PercentageScore
            foreach (var passedTest in AllPassedTests)
            {
                passedTest.PercentageScore = passedTest.PassedScore / passedTest.MaxScore * 100;

            }


            // Пройдені тести обраного користувача
            PassedTestsByUserId = AllPassedTests.Where(t => t.UserId == SelectedUser.Id).ToList();
            // Тести, що відповідають пройденим тестам обраного користувача
            TestsByPassedTestsByUserId = new List<Test>();
            foreach (var passedTest in PassedTestsByUserId)
            {
                if (!TestsByPassedTestsByUserId.Contains(AllTests.Where(t => t.Id == passedTest.TestId).FirstOrDefault()))
                {
                    TestsByPassedTestsByUserId.Add(AllTests.Where(t => t.Id == passedTest.TestId).FirstOrDefault());
                }
            }
        }

        // *

        private List<Test> GetAllTests()
        {
            string key = "GET_ALL_TESTS";

            // 1 
            MyRequest request = new MyRequest()
            {
                Header = key,
                AuthUser = new User()
                {
                    Id = 0,
                    Login = CurrentUser.Login,
                    Password = CurrentUser.Password
                }
            };

            // 2 
            client = new TcpClient();
            client.Connect(ep);
            NetworkStream ns = client.GetStream();
            bf.Serialize(ns, request);

            // 3
            MyResponse response = (MyResponse)bf.Deserialize(ns);

            ns.Close();
            client.Close();

            return response.Tests;
        }

        private List<Question> GetQuestionsByTestId(int testId)
        {
            string key = "GET_QUESTIONS_BY_TEST_ID";

            // 1 
            MyRequest request = new MyRequest()
            {
                Header = key,
                AuthUser = new User()
                {
                    Id = 0,
                    Login = CurrentUser.Login,
                    Password = CurrentUser.Password
                },
                SelectedTestId = testId
            };

            // 2 
            client = new TcpClient();
            client.Connect(ep);
            NetworkStream ns = client.GetStream();
            bf.Serialize(ns, request);

            // 3
            MyResponse response = (MyResponse)bf.Deserialize(ns);

            ns.Close();
            client.Close();

            return response.Questions;
        }

        private List<Question> GetAllQuestions()
        {
            string key = "GET_ALL_QUESTIONS";

            // 1 
            MyRequest request = new MyRequest()
            {
                Header = key,
                AuthUser = new User()
                {
                    Id = 0,
                    Login = CurrentUser.Login,
                    Password = CurrentUser.Password
                }
            };

            // 2 
            client = new TcpClient();
            client.Connect(ep);
            NetworkStream ns = client.GetStream();
            bf.Serialize(ns, request);

            // 3
            MyResponse response = (MyResponse)bf.Deserialize(ns);

            ns.Close();
            client.Close();

            return response.Questions;
        }

        private List<Answer> GetAllAnswers()
        {
            string key = "GET_ALL_ANSWERS";

            // 1 
            MyRequest request = new MyRequest()
            {
                Header = key,
                AuthUser = new User()
                {
                    Id = 0,
                    Login = CurrentUser.Login,
                    Password = CurrentUser.Password
                }
            };

            // 2 
            client = new TcpClient();
            client.Connect(ep);
            NetworkStream ns = client.GetStream();
            bf.Serialize(ns, request);

            // 3
            MyResponse response = (MyResponse)bf.Deserialize(ns);

            ns.Close();
            client.Close();

            return response.Answers;
        }

        private List<User> GetAllUsers()
        {
            string key = "GET_ALL_USERS";

            // 1 
            MyRequest request = new MyRequest()
            {
                Header = key,
                AuthUser = new User()
                {
                    Id = 0,
                    Login = CurrentUser.Login,
                    Password = CurrentUser.Password
                }
            };

            // 2 
            client = new TcpClient();
            client.Connect(ep);
            NetworkStream ns = client.GetStream();
            bf.Serialize(ns, request);

            // 3
            MyResponse response = (MyResponse)bf.Deserialize(ns);

            ns.Close();
            client.Close();

            return response.Users;
        }

        private List<PassedTest> GetAllPassedTest()
        {
            string key = "GET_ALL_PASSED_TESTS";

            // 1 
            MyRequest request = new MyRequest()
            {
                Header = key,
                AuthUser = new User()
                {
                    Id = 0,
                    Login = CurrentUser.Login,
                    Password = CurrentUser.Password
                }
            };

            // 2 
            client = new TcpClient();
            client.Connect(ep);
            NetworkStream ns = client.GetStream();
            bf.Serialize(ns, request);

            // 3
            MyResponse response = (MyResponse)bf.Deserialize(ns);

            ns.Close();
            client.Close();

            return response.PassedTests;
        }


        // *

        #region COMMANDS
        private RelayCommand _addTest;
        public RelayCommand AddTest
        {
            get
            {
                return _addTest ?? (_addTest = new RelayCommand(obj =>
                {
                    try
                    {
                        Test newTest = new Test()
                        {
                            Id = 0,
                            Title = "New-Test",
                            AllowedAttemptions = 1
                        };
                        SelectedTest = newTest;
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }

                    Window window = obj as Window;
                    TestEditor te = new TestEditor(this);
                    te.Owner = window;
                    te.Show();
                }));
            }
        }

        private RelayCommand _saveTest;
        public RelayCommand SaveTest
        {
            get
            {
                return _saveTest ?? new RelayCommand(obj =>
                {
                    try
                    {
                        string key = "ADD_TEST";

                        CurrentUser = obj as User;

                        Test newTest = new Test()
                        {
                            Title = SelectedTest.Title,
                            AllowedAttemptions = SelectedTest.AllowedAttemptions,
                            IsActive = SelectedTest.IsActive
                        };

                        // 1 
                        MyRequest request = new MyRequest()
                        {
                            Header = key,
                            AuthUser = new User()
                            {
                                Id = 0,
                                Login = CurrentUser.Login,
                                Password = CurrentUser.Password
                            },
                            NewTest = newTest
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
                            System.Windows.MessageBox.Show("Test has added successfully", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Test has not added", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                        ns.Close();
                        client.Close();
                        //*
                        AllTests = GetAllTests();
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                });
            }
        }


        private RelayCommand _delTest;
        public RelayCommand DelTest
        {
            get
            {
                return _delTest ?? new RelayCommand(obj =>
                {
                    try
                    {
                        string key = "DEL_TEST";

                        Test delTest = SelectedTest;

                        // 1 
                        MyRequest request = new MyRequest()
                        {
                            Header = key,
                            AuthUser = new User()
                            {
                                Id = 0,
                                Login = CurrentUser.Login,
                                Password = CurrentUser.Password
                            },
                            DelTestId = delTest.Id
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
                            System.Windows.MessageBox.Show("Test has deleted successfully", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Test has not deleted", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                        ns.Close();
                        client.Close();
                        //*
                        AllTests = GetAllTests();
                        SelectedTest = AllTests.FirstOrDefault();
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                });
            }
        }


        private RelayCommand _editTest;
        public RelayCommand EditTest
        {
            get
            {
                return _editTest ?? new RelayCommand(obj =>
                {
                    try
                    {
                        string key = "EDIT_TEST";

                        CurrentUser = obj as User;

                        Test editTest = new Test()
                        {
                            Id = SelectedTest.Id,
                            Title = SelectedTest.Title,
                            AllowedAttemptions = SelectedTest.AllowedAttemptions,
                            IsActive = SelectedTest.IsActive
                        };

                        // 1 
                        MyRequest request = new MyRequest()
                        {
                            Header = key,
                            AuthUser = new User()
                            {
                                Id = 0,
                                Login = CurrentUser.Login,
                                Password = CurrentUser.Password
                            },
                            EditTest = editTest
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
                            System.Windows.MessageBox.Show("Test has edited successfully", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Test has not edited", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                        ns.Close();
                        client.Close();
                        //*
                        AllTests = GetAllTests();
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                });
            }
        }


        private RelayCommand _addQuestion;
        public RelayCommand AddQuestion
        {
            get
            {
                return _addQuestion ?? (_addQuestion = new RelayCommand(obj =>
                {
                    try
                    {
                        Question newQuestion = new Question()
                        {
                            Id = 0,
                            Title = "New-Question",
                            ScoreWeight = 10,
                            TestId = SelectedTest.Id
                        };
                        SelectedQuestion = newQuestion;
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }

                    Window window = obj as Window;
                    QuestionEditor qe = new QuestionEditor(this);
                    qe.Owner = window;
                    qe.Show();
                }));
            }
        }


        private RelayCommand _saveQuestion;
        public RelayCommand SaveQuestion
        {
            get
            {
                return _saveQuestion ?? new RelayCommand(obj =>
                {
                    try
                    {
                        string key = "ADD_QUESTION";

                        CurrentUser = obj as User;

                        Question newQuestion = new Question()
                        {
                            Title = SelectedQuestion.Title,
                            ImagePath = "../Images/favicon.ico",
                            ScoreWeight = SelectedQuestion.ScoreWeight,
                            TestId = SelectedQuestion.TestId
                        };

                        // 1 
                        MyRequest request = new MyRequest()
                        {
                            Header = key,
                            AuthUser = new User()
                            {
                                Id = 0,
                                Login = CurrentUser.Login,
                                Password = CurrentUser.Password
                            },
                            NewQuestion = newQuestion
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
                            System.Windows.MessageBox.Show("Question has added successfully", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Question has not added", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                        ns.Close();
                        client.Close();
                        //*
                        AllQuestions = GetAllQuestions();
                        if (SelectedTest != null && AllQuestions != null)
                            AllQuestionsByTestId = AllQuestions.Where(q => q.TestId == SelectedTest.Id).ToList();
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                });
            }
        }


        private RelayCommand _delQuestion;
        public RelayCommand DelQuestion
        {
            get
            {
                return _delQuestion ?? new RelayCommand(obj =>
                {
                    try
                    {
                        string key = "DEL_QUESTION";

                        Question delQuestion = SelectedQuestion;

                        // 1 
                        MyRequest request = new MyRequest()
                        {
                            Header = key,
                            AuthUser = new User()
                            {
                                Id = 0,
                                Login = CurrentUser.Login,
                                Password = CurrentUser.Password
                            },
                            DelQuestionId = delQuestion.Id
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
                            System.Windows.MessageBox.Show("Question has deleted successfully", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Question has not deleted", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                        ns.Close();
                        client.Close();

                        //*
                        AllQuestions = GetAllQuestions();
                        if (SelectedTest != null && AllQuestions != null)
                            AllQuestionsByTestId = AllQuestions.Where(q => q.TestId == SelectedTest.Id).ToList();
                        SelectedQuestion = AllQuestions.FirstOrDefault();
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                });
            }
        }


        private RelayCommand _addQuestionImage;
        public RelayCommand AddQuestionImage
        {
            get
            {
                return _addQuestionImage ?? new RelayCommand(obj =>
                {
                    try
                    {
                        string key = "ADD_QUESTION_IMAGE";

                        string imagePath = "";
                        OpenFileDialog ofd = new OpenFileDialog();
                        ofd.Filter = "Image Files(*.png;*.jpg;*.gif;*.ico)|*.png;*.jpg;*.gif;*.ico";
                        if (ofd.ShowDialog() == DialogResult.OK)
                        {
                            string fileName = ofd.SafeFileName;
                            string sourcePath = ofd.FileName;
                            string targetPath = Path.GetFullPath(@"..\..\Images\" + fileName);
                            if (File.Exists(targetPath))
                            {
                                File.Delete(targetPath);
                            }
                            File.Copy(sourcePath, targetPath);
                            imagePath = $"../Images/{fileName}";
                        }
                        else
                        {
                            imagePath = "../Images/favicon.ico";
                        }
                        SelectedQuestion.ImagePath = imagePath;

                        //*

                        CurrentUser = obj as User;

                        Question addImageQuestion = new Question()
                        {
                            Id = SelectedQuestion.Id,
                            Title = SelectedQuestion.Title,
                            ImagePath = SelectedQuestion.ImagePath,
                            ScoreWeight = SelectedQuestion.ScoreWeight,
                            TestId = SelectedQuestion.TestId
                        };

                        // 1 
                        MyRequest request = new MyRequest()
                        {
                            Header = key,
                            AuthUser = new User()
                            {
                                Id = 0,
                                Login = CurrentUser.Login,
                                Password = CurrentUser.Password
                            },
                            AddImageQuestion = addImageQuestion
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
                            System.Windows.MessageBox.Show("Question Image has added successfully", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Question Image not added", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                        ns.Close();
                        client.Close();
                        //*
                        AllQuestions = GetAllQuestions();
                        if (SelectedTest != null && AllQuestions != null)
                            AllQuestionsByTestId = AllQuestions.Where(q => q.TestId == SelectedTest.Id).ToList();
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }

                });
            }
        }

        private RelayCommand _delQuestionImage;
        public RelayCommand DelQuestionImage
        {
            get
            {
                return _delQuestionImage ?? new RelayCommand(obj =>
                {
                    try
                    {
                        string key = "DEL_QUESTION_IMAGE";

                        //
                        if (SelectedQuestion.ImagePath != "../Images/favicon.ico")
                        {
                            string targetPath = Path.GetFullPath("../" + SelectedQuestion.ImagePath);
                            if (File.Exists(targetPath))
                            {
                                File.Delete(targetPath);
                            }
                        }
                        //

                        CurrentUser = obj as User;

                        Question delQuestionImage = new Question()
                        {
                            Id = SelectedQuestion.Id,
                            Title = SelectedQuestion.Title,
                            ImagePath = "../Images/favicon.ico",
                            ScoreWeight = SelectedQuestion.ScoreWeight,
                            TestId = SelectedQuestion.TestId
                        };

                        // 1 
                        MyRequest request = new MyRequest()
                        {
                            Header = key,
                            AuthUser = new User()
                            {
                                Id = 0,
                                Login = CurrentUser.Login,
                                Password = CurrentUser.Password
                            },
                            DelImageQuestion = delQuestionImage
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
                            System.Windows.MessageBox.Show("Question Image has deleted successfully", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Question Image has not deleted", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                        ns.Close();
                        client.Close();
                        //*
                        AllQuestions = GetAllQuestions();
                        if (SelectedTest != null && AllQuestions != null)
                            AllQuestionsByTestId = AllQuestions.Where(q => q.TestId == SelectedTest.Id).ToList();
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                });
            }
        }


        private RelayCommand _editQuestion;
        public RelayCommand EditQuestion
        {
            get
            {
                return _editQuestion ?? new RelayCommand(obj =>
                {
                    try
                    {
                        string key = "EDIT_QUESTION";

                        CurrentUser = obj as User;

                        Question editQuestion = new Question()
                        {
                            Id = SelectedQuestion.Id,
                            Title = SelectedQuestion.Title,
                            ImagePath = SelectedQuestion.ImagePath,
                            ScoreWeight = SelectedQuestion.ScoreWeight,
                            TestId = SelectedQuestion.TestId
                        };

                        // 1 
                        MyRequest request = new MyRequest()
                        {
                            Header = key,
                            AuthUser = new User()
                            {
                                Id = 0,
                                Login = CurrentUser.Login,
                                Password = CurrentUser.Password
                            },
                            EditQuestion = editQuestion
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
                            System.Windows.MessageBox.Show("Question has edited successfully", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Question has not edited", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                        ns.Close();
                        client.Close();
                        //*
                        AllQuestions = GetAllQuestions();
                        if (SelectedTest != null && AllQuestions != null)
                            AllQuestionsByTestId = AllQuestions.Where(q => q.TestId == SelectedTest.Id).ToList();
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                });
            }
        }

        // *

        private RelayCommand _addAnswer;
        public RelayCommand AddAnswer
        {
            get
            {
                return _addAnswer ?? (_addAnswer = new RelayCommand(obj =>
                {
                    try
                    {
                        Answer newAnswer = new Answer()
                        {
                            Id = 0,
                            Title = "New-Answer",
                            QuestionId = SelectedQuestion.Id
                        };
                        SelectedAnswer = newAnswer;
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }

                    Window window = obj as Window;
                    AnswerEditor ae = new AnswerEditor(this);
                    ae.Owner = window;
                    ae.Show();
                }));
            }
        }


        private RelayCommand _saveAnswer;
        public RelayCommand SaveAnswer
        {
            get
            {
                return _saveAnswer ?? new RelayCommand(obj =>
                {
                    try
                    {
                        string key = "ADD_ANSWER";

                        CurrentUser = obj as User;

                        Answer newAnswer = new Answer()
                        {
                            Title = SelectedAnswer.Title,
                            IsCorrect = SelectedAnswer.IsCorrect,
                            QuestionId = SelectedAnswer.QuestionId
                        };

                        // 1 
                        MyRequest request = new MyRequest()
                        {
                            Header = key,
                            AuthUser = new User()
                            {
                                Id = 0,
                                Login = CurrentUser.Login,
                                Password = CurrentUser.Password
                            },
                            NewAnswer = newAnswer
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
                            System.Windows.MessageBox.Show("Answer has added successfully", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Answer has not added", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                        ns.Close();
                        client.Close();
                        //*
                        AllAnswers = GetAllAnswers();
                        if (SelectedQuestion != null && AllAnswers != null)
                            AllAnswersByQuestionId = AllAnswers.Where(a => a.QuestionId == SelectedQuestion.Id).ToList();
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                });
            }
        }

        private RelayCommand _delAnswer;
        public RelayCommand DelAnswer
        {
            get
            {
                return _delAnswer ?? new RelayCommand(obj =>
                {
                    try
                    {
                        string key = "DEL_ANSWER";

                        Answer delAnswer = SelectedAnswer;

                        // 1 
                        MyRequest request = new MyRequest()
                        {
                            Header = key,
                            AuthUser = new User()
                            {
                                Id = 0,
                                Login = CurrentUser.Login,
                                Password = CurrentUser.Password
                            },
                            DelAnswerId = delAnswer.Id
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
                            System.Windows.MessageBox.Show("Answer has deleted successfully", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Answer has not deleted", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                        ns.Close();
                        client.Close();

                        //*
                        AllAnswers = GetAllAnswers();
                        if (SelectedQuestion != null && AllAnswers != null)
                            AllAnswersByQuestionId = AllAnswers.Where(a => a.QuestionId == SelectedQuestion.Id).ToList();
                        SelectedAnswer = AllAnswers.FirstOrDefault();
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                });
            }
        }

        private RelayCommand _editAnswer;
        public RelayCommand EditAnswer
        {
            get
            {
                return _editAnswer ?? new RelayCommand(obj =>
                {
                    try
                    {
                        string key = "EDIT_ANSWER";

                        CurrentUser = obj as User;

                        Answer editAnswer = new Answer()
                        {
                            Id = SelectedAnswer.Id,
                            Title = SelectedAnswer.Title,
                            IsCorrect = SelectedAnswer.IsCorrect,
                            QuestionId = SelectedAnswer.QuestionId
                        };

                        // 1 
                        MyRequest request = new MyRequest()
                        {
                            Header = key,
                            AuthUser = new User()
                            {
                                Id = 0,
                                Login = CurrentUser.Login,
                                Password = CurrentUser.Password
                            },
                            EditAnswer = editAnswer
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
                            System.Windows.MessageBox.Show("Answer has edited successfully", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Answer has not edited", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                        ns.Close();
                        client.Close();
                        //*
                        AllAnswers = GetAllAnswers();
                        if (SelectedQuestion != null && AllAnswers != null)
                            AllAnswersByQuestionId = AllAnswers.Where(a => a.QuestionId == SelectedQuestion.Id).ToList();
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                });
            }
        }


        private RelayCommand _refreshLists;
        public RelayCommand RefreshLists
        {
            get
            {
                return _refreshLists ?? (_refreshLists = new RelayCommand(obj =>
                {
                    try
                    {
                        string key = "REFRESH_LISTS";

                        AllUsers = GetAllUsers();
                        SelectedUser = AllUsers.FirstOrDefault();

                        // Всі пройдені тести
                        AllPassedTests = GetAllPassedTest();
                        // Обчислення поля PercentageScore
                        foreach (var passedTest in AllPassedTests)
                        {
                            passedTest.PercentageScore = passedTest.PassedScore / passedTest.MaxScore * 100;

                        }

                        // Пройдені тести обраного користувача
                        if (PassedTestsByUserId != null && SelectedUser != null)
                        {
                            PassedTestsByUserId = AllPassedTests.Where(t => t.UserId == SelectedUser.Id).ToList();
                            // Тести, що відповідають пройденим тестам обраного користувача
                            TestsByPassedTestsByUserId = new List<Test>();
                            foreach (var passedTest in PassedTestsByUserId)
                            {
                                if (!TestsByPassedTestsByUserId.Contains(AllTests.Where(t => t.Id == passedTest.TestId).FirstOrDefault()))
                                {
                                    TestsByPassedTestsByUserId.Add(AllTests.Where(t => t.Id == passedTest.TestId).FirstOrDefault());
                                }
                            }
                        }
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                }));
            }
        }

        #endregion

    }
}
