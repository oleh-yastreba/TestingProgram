using Client.Core;
using ModelsLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using Client.Command;
using System.Windows.Input;
using System.Windows;
using System.Xml.Linq;

namespace Client.ViewModels
{
    public class UserViewModel : ViewModel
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

        private List<Test> _allAvailableTests;
        public List<Test> AllAvailableTests
        {
            get { return _allAvailableTests; }
            set
            {
                _allAvailableTests = value;
                OnPropertyChanged("AllAvailableTests");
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

        //*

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

        private List<PassedQuestion> _allPassedQuestions;
        public List<PassedQuestion> AllPassedQuestions
        {
            get { return _allPassedQuestions; }
            set
            {
                _allPassedQuestions = value;
                OnPropertyChanged("AllPassedQuestions");
            }
        }


        private List<PassedQuestion> _passedQuestionsByTestId;
        public List<PassedQuestion> PassedQuestionsByTestId
        {
            get { return _passedQuestionsByTestId; }
            set
            {
                _passedQuestionsByTestId = value;
                OnPropertyChanged("PassedQuestionsByTestId");
            }
        }

        private List<PassedAnswer> _allPassedAnswers;
        public List<PassedAnswer> AllPassedAnswers
        {
            get { return _allPassedAnswers; }
            set
            {
                _allPassedAnswers = value;
                OnPropertyChanged("AllPassedAnswers");
            }
        }

        private List<PassedAnswer> _passedAnswersByQuestionId;
        public List<PassedAnswer> PassedAnswersByQuestionId
        {
            get { return _passedAnswersByQuestionId; }
            set
            {
                _passedAnswersByQuestionId = value;
                OnPropertyChanged("PassedAnswersByQuestionId");
            }
        }

        // *

        private Test _selectedTest;
        public Test SelectedTest
        {
            get { return _selectedTest; }
            set
            {
                _selectedTest = value;
                OnPropertyChanged("SelectedTest");
                // Вибираємо всі запитання до обраного тесту
                if (SelectedTest != null && AllQuestions != null)
                    AllQuestionsByTestId = AllQuestions.Where(q => q.TestId == SelectedTest.Id).ToList();
                // Завантажуємо всі використані спроби для даного тесту
                if (SelectedTest != null && AllPassedTests != null)
                {
                    PassedTestsByTestId = AllPassedTests.Where(t => t.TestId == SelectedTest.Id).ToList();
                }

                //* Перевірка чи активна кнопка StartTest
                if (PassedTestsByTestId != null && PassedTestsByTestId.Count > 0)
                {
                    if (SelectedTest.AllowedAttemptions == PassedTestsByTestId.Select(t => t.Attemption).Max())
                        CanEnableStartTest = false;
                    if (SelectedTest.AllowedAttemptions > PassedTestsByTestId.Select(t => t.Attemption).Max())
                        CanEnableStartTest = true;
                }

                if (PassedTestsByTestId != null && PassedTestsByTestId.Count == 0 && SelectedTest.AllowedAttemptions >= 1)
                {
                    CanEnableStartTest = true;
                }

                if (PassedTestsByTestId != null && PassedTestsByTestId.Count == 0 && SelectedTest.AllowedAttemptions == 0)
                {
                    CanEnableStartTest = false;
                }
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

                if (SelectedAnswer != null && SelectedAnswer.IsCorrect == false)
                {
                    SelectedAnswer.IsCorrect = true;
                }
                else if (SelectedAnswer != null && SelectedAnswer.IsCorrect == true)
                {
                    SelectedAnswer.IsCorrect = false;
                }

                // Оновлення статусу відповіді при її зміні користувачем, при проходження тесту
                if (SelectedAnswer != null && PassedAnswersByQuestionId != null)
                {
                    PassedAnswersByQuestionId.Where(pa => pa.AnswerId == SelectedAnswer.Id).FirstOrDefault().IsCorrect = SelectedAnswer.IsCorrect;
                }

                OnPropertyChanged("SelectedAnswer");
            }
        }

        //*

        private PassedTest _selectedPassedTest;
        public PassedTest SelectedPassedTest
        {
            get { return _selectedPassedTest; }
            set
            {
                _selectedPassedTest = value;
                OnPropertyChanged("SelectedPassedTest");
            }
        }

        private PassedQuestion _selectedPassedQuestion;
        public PassedQuestion SelectedPassedQuestion
        {
            get { return _selectedPassedQuestion; }
            set
            {
                _selectedPassedQuestion = value;
                OnPropertyChanged("SelectedPassedQuestion");
            }
        }

        private PassedAnswer _selectedPassedAnswer;
        public PassedAnswer SelectedPassedAnswer
        {
            get { return _selectedPassedAnswer; }
            set
            {
                _selectedPassedAnswer = value;
                OnPropertyChanged("SelectedPassedAnswer");
            }
        }

        // *

        public UserViewModel()
        {
            addr = IPAddress.Parse(AddressField);
            ep = new IPEndPoint(addr, PortField);
            bf = new BinaryFormatter();
            status = "User";
        }

        public UserViewModel(User user)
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

            AllAvailableTests = GetAllAvalilableTests();
            AllPassedTests = GetAllPassedTest();
            // Обчислення поля PercentageScore
            foreach (var passedTest in AllPassedTests)
            {
                passedTest.PercentageScore = passedTest.PassedScore / passedTest.MaxScore * 100;

            }

            SelectedTest = AllAvailableTests.FirstOrDefault();
            PassedTestsByTestId = AllPassedTests.Where(t => t.TestId == SelectedTest.Id).ToList();


            CanEnableNextQuestion = false;
            CanEnableFinishTest = false;
        }



        // *

        private List<Test> GetAllAvalilableTests()
        {
            string key = "GET_ALL_AVAILABLE_TESTS";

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



        private bool _canEnableStartTest;
        public bool CanEnableStartTest
        {
            get { return _canEnableStartTest; }
            set
            {
                _canEnableStartTest = value;
                OnPropertyChanged("CanEnableStartTest");
            }
        }


        private bool _canEnableNextQuestion;
        public bool CanEnableNextQuestion
        {
            get { return _canEnableNextQuestion; }
            set
            {
                _canEnableNextQuestion = value;
                OnPropertyChanged("CanEnableNextQuestion");
            }
        }

        private bool _canEnableFinishTest;
        public bool CanEnableFinishTest
        {
            get { return _canEnableFinishTest; }
            set
            {
                _canEnableFinishTest = value;
                OnPropertyChanged("CanEnableFinishTest");
            }
        }


        // *

        #region COMMANDS
        private List<Answer> _allTestingAnswers;
        public List<Answer> AllTestingAnswers
        {
            get { return _allTestingAnswers; }
            set
            {
                _allTestingAnswers = value;
                OnPropertyChanged("AllTestingAnswers");
            }
        }

        private RelayCommand _startTest;
        public RelayCommand StartTest
        {
            get
            {
                return _startTest ?? new RelayCommand(obj =>
                {
                    try
                    {
                        CanEnableNextQuestion = true;
                        CanEnableFinishTest = true;


                        // Перевіряємо SelectedTest на наявність пройдених Спроб
                        int currentAttemption = -1;
                        try
                        {
                            currentAttemption = PassedTestsByTestId.Select(t => t.Attemption).Max();

                            if (currentAttemption == SelectedTest.AllowedAttemptions)
                            {
                                return;
                            }
                        }
                        catch (Exception) { }

                        if (currentAttemption != -1)
                        {
                            currentAttemption++;
                        }
                        else if (currentAttemption == -1)
                        {
                            currentAttemption = 1;
                        }

                        // Якщо пройдених спроб менше ніж дозволених - починаємо нову спробу для обраного тесту
                        if (currentAttemption <= SelectedTest.AllowedAttemptions)
                        {
                            SelectedPassedTest = new PassedTest()
                            {
                                UserId = CurrentUser.Id,
                                TestId = SelectedTest.Id,
                                Attemption = currentAttemption
                            };
                        }

                        // Отримуємо всі завдання та завдання відповідно до обраного тесту
                        AllQuestions = GetAllQuestions();
                        AllQuestionsByTestId = AllQuestions.Where(q => q.TestId == SelectedTest.Id).ToList();
                        SelectedQuestion = AllQuestionsByTestId.FirstOrDefault();

                        // Отримуємо всі відповіді та відповіді відповідно до обраного завдання
                        AllAnswers = GetAllAnswers();
                        AllTestingAnswers = new List<Answer>();
                        AllTestingAnswers = AllAnswers.Select(a => new Answer
                        {
                            Id = a.Id,
                            Title = a.Title,
                            IsCorrect = a.IsCorrect,
                            QuestionId = a.QuestionId
                        }).ToList();
                        // Обнуляємо всі коректні відповіді
                        foreach (var answer in AllTestingAnswers)
                        {
                            answer.IsCorrect = false;
                        }
                        //* Робимо виборку обнулених відповідей для поточного запитання, для подальшого запису відданих відповідей в обнулені поля
                        AllAnswersByQuestionId = AllTestingAnswers.Where(a => a.QuestionId == SelectedQuestion.Id).ToList();


                        // Ініціалізуємо список пройдених запитань для даного тесту та список для всіх пройдених запитань
                        PassedQuestionsByTestId = new List<PassedQuestion>();
                        AllPassedQuestions = new List<PassedQuestion>();

                        // Ініціалізуємо список відданих відповідей для даного питання та список для всіх відданих відповідей
                        PassedAnswersByQuestionId = new List<PassedAnswer>();
                        AllPassedAnswers = new List<PassedAnswer>();

                        // Співставляємо віддані відповіді до оригінальних відповідей, записуючи їх в об'єкти PassedAnswer
                        foreach (var answer in AllAnswersByQuestionId)
                        {
                            PassedAnswer passedAnswer = new PassedAnswer()
                            {
                                AnswerId = answer.Id
                            };
                            PassedAnswersByQuestionId.Add(passedAnswer);
                        }

                        // Перевіряємо, чи є ще наступні запитання
                        //*
                        int curSelectedQuestionId = SelectedQuestion.Id;
                        int curSelectedQuestionIndex = AllQuestionsByTestId.FindIndex(q => q.Id == curSelectedQuestionId);
                        if (curSelectedQuestionIndex + 1 == AllQuestionsByTestId.Count)
                        {
                            CanEnableNextQuestion = false;
                        }

                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                });
            }
        }



        private RelayCommand _nextQuestion;
        public RelayCommand NextQuestion
        {
            get
            {
                return _nextQuestion ?? new RelayCommand(obj =>
                {
                    try
                    {
                        // Перевіряємо, чи є ще наступні запитання
                        //*
                        int curSelectedQuestionId = SelectedQuestion.Id;
                        int curSelectedQuestionIndex = AllQuestionsByTestId.FindIndex(q => q.Id == curSelectedQuestionId);
                        if (curSelectedQuestionIndex + 1 >= AllQuestionsByTestId.Count - 1)
                        {
                            CanEnableNextQuestion = false;
                        }


                        // Додаємо створені віддані відповіді до загального списку відданих відповідей
                        foreach (var passedAnswer in PassedAnswersByQuestionId)
                        {
                            AllPassedAnswers.Add(passedAnswer);
                        }


                        //*
                        // Перевіряємо віддані відповіді до поточного запитання
                        bool check = true;
                        foreach (var passedAnswer in PassedAnswersByQuestionId)
                        {
                            if (passedAnswer.IsCorrect != AllAnswers.Where(a => a.Id == passedAnswer.AnswerId).FirstOrDefault().IsCorrect)
                            {
                                check = false;
                            }
                        }
                        // Якщо всі відповіді коректні
                        if (check)
                        {
                            SelectedPassedQuestion = new PassedQuestion()
                            {
                                QuestionId = SelectedQuestion.Id,
                                Score = SelectedQuestion.ScoreWeight
                            };
                        }
                        else
                        {
                            SelectedPassedQuestion = new PassedQuestion()
                            {
                                QuestionId = SelectedQuestion.Id,
                                Score = 0
                            };
                        }
                        AllPassedQuestions.Add(SelectedPassedQuestion);

                        // ********** 

                        //* Якщо наступне запитання є - встановлюємо SelectedQuestion на позицію наступного запитання
                        if (curSelectedQuestionIndex + 1 < AllQuestionsByTestId.Count)
                        {
                            SelectedQuestion = AllQuestionsByTestId[curSelectedQuestionIndex + 1];
                        }

                        AllAnswersByQuestionId = AllTestingAnswers.Where(a => a.QuestionId == SelectedQuestion.Id).ToList();
                        // Ініціалізуємо список відданих відповідей для даного питання
                        PassedAnswersByQuestionId = new List<PassedAnswer>();

                        // Співставляємо віддані відповіді до оригінальних відповідей, записуючи їх в об'єкти PassedAnswer
                        foreach (var answer in AllAnswersByQuestionId)
                        {
                            PassedAnswer passedAnswer = new PassedAnswer()
                            {
                                AnswerId = answer.Id
                            };
                            PassedAnswersByQuestionId.Add(passedAnswer);
                        }



                        //AllAnswersByQuestionId = AllAnswers.Where(a => a.QuestionId == SelectedQuestion.Id).ToList();
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                });
            }
        }

        private RelayCommand _finishTest;
        public RelayCommand FinishTest
        {
            get
            {
                return _finishTest ?? new RelayCommand(obj =>
                {
                    try
                    {
                        // Додаємо створені віддані відповіді до загального списку відданих відповідей
                        foreach (var passedAnswer in PassedAnswersByQuestionId)
                        {
                            AllPassedAnswers.Add(passedAnswer);
                        }


                        //*
                        // Перевіряємо віддані відповіді до поточного запитання
                        bool check = true;
                        foreach (var passedAnswer in PassedAnswersByQuestionId)
                        {

                            if (passedAnswer.IsCorrect != AllAnswers.Where(a => a.Id == passedAnswer.AnswerId).FirstOrDefault().IsCorrect)
                            {
                                check = false;
                            }
                        }
                        // Якщо всі відповіді коректні
                        if (check)
                        {
                            SelectedPassedQuestion = new PassedQuestion()
                            {
                                QuestionId = SelectedQuestion.Id,
                                Score = SelectedQuestion.ScoreWeight
                            };
                        }
                        else
                        {
                            SelectedPassedQuestion = new PassedQuestion()
                            {
                                QuestionId = SelectedQuestion.Id,
                                Score = 0
                            };
                        }
                        AllPassedQuestions.Add(SelectedPassedQuestion);


                        // ********** 

                        // Обчислення результату тесту
                        int maxTestScore = AllQuestionsByTestId.Sum(q => q.ScoreWeight);
                        int currentTestScore = AllPassedQuestions.Sum(q => q.Score);
                        SelectedPassedTest.MaxScore = maxTestScore;
                        SelectedPassedTest.PassedScore = currentTestScore;

                        //*
                        SelectedPassedTest.PercentageScore = currentTestScore / maxTestScore * 100;

                        PassedTestsByTestId.Add(SelectedPassedTest);

                        //*
                        AllQuestionsByTestId = null;
                        SelectedQuestion = null;
                        AllAnswersByQuestionId = null;
                        //*

                        string key = "FINISH_TEST";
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
                            NewPassedAnswers = AllPassedAnswers,
                            NewPasedQuestions = AllPassedQuestions,
                            NewPassedTest = SelectedPassedTest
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
                            System.Windows.MessageBox.Show("Result of Passed Test has sent to Server", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Result of Passed Test has not sent to Server", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                        ns.Close();
                        client.Close();
                        //*

                        AllPassedTests = GetAllPassedTest();
                        // Обчислення поля PercentageScore
                        foreach (var passedTest in AllPassedTests)
                        {
                            passedTest.PercentageScore = passedTest.PassedScore / passedTest.MaxScore * 100;

                        }
                        PassedTestsByTestId = AllPassedTests.Where(t => t.TestId == SelectedTest.Id).ToList();

                        //*
                        CanEnableNextQuestion = false;
                        CanEnableFinishTest = false;
                    }
                    catch (Exception err)
                    {
                        System.Windows.MessageBox.Show(err.Message);
                    }
                });
            }
        }

        #endregion

    }
}
